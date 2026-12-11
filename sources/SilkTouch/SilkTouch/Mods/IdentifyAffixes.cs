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
    /// <remarks>
    /// Prefer using the <paramref name="unaffixedName"/> since
    /// the <paramref name="affixedName"/> may already contain identified affixes.
    /// </remarks>
    /// <param name="nativeName">The native name of the member.</param>
    /// <param name="affixedName">The managed name of the member, with affixes kept.</param>
    /// <param name="unaffixedName">The managed name of the member, with affixes stripped.</param>
    /// <param name="attributes">The existing list of attributes declared on the member.</param>
    /// <param name="node">The syntax node for the member.</param>
    public delegate SyntaxList<AttributeListSyntax> IdentifyAffixesCallback(
        string nativeName,
        string affixedName,
        string unaffixedName,
        SyntaxList<AttributeListSyntax> attributes,
        MemberDeclarationSyntax node
    );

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
        private SyntaxList<AttributeListSyntax> ProcessName(
            SyntaxToken identifier,
            SyntaxList<AttributeListSyntax> attributeLists,
            MemberDeclarationSyntax member
        )
        {
            var nativeName = attributeLists.GetNativeNameOrDefault(identifier);
            var affixedName = identifier.ToString().TrimStart('@');
            var affixes = attributeLists.GetNameAffixes();
            var unaffixedName = NameAffixer.StripAffixes(affixedName, affixes);

            return identifyAffixes.Invoke(
                nativeName,
                affixedName,
                unaffixedName,
                attributeLists,
                member
            );
        }

        // ----- Types -----

        public override SyntaxNode VisitClassDeclaration(ClassDeclarationSyntax node)
        {
            node = (ClassDeclarationSyntax)base.VisitClassDeclaration(node)!;
            return node.WithAttributeLists(ProcessName(node.Identifier, node.AttributeLists, node));
        }

        public override SyntaxNode VisitStructDeclaration(StructDeclarationSyntax node)
        {
            node = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;
            return node.WithAttributeLists(ProcessName(node.Identifier, node.AttributeLists, node));
        }

        public override SyntaxNode VisitEnumDeclaration(EnumDeclarationSyntax node)
        {
            node = (EnumDeclarationSyntax)base.VisitEnumDeclaration(node)!;
            return node.WithAttributeLists(ProcessName(node.Identifier, node.AttributeLists, node));
        }

        public override SyntaxNode VisitDelegateDeclaration(DelegateDeclarationSyntax node)
        {
            node = (DelegateDeclarationSyntax)base.VisitDelegateDeclaration(node)!;
            return node.WithAttributeLists(ProcessName(node.Identifier, node.AttributeLists, node));
        }

        // ----- Members -----

        public override SyntaxNode VisitEnumMemberDeclaration(EnumMemberDeclarationSyntax node)
        {
            node = (EnumMemberDeclarationSyntax)base.VisitEnumMemberDeclaration(node)!;
            return node.WithAttributeLists(ProcessName(node.Identifier, node.AttributeLists, node));
        }

        public override SyntaxNode VisitFieldDeclaration(FieldDeclarationSyntax node)
        {
            var firstVariable = node.Declaration.Variables.First();
            return node.WithAttributeLists(
                ProcessName(firstVariable.Identifier, node.AttributeLists, node)
            );
        }

        public override SyntaxNode VisitPropertyDeclaration(PropertyDeclarationSyntax node)
        {
            node = (PropertyDeclarationSyntax)base.VisitPropertyDeclaration(node)!;
            return node.WithAttributeLists(ProcessName(node.Identifier, node.AttributeLists, node));
        }

        public override SyntaxNode VisitMethodDeclaration(MethodDeclarationSyntax node)
        {
            node = (MethodDeclarationSyntax)base.VisitMethodDeclaration(node)!;
            return node.WithAttributeLists(ProcessName(node.Identifier, node.AttributeLists, node));
        }
    }
}
