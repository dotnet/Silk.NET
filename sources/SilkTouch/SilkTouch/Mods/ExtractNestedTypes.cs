// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using ClangSharp.Interop;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Silk.NET.SilkTouch.Clang;
using Silk.NET.SilkTouch.Naming;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Silk.NET.SilkTouch.Mods;

/// <summary>
/// Extracts nested types into their own files as non-nested types.
/// Has special handling for unions, fixed buffers, and anonymous structs output by <see cref="ClangScraper"/>.
/// </summary>
public partial class ExtractNestedTypes(IDocumentFactories documentFactories) : IMod
{
    /// <inheritdoc />
    public async Task ExecuteAsync(IModContext ctx, CancellationToken ct = default)
    {
        var project = ctx.SourceProject;

        // Scan and extract nested types
        var rewriter = new Rewriter();
        foreach (var docId in project.DocumentIds)
        {
            var doc =
                project.GetDocument(docId)
                ?? throw new InvalidOperationException("Document missing");

            var file = doc.RelativePath();
            if (file is null)
            {
                continue;
            }

            project = doc.WithSyntaxRoot(
                rewriter.Visit(await doc.GetSyntaxRootAsync(ct))
                    ?? throw new InvalidOperationException("Visit returned null.")
            ).Project;

            foreach (var type in rewriter.ExtractedNestedTypes)
            {
                var identifier = type switch
                {
                    DelegateDeclarationSyntax member => member.Identifier.Text,
                    TypeDeclarationSyntax member => member.Identifier.Text,
                    _ => throw new NotSupportedException(),
                };

                // Add new documents for each nested type
                project = project
                    .AddDocument(
                        $"{identifier}.gen.cs",
                        documentFactories.Source.PopulateDocument(
                            CompilationUnit()
                                .WithMembers(
                                    rewriter.Namespace is not null
                                        ? SingletonList<MemberDeclarationSyntax>(
                                            FileScopedNamespaceDeclaration(
                                                    ModUtils.NamespaceIntoIdentifierName(
                                                        rewriter.Namespace
                                                    )
                                                )
                                                .WithMembers(
                                                    SingletonList<MemberDeclarationSyntax>(type)
                                                )
                                        )
                                        : SingletonList<MemberDeclarationSyntax>(type)
                                )
                        ),
                        // Place extracted type next to the original file it came from
                        filePath: project.FullPath(
                            $"{file.AsSpan()[..file.LastIndexOf('/')]}/{identifier}.gen.cs"
                        )
                    )
                    .Project;
            }

            rewriter.Namespace = null;
            rewriter.ExtractedNestedTypes.Clear();
        }

        ctx.SourceProject = project;
    }

    private partial class Rewriter : CSharpSyntaxRewriter
    {
        private readonly Dictionary<string, string> _renames = [];
        private readonly List<string> _renamesAddedByChildren = [];
        private string? _parentName;

        /// <summary>
        /// Types identified to be nested and already removed from their originating type.
        /// </summary>
        /// <remarks>
        /// Either a <see cref="TypeDeclarationSyntax"/> or <see cref="DelegateDeclarationSyntax"/>.
        /// </remarks>
        public List<MemberDeclarationSyntax> ExtractedNestedTypes { get; } = [];

        public string? Namespace { get; set; }

        public override SyntaxNode? VisitIdentifierName(IdentifierNameSyntax node) =>
            base.VisitIdentifierName(
                _renames.TryGetValue(node.Identifier.ToString(), out var newType)
                || (newType = null) is not null
                    ? node.WithIdentifier(Identifier(newType))
                    : node
            );

        public override SyntaxNode? Visit(SyntaxNode? node)
        {
            switch (node)
            {
                case DelegateDeclarationSyntax delegateNode:
                    return VisitTypeMember(delegateNode);
                case TypeDeclarationSyntax typeNode:
                    return VisitTypeMember(typeNode);
                default:
                    return base.Visit(node);
            }
        }

        private MemberDeclarationSyntax? VisitTypeMember(MemberDeclarationSyntax node)
        {
            var originalParentName = _parentName;
            var originalNode = node;

            var originalSelfName = node switch
            {
                DelegateDeclarationSyntax member => member.Identifier.Text,
                TypeDeclarationSyntax member => member.Identifier.Text,
                _ => throw new NotSupportedException(),
            };

            var selfName = originalSelfName;

            // Try extract
            var isExtracted = false;
            if (_parentName != null)
            {
                // ClangSharp special structs need special handling
                if (
                    node is StructDeclarationSyntax
                    && ClangSharpNestedStructRegex().Match(originalSelfName)
                        is { Success: true, Groups.Count: 3 } match
                )
                {
                    selfName = match.Groups[1].Value;
                }

                // Rename
                var newName = $"{_parentName}_{selfName}";
                _renames[originalSelfName] = newName;
                _renamesAddedByChildren.Add(originalSelfName);

                // Extract
                isExtracted = true;

                node = node switch
                {
                    DelegateDeclarationSyntax member => member.WithIdentifier(Identifier(newName)),
                    TypeDeclarationSyntax member => member.WithIdentifier(Identifier(newName)),
                    _ => throw new NotSupportedException(),
                };

                node = node.WithAttributeLists(
                    node.AttributeLists.AddReferencedNameAffix(
                        NameAffixType.Prefix,
                        NameAffixes.NestedStructParent,
                        _parentName
                    )
                );
            }

            // Recurse
            var originalRenamesCount = _renamesAddedByChildren.Count;
            _parentName = _parentName != null ? $"{_parentName}_{selfName}" : selfName;
            {
                // Extract and gather renames
                node = (MemberDeclarationSyntax)base.Visit(node);

                // Rename
                node = (MemberDeclarationSyntax)base.Visit(node);
            }
            _parentName = originalParentName;
            Namespace = originalNode.NamespaceFromSyntaxNode();

            // Remove rename entries
            while (_renamesAddedByChildren.Count > originalRenamesCount)
            {
                var key = _renamesAddedByChildren[^1];
                _renamesAddedByChildren.RemoveAt(_renamesAddedByChildren.Count - 1);
                _renames.Remove(key);
            }

            if (isExtracted)
            {
                ExtractedNestedTypes.Add(node);
                return null;
            }

            return node;
        }

        [GeneratedRegex("^_([a-zA-Z0-9_]*)_e__(Union|Struct|FixedBuffer)$")]
        private partial Regex ClangSharpNestedStructRegex();
    }
}
