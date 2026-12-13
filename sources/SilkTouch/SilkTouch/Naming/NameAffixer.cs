// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Silk.NET.SilkTouch.Mods;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Silk.NET.SilkTouch.Naming;

/// <summary>
/// Handles the parsing and usage of <see cref="NameAffixAttribute"/>s.
/// </summary>
internal static class NameAffixer
{
    /// <summary>
    /// Reads the name affix data from the specified attribute lists.
    /// </summary>
    public static List<NameAffix> GetNameAffixes(
        this SyntaxList<AttributeListSyntax> attributeLists
    )
    {
        List<NameAffix> affixes = [];
        var declarationOrder = 0;
        foreach (var list in attributeLists)
        {
            foreach (var attribute in list.Attributes)
            {
                if (!attribute.IsAttribute("Silk.NET.Core.NameAffix"))
                {
                    continue;
                }

                var argumentList = attribute.ArgumentList;
                if (
                    argumentList == null
                    || argumentList.Arguments[0].Expression
                        is not LiteralExpressionSyntax { Token.Value: string type }
                    || argumentList.Arguments[1].Expression
                        is not LiteralExpressionSyntax { Token.Value: string category }
                )
                {
                    continue;
                }

                var affixType = type == "Prefix" ? NameAffixType.Prefix : NameAffixType.Suffix;

                if (
                    argumentList.Arguments[2].Expression is LiteralExpressionSyntax
                    {
                        Token.Value: string affix,
                    }
                )
                {
                    affixes.Add(new NameAffix(affixType, category, affix, declarationOrder));
                    declarationOrder++;
                }
                else if (
                    argumentList.Arguments[2].Expression is InvocationExpressionSyntax
                    {
                        Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" },
                        ArgumentList.Arguments: [{ Expression: var nameofExpression }],
                    }
                )
                {
                    affixes.Add(
                        new NameAffix(
                            affixType,
                            category,
                            nameofExpression.ToString(),
                            declarationOrder,
                            true
                        )
                    );
                    declarationOrder++;
                }
            }
        }

        return affixes;
    }

    /// <summary>
    /// Replaces the [NameAffix] attributes present in the provided attribute list with the specified name affixes.
    /// </summary>
    /// <remarks>
    /// The <see cref="NameAffix.DeclarationOrder"/> property is ignored.
    /// </remarks>
    public static SyntaxList<AttributeListSyntax> WithNameAffixes(
        this SyntaxList<AttributeListSyntax> attributeLists,
        IEnumerable<NameAffix> affixes
    ) =>
        List(
            attributeLists
                .Select(list =>
                {
                    var attributes = list.Attributes;
                    attributes =
                    [
                        .. attributes.Where(attribute =>
                            !attribute.IsAttribute("Silk.NET.Core.NameAffix")
                        ),
                    ];

                    return attributes.Count == 0 ? null : list.WithAttributes(attributes);
                })
                .Where(list => list != null)
                .Cast<AttributeListSyntax>()
                .Concat(affixes.Select(NameAffixAttribute))
        );

    /// <summary>
    /// Adds a [NameAffix] attribute to the given attribute list.
    /// </summary>
    /// <param name="attributeLists">The attribute lists to add the attribute to.</param>
    /// <param name="type">The affix type to add.</param>
    /// <param name="category">The affix category.</param>
    /// <param name="affix">The value of the affix.</param>
    /// <param name="addToInner">
    /// Use true if the affix comes from the inside of the name.
    /// Use false if not (outside or appended to end).
    /// True means that the attribute is added to the start of the attribute list, meaning that the affix is re-appended earlier.
    /// </param>
    public static SyntaxList<AttributeListSyntax> AddNameAffix(
        this IEnumerable<AttributeListSyntax> attributeLists,
        NameAffixType type,
        string category,
        string affix,
        bool addToInner = false
    )
    {
        var attribute = NameAffixAttribute(new NameAffix(type, category, affix));
        return addToInner ? [attribute, .. attributeLists] : [.. attributeLists, attribute];
    }

