// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Silk.NET.SilkTouch.Naming;

namespace Silk.NET.SilkTouch.Mods;

/// <summary>
/// Identifies affixes on names according to the provided configuration.
/// </summary>
public class IdentifyAffixes(IdentifyAffixes.Configuration config) : IMod
{
    /// <summary>
    /// The configuration for the <see cref="IdentifyAffixes"/> mod.
    /// </summary>
    public record Configuration
    {
        /// <summary>
        /// This callback will be called once for each name processed by <see cref="IdentifyAffixes"/>.
        /// Use this to identify the name's affixes.
        /// </summary>
        public IdentifyAffixesCallback? IdentifyAffixes { get; init; }
    }

    /// <summary>
    /// Returns a list of attributes given the provided names and existing list of attributes.
    /// </summary>
    public delegate void IdentifyAffixesCallback(IdentifyAffixesCallbackContext context);

    /// <summary>
    /// Context provided to <see cref="IdentifyAffixesCallback"/>.
    /// </summary>
    public class IdentifyAffixesCallbackContext
    {
        /// <summary>
        /// The native name of the member.
        /// </summary>
        /// <remarks>
        /// Prefer using <see name="UnaffixedName"/> since
        /// <see name="NativeName"/> does not represent the actual name in use.
        /// </remarks>
        public string NativeName { get; internal set; } = "";

        /// <summary>
        /// The managed name of the member, with affixes kept.
        /// </summary>
        /// <remarks>
        /// Prefer using <see name="UnaffixedName"/> since
        /// <see name="AffixedName"/> may already contain identified affixes.
        /// </remarks>
        public string AffixedName { get; internal set; } = "";

        /// <summary>
        /// The managed name of the member, with affixes stripped.
        /// </summary>
        public string UnaffixedName { get; internal set; } = "";

        /// <summary>
        /// The syntax node corresponding to the member.
        /// </summary>
        public MemberDeclarationSyntax Node { get; internal set; } = null!;

        /// <summary>
        /// The attribute lists declared on the member.
        /// </summary>
        internal SyntaxList<AttributeListSyntax> AttributeLists { get; set; }

        /// <summary>
        /// Creates a <see cref="IdentifyAffixesCallbackContext"/>.
        /// </summary>
        internal IdentifyAffixesCallbackContext() { }

        /// <summary>
        /// Adds a name affix to the name.
        /// </summary>
        /// <param name="position">The position of the affix within the name.</param>
        /// <param name="type">The affix type to add.</param>
        /// <param name="category">The affix category.</param>
        /// <param name="affix">The value of the affix.</param>
        public void AddNameAffix(
            NameAffixPosition position,
            NameAffixType type,
            string category,
            string affix
        ) => AttributeLists = AttributeLists.AddNameAffix(position, type, category, affix);
    }

    /// <inheritdoc />
    public async Task ExecuteAsync(IModContext ctx, CancellationToken ct = default)
    {
        if (config.IdentifyAffixes == null)
        {
            return;
        }

        var project = ctx.SourceProject;

        var rewriter = new Rewriter(config.IdentifyAffixes);
        foreach (var docId in project.DocumentIds)
        {
            var doc =
                project.GetDocument(docId)
                ?? throw new InvalidOperationException("Document missing");
            project = doc.WithSyntaxRoot(
                rewriter.Visit(await doc.GetSyntaxRootAsync(ct))
                    ?? throw new InvalidOperationException("Visit returned null.")
            ).Project;
        }

        ctx.SourceProject = project;
    }

    private class Rewriter(IdentifyAffixesCallback identifyAffixes) : CSharpSyntaxRewriter
    {
        private readonly IdentifyAffixesCallbackContext _context = new();

        private SyntaxList<AttributeListSyntax> ProcessName(
            SyntaxToken identifier,
            SyntaxList<AttributeListSyntax> attributeLists,
            MemberDeclarationSyntax node
        )
        {
            var nativeName = attributeLists.GetNativeNameOrDefault(identifier);
            var affixedName = identifier.ToString().TrimStart('@');
            var affixes = attributeLists.GetNameAffixes();
            var unaffixedName = NameAffixer.StripAffixes(affixedName, affixes);

            _context.NativeName = nativeName;
            _context.AffixedName = affixedName;
            _context.UnaffixedName = unaffixedName;
            _context.AttributeLists = attributeLists;
            _context.Node = node;
            identifyAffixes.Invoke(_context);

            return _context.AttributeLists;
        }

        // ----- Types -----

        public override SyntaxNode VisitClassDeclaration(ClassDeclarationSyntax node)
        {
            var originalNode = node;
            node = (ClassDeclarationSyntax)base.VisitClassDeclaration(node)!;
            return node.WithAttributeLists(
                ProcessName(node.Identifier, node.AttributeLists, originalNode)
            );
        }

        public override SyntaxNode VisitStructDeclaration(StructDeclarationSyntax node)
        {
            var originalNode = node;
            node = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;
            return node.WithAttributeLists(
                ProcessName(node.Identifier, node.AttributeLists, originalNode)
            );
        }

        public override SyntaxNode VisitEnumDeclaration(EnumDeclarationSyntax node)
        {
            var originalNode = node;
            node = (EnumDeclarationSyntax)base.VisitEnumDeclaration(node)!;
            return node.WithAttributeLists(
                ProcessName(node.Identifier, node.AttributeLists, originalNode)
            );
        }

        public override SyntaxNode VisitDelegateDeclaration(DelegateDeclarationSyntax node)
        {
            var originalNode = node;
            node = (DelegateDeclarationSyntax)base.VisitDelegateDeclaration(node)!;
            return node.WithAttributeLists(
                ProcessName(node.Identifier, node.AttributeLists, originalNode)
            );
        }

        // ----- Members -----

        public override SyntaxNode VisitEnumMemberDeclaration(EnumMemberDeclarationSyntax node)
        {
            var originalNode = node;
            node = (EnumMemberDeclarationSyntax)base.VisitEnumMemberDeclaration(node)!;
            return node.WithAttributeLists(
                ProcessName(node.Identifier, node.AttributeLists, originalNode)
            );
        }

        public override SyntaxNode VisitFieldDeclaration(FieldDeclarationSyntax node)
        {
            var originalNode = node;
            var firstVariable = node.Declaration.Variables.First();
            return node.WithAttributeLists(
                ProcessName(firstVariable.Identifier, node.AttributeLists, originalNode)
            );
        }

        public override SyntaxNode VisitPropertyDeclaration(PropertyDeclarationSyntax node)
        {
            var originalNode = node;
            node = (PropertyDeclarationSyntax)base.VisitPropertyDeclaration(node)!;
            return node.WithAttributeLists(
                ProcessName(node.Identifier, node.AttributeLists, originalNode)
            );
        }

        public override SyntaxNode VisitMethodDeclaration(MethodDeclarationSyntax node)
        {
            var originalNode = node;
            node = (MethodDeclarationSyntax)base.VisitMethodDeclaration(node)!;
            return node.WithAttributeLists(
                ProcessName(node.Identifier, node.AttributeLists, originalNode)
            );
        }
    }
}
