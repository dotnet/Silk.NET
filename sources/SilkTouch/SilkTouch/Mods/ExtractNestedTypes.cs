// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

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
                    DelegateDeclarationSyntax member => member.Identifier,
                    TypeDeclarationSyntax member => member.Identifier,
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

        public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
        {
            var originalParentName = _parentName;
            var originalNode = node;
            var originalSelfName = node.Identifier.Text;

            // Try extract
            var isExtracted = false;
            if (_parentName != null)
            {
                var selfName = originalSelfName;

                // ClangSharp special structs need special handling
                if (
                    ClangSharpNestedStructRegex().Match(node.Identifier.ToString()) is
                    { Success: true, Groups.Count: 3 } match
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
                node = node.WithIdentifier(Identifier(newName))
                    .WithAttributeLists(
                        node.AttributeLists.AddReferencedNameAffix(
                            NameAffixType.Prefix,
                            NameAffixes.NestedStructParent,
                            _parentName
                        )
                    );
            }

            // Recurse
            var originalRenamesCount = _renamesAddedByChildren.Count;
            _parentName =
                _parentName != null ? $"{_parentName}_{node.Identifier}" : node.Identifier.Text;
            {
                // TODO: This is kinda horrible, but the original code had an implicit two pass as well (it visits members of the struct, then the whole struct)
                // First pass extracts and gathers renames
                // Second pass renames
                node = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;
                node = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;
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

        //
        // public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
        // {
        //     // Extract nested structs
        //     var nextExtractedNestedIdx = ExtractedNestedTypes.Count;
        //     var members = node.Members;
        //     for (var i = 0; i < members.Count; i++)
        //     {
        //         var member = members[i];
        //         if (
        //             member is not StructDeclarationSyntax structNode
        //             || ClangSharpNestedStructRegex().Match(structNode.Identifier.ToString())
        //                 is not { Success: true, Groups.Count: 3 } match
        //         )
        //         {
        //             continue;
        //         }
        //
        //         var extractedIdentifier = $"{node.Identifier}_{match.Groups[1].Value}";
        //         _typeRenames[structNode.Identifier.ToString()] = extractedIdentifier;
        //         structNode =
        //             VisitStructDeclaration(
        //                 structNode
        //                     .WithIdentifier(Identifier(extractedIdentifier))
        //                     .WithAttributeLists(
        //                         structNode.AttributeLists.AddReferencedNameAffix(
        //                             NameAffixType.Prefix,
        //                             NameAffixes.NestedStructParent,
        //                             node.Identifier.ToString()
        //                         )
        //                     )
        //             ) as StructDeclarationSyntax
        //             ?? structNode;
        //         ExtractedNestedTypes.Add(structNode);
        //         members = members.RemoveAt(i--);
        //     }
        //
        //     var ret = base.VisitStructDeclaration(node.WithMembers(members));
        //     for (var i = nextExtractedNestedIdx; i < ExtractedNestedTypes.Count; i++)
        //     {
        //         if (
        //             _typeRenames
        //                 .FirstOrDefault(x =>
        //                     x.Value == ExtractedNestedTypes[i].Identifier.ToString()
        //                 )
        //                 .Key
        //             is not { } key
        //         )
        //         {
        //             continue;
        //         }
        //         _typeRenames.Remove(key);
        //     }
        //
        //     Namespace = node.NamespaceFromSyntaxNode();
        //     return ret;
        // }

        [GeneratedRegex("^_([a-zA-Z0-9_]*)_e__(Union|Struct|FixedBuffer)$")]
        private partial Regex ClangSharpNestedStructRegex();
    }
}