    /// <summary>
    /// This is similar to <see cref="AddNameAffix(IEnumerable{AttributeListSyntax},NameAffixType,string,string,bool)"/>
    /// but allows the name of another symbol to be referenced.
    /// <para/>
    /// This ensures transformations applied to the referenced symbol's name
    /// are also applied to this affix.
    /// </summary>
    /// <remarks>
    /// This allows compound names to be handled more cleanly.
    /// <para/>
    /// For simplicity, only names within the same name container are currently supported.
    /// This lets us skip sorting across different containers.
    /// This should cover most real world use cases since if something is nested and
    /// has the parent name as a prefix, then the prefix is likely unnecessary.
    /// </remarks>
    /// <example>
    /// For example, <c>PerformanceCounterDescriptionARM</c> can be used as a referenced prefix for <c>PerformanceCounterDescriptionARMName</c>.
    /// If <c>PerformanceCounterDescriptionARM</c> becomes <c>ARMPerformanceCounterDescription</c>,
    /// then <c>PerformanceCounterDescriptionARMName</c> will also be output as <c>ARMPerformanceCounterDescriptionName</c>.
    /// </example>
    public static SyntaxList<AttributeListSyntax> AddReferencedNameAffix(
        this IEnumerable<AttributeListSyntax> attributeLists,
        NameAffixType type,
        string category,
        string referencedAffix,
        bool addToInner = false
    )
    {
        var attribute = NameAffixAttribute(new NameAffix(type, category, referencedAffix, true));
        return addToInner ? [attribute, .. attributeLists] : [.. attributeLists, attribute];
    }

    /// <summary>
    /// Creates a [NameAffix] attribute.
    /// </summary>
    /// <remarks>
    /// Prefer <see cref="AddNameAffix"/> or <see cref="AddReferencedNameAffix"/> for normal use.
    /// </remarks>
    public static AttributeListSyntax NameAffixAttribute(NameAffix affix)
    {
        var affixType = affix.Type switch
        {
            NameAffixType.Prefix => "Prefix",
            NameAffixType.Suffix => "Suffix",
            _ => throw new ArgumentOutOfRangeException(nameof(affix)),
        };

        var typeArgument = AttributeArgument(
            LiteralExpression(
                SyntaxKind.StringLiteralExpression,
                Literal($"\"{affixType}\"", affixType)
            )
        );

        var categoryArgument = AttributeArgument(
            LiteralExpression(
                SyntaxKind.StringLiteralExpression,
                Literal($"\"{affix.Category}\"", affix.Category)
            )
        );

        AttributeArgumentSyntax affixArgument;
        if (affix.IsReference)
        {
            // nameof(referencedAffix)
            affixArgument = AttributeArgument(
                InvocationExpression(
                        IdentifierName(
                            Identifier(
                                TriviaList(),
                                SyntaxKind.NameOfKeyword,
                                "nameof",
                                "nameof",
                                TriviaList()
                            )
                        )
                    )
                    .WithArgumentList(
                        ArgumentList(SingletonSeparatedList(Argument(ParseTypeName(affix.Affix))))
                    )
            );
        }
        else
        {
            affixArgument = AttributeArgument(
                LiteralExpression(
                    SyntaxKind.StringLiteralExpression,
                    Literal($"\"{affix.Affix}\"", affix.Affix)
                )
            );
        }

        var argumentList = AttributeArgumentList([typeArgument, categoryArgument, affixArgument]);
        var attribute = AttributeList([Attribute(IdentifierName("NameAffix"), argumentList)]);
        return attribute;
    }

    /// <summary>
    /// Applies the specified affixes to the specified name.
    /// </summary>
    /// <remarks>
    /// <see cref="PrettifyNames"/> has a much configurable version of this method.
    /// That version is intentionally not exposed since configuration of affixes should be left to the user.
    /// </remarks>
    /// <param name="name">The name to apply affixes to.</param>
    /// <param name="affixes">The affixes to apply.</param>
    /// <returns>The name with affixes applied.</returns>
    public static string ApplyAffixes(string name, IEnumerable<NameAffix> affixes)
    {
        var affixesList = new List<NameAffix>(affixes);
        if (affixesList.Count == 0)
        {
            return name;
        }

        // Sort affixes so that the inner affixes are first
        affixesList.Sort(
            static (a, b) =>
            {
                // Sort by ascending declaration order
                // Lower declaration order means the affix is closer to the inside of the name
                return a.DeclarationOrder.CompareTo(b.DeclarationOrder);
            }
        );

        foreach (var affix in affixesList)
        {
            var affixValue = affix.Affix.LastIndexOf('.') is var index and >= 0
                ? affix.Affix[(index + 1)..]
                : affix.Affix;

            if (affix.Type == NameAffixType.Prefix)
            {
                name = affixValue + name;
            }
            else
            {
                name += affixValue;
            }
        }

        return name;
    }

    /// <summary>
    /// Strips the specified affixes from the specified name.
    /// Affixes not present on the name will be ignored.
    /// </summary>
    /// <param name="name">The name to strip affixes from.</param>
    /// <param name="affixes">The affixes to remove.</param>
    /// <returns>The name with affixes stripped.</returns>
    public static string StripAffixes(string name, IEnumerable<NameAffix> affixes)
    {
        var affixesList = new List<NameAffix>(affixes);
        if (affixesList.Count == 0)
        {
            return name;
        }

        // Sort affixes so that the outer affixes are first
        affixesList.Sort(
            static (a, b) =>
            {
                // Sort so that prefixes are first
                if (a.Type != b.Type)
                {
                    return ((int)a.Type).CompareTo((int)b.Type);
                }

                // Then by descending declaration order
                // Lower declaration order means the affix is closer to the inside of the name
                return -a.DeclarationOrder.CompareTo(b.DeclarationOrder);
            }
        );

        var firstSuffixI = 0;
        for (; firstSuffixI < affixesList.Count; firstSuffixI++)
        {
            if (affixesList[firstSuffixI].Type == NameAffixType.Suffix)
            {
                break;
            }
        }

        var prefixes = CollectionsMarshal.AsSpan(affixesList)[..firstSuffixI];
        var suffixes = CollectionsMarshal.AsSpan(affixesList)[firstSuffixI..];

        RemoveSide(true, prefixes);
        RemoveSide(false, suffixes);

        return name;

        void RemoveSide(bool isPrefix, Span<NameAffix> nameAffixes)
        {
            while (nameAffixes.Length > 0)
            {
                var removedAffix = false;
                for (var i = 0; i < nameAffixes.Length; i++)
                {
                    var affix = nameAffixes[i];
                    var affixValue = affix.Affix.LastIndexOf('.') is var index and >= 0
                        ? affix.Affix[(index + 1)..]
                        : affix.Affix;

                    if (isPrefix ? name.StartsWith(affixValue) : name.EndsWith(affixValue))
                    {
                        name = isPrefix ? name[affixValue.Length..] : name[..^affixValue.Length];

                        nameAffixes = RemoveAt(nameAffixes, i);
                        removedAffix = true;
                        break;
                    }
                }

                if (!removedAffix)
                {
                    break;
                }
            }
        }

        // Removes the element at i by moving it to the end and slicing the span
        // The order of the remaining elements is maintained
        Span<NameAffix> RemoveAt(Span<NameAffix> nameAffixes, int i)
        {
            var removed = nameAffixes[i];
            if (nameAffixes.Length == 1)
            {
                return [];
            }

            nameAffixes[(i + 1)..].CopyTo(nameAffixes[..^1]);
            nameAffixes[^1] = removed;

            return nameAffixes[..^1];
        }
    }
}
