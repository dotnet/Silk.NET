// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Silk.NET.SilkTouch.Naming;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Silk.NET.SilkTouch.Mods;

/// <summary>
/// Common utilities related to manipulating attributes.
/// </summary>
public static class AttributeUtils
{
    /// <summary>
    /// Determines (naively) whether the given attribute syntax represents the specified attribute.
    /// </summary>
    /// <param name="node">The attribute syntax to check.</param>
    /// <param name="fullNameWithoutSuffix">
    /// The fully-qualified attribute name including the namespace but without the <c>Attribute</c> suffix.
    /// </param>
    /// <returns>Whether it is probably the specified attribute.</returns>
    public static bool IsAttribute(this AttributeSyntax node, string fullNameWithoutSuffix)
    {
        var sep = node.Name.ToString().Split("::").Last();
        var name = fullNameWithoutSuffix.Split('.').Last();
        return sep == name
            || sep == $"{name}Attribute"
            || sep.EndsWith(fullNameWithoutSuffix)
            || sep.EndsWith($"{fullNameWithoutSuffix}Attribute");
    }

    /// <summary>
    /// Checks whether the given attribute syntax lists contains the specified attribute.
    /// </summary>
    /// <param name="attributeLists">The attribute syntax lists to check.</param>
    /// <param name="fullNameWithoutSuffix">
    /// The fully-qualified attribute name including the namespace but without the <c>Attribute</c> suffix.
    /// </param>
    public static bool ContainsAttribute(
        this IEnumerable<AttributeListSyntax> attributeLists,
        string fullNameWithoutSuffix
    ) =>
        attributeLists.Any(list =>
            list.Attributes.Any(attribute => attribute.IsAttribute(fullNameWithoutSuffix))
        );

    /// <summary>
    /// Modifies the <see cref="DllImportAttribute"/>s the method may have to make them resistant to method identifier
    /// changes.
    /// </summary>
    /// <param name="node">The original method.</param>
    /// <returns>The modified method.</returns>
    public static MethodDeclarationSyntax WithRenameSafeAttributeLists(
        this MethodDeclarationSyntax node
    ) =>
        node.WithAttributeLists(
            List(
                node.AttributeLists.Select(x =>
                    x.WithAttributes(
                        SeparatedList(
                            x.Attributes.Select(y =>
                                y.IsAttribute("System.Runtime.InteropServices.DllImport")
                                && (
                                    y.ArgumentList?.Arguments.All(z =>
                                        z.NameEquals?.Name.ToString() != "EntryPoint"
                                    )
                                    ?? true
                                )
                                    ? y.AddArgumentListArguments(
                                        AttributeArgument(
                                                LiteralExpression(
                                                    SyntaxKind.StringLiteralExpression,
                                                    Literal(node.Identifier.ToString())
                                                )
                                            )
                                            .WithNameEquals(NameEquals("EntryPoint"))
                                    )
                                    : y
                            )
                        )
                    )
                )
            )
        );

    /// <summary>
    /// Adds <see cref="MaxOpt"/> to the given <see cref="MethodDeclarationSyntax"/>'s attribute lists.
    /// </summary>
    /// <param name="meth">The method.</param>
    /// <returns>The modified method.</returns>
    public static MethodDeclarationSyntax AddMaxOpt(this MethodDeclarationSyntax meth) =>
        meth.AddAttributeLists(MaxOpt);

    /// <summary>
    /// Gets the library name and entry-point for the given attribute list, or returns false if this is not a native
    /// interop function.
    /// </summary>
    /// <param name="attrLists">The attribute lists.</param>
    /// <param name="libraryName">The library name.</param>
    /// <param name="entryPoint">The entry-point.</param>
    /// <param name="callConv">The calling convention (if any).</param>
    /// <returns>Whether the native function info was found.</returns>
    public static bool GetNativeFunctionInfo(
        this IEnumerable<AttributeListSyntax> attrLists,
        [NotNullWhen(true)] out string? libraryName,
        out string? entryPoint,
        out string? callConv
    )
    {
        foreach (
            var attr in from attrList in attrLists
            from attr in attrList.Attributes
            where
                attr.IsAttribute("System.Runtime.InteropServices.DllImport")
                || attr.IsAttribute("Silk.NET.Core.NativeFunction")
            select attr
        )
        {
            libraryName =
                (attr.ArgumentList?.Arguments.First().Expression as LiteralExpressionSyntax)
                    ?.Token
                    .ValueText
                ?? throw new InvalidOperationException("DllImport was found but was not valid");
            entryPoint = (
                attr.ArgumentList?.Arguments.FirstOrDefault(x =>
                    x.NameEquals is not null
                    && x.NameEquals.Name.ToString() == nameof(DllImportAttribute.EntryPoint)
                )?.Expression as LiteralExpressionSyntax
            )
                ?.Token
                .ValueText;
            callConv = (
                attr.ArgumentList?.Arguments.FirstOrDefault(x =>
                    x.NameEquals is not null
                    && x.NameEquals.Name.ToString() == nameof(DllImportAttribute.CallingConvention)
                )?.Expression as MemberAccessExpressionSyntax
            )?.Name.ToString();
            return true;
        }

        libraryName = entryPoint = callConv = null;
        return false;
    }

    /// <summary>
    /// Adds a NativeFunctionAttribute if a <see cref="DllImportAttribute"/> is present on the
    /// <paramref name="original"/>.
    /// </summary>
    /// <param name="meth">The method to modify.</param>
    /// <param name="original">The original method.</param>
    /// <returns>The (possibly) modified method.</returns>
    /// <exception cref="InvalidOperationException">If a DllImportAttribute was found but wasn't valid.</exception>
    public static MethodDeclarationSyntax AddNativeFunction(
        this MethodDeclarationSyntax meth,
        MethodDeclarationSyntax original
    )
    {
        if (
            original.AttributeLists.GetNativeFunctionInfo(
                out var libName,
                out var entryPoint,
                out _
            )
        )
        {
            return meth.AddAttributeLists(
                AttributeList(
                    SingletonSeparatedList(
                        Attribute(IdentifierName("NativeFunction"))
                            .WithArgumentList(
                                AttributeArgumentList(
                                    SeparatedList(
                                        new[]
                                        {
                                            AttributeArgument(
                                                LiteralExpression(
                                                    SyntaxKind.StringLiteralExpression,
                                                    Literal(libName)
                                                )
                                            ),
                                            AttributeArgument(
                                                    LiteralExpression(
                                                        SyntaxKind.StringLiteralExpression,
                                                        Literal(
                                                            entryPoint ?? meth.Identifier.ToString()
                                                        )
                                                    )
                                                )
                                                .WithNameEquals(NameEquals("EntryPoint")),
                                        }
                                    )
                                )
                            )
                    )
                )
            );
        }

        return meth;
    }

    /// <summary>
    /// Gets the native name or returns the specified default.
    /// </summary>
    /// <remarks>
    /// The default usually should be the node's identifier.
    /// </remarks>
    public static string GetNativeNameOrDefault(
        this IEnumerable<AttributeListSyntax> attributeLists,
        SyntaxToken identifier
    )
    {
        if (TryGetNativeName(attributeLists, out var nativeName))
        {
            return nativeName;
        }

        return identifier.ToString();
    }

    /// <summary>
    /// Gets the native name or returns the specified default.
    /// </summary>
    /// <remarks>
    /// The default usually should be the node's identifier.
    /// </remarks>
    public static string GetNativeNameOrDefault(
        this IEnumerable<AttributeListSyntax> attributeLists,
        string defaultName
    )
    {
        if (TryGetNativeName(attributeLists, out var nativeName))
        {
            return nativeName;
        }

        return defaultName;
    }

    /// <summary>
    /// Gets the value of the native name attribute from the given attribute list.
    /// </summary>
    public static bool TryGetNativeName(
        this IEnumerable<AttributeListSyntax> attributeLists,
        [NotNullWhen(true)] out string? nativeName
    )
    {
        var nativeNameAttribute = attributeLists
            .SelectMany(list => list.Attributes)
            .FirstOrDefault(attribute => attribute.IsAttribute("Silk.NET.Core.NativeName"));
        if (nativeNameAttribute == null)
        {
            nativeName = null;
            return false;
        }

        var arg = nativeNameAttribute.ArgumentList?.Arguments[0];
        nativeName = (arg?.Expression as LiteralExpressionSyntax)?.Token.Value as string;

        return nativeName != null;
    }

    /// <summary>
    /// Ensures the attribute list contains the [Flags] attribute.
    /// </summary>
    public static SyntaxList<AttributeListSyntax> WithFlags(
        this IEnumerable<AttributeListSyntax> attributeLists,
        bool add = true
    )
    {
        if (add)
        {
            var list = List([.. attributeLists]);
            if (list.ContainsAttribute("System.Flags"))
            {
                return list;
            }

            return list.Add(
                AttributeList(SingletonSeparatedList(Attribute(IdentifierName("Flags"))))
            );
        }
        else
        {
            return List(
                attributeLists
                    .Select(list =>
                    {
                        var attributes = list.Attributes;
                        attributes =
                        [
                            .. attributes.Where(attribute =>
                                !attribute.IsAttribute("System.Flags")
                            ),
                        ];

                        return attributes.Count == 0 ? null : list.WithAttributes(attributes);
                    })
                    .Where(list => list != null)
                    .Cast<AttributeListSyntax>()
            );
        }
    }

    /// <summary>
    /// Sets or replaces the native name attribute in the given attribute list.
    /// </summary>
    public static SyntaxList<AttributeListSyntax> WithNativeName(
        this IEnumerable<AttributeListSyntax> attributeLists,
        string nativeName
    )
    {
        // C/C++ names can't start with @ and C# names starting with @ are represented without them in the semantic model
        nativeName = nativeName.TrimStart('@');

        var nativeNameAttribute = AttributeList([
            Attribute(
                IdentifierName("NativeName"),
                AttributeArgumentList([
                    AttributeArgument(
                        LiteralExpression(
                            SyntaxKind.StringLiteralExpression,
                            Literal($"\"{nativeName}\"", nativeName)
                        )
                    ),
                ])
            ),
        ]);

        return List(
            attributeLists
                .Select(list =>
                {
                    var attributes = list.Attributes;
                    attributes =
                    [
                        .. attributes.Where(attribute =>
                            !attribute.IsAttribute("Silk.NET.Core.NativeName")
                        ),
                    ];

                    return attributes.Count == 0 ? null : list.WithAttributes(attributes);
                })
                .Where(list => list != null)
                .Cast<AttributeListSyntax>()
                .Prepend(nativeNameAttribute)
        );
    }

    /// <summary>
    /// Retrieves the native type name within the given attribute list.
    /// </summary>
    /// <param name="attrs">The attributes.</param>
    /// <param name="requiredTargetSpecifier">
    /// The required attribute target specifier.
    /// Eg: <see cref="SyntaxKind.ReturnKeyword"/> for <c>[return: Attribute]</c>.
    /// </param>
    /// <returns>The native type name.</returns>
    public static string? GetNativeTypeName(
        this IEnumerable<AttributeListSyntax> attrs,
        SyntaxKind? requiredTargetSpecifier = null
    ) =>
        attrs
            .SelectMany(x =>
                (x.Target is null && requiredTargetSpecifier is null)
                || (requiredTargetSpecifier is { } rc && (x.Target?.Identifier.IsKind(rc) ?? false))
                    ? x.Attributes
                    : []
            )
            .FirstOrDefault(x => x.IsAttribute("Silk.NET.Core.NativeTypeName"))
            ?.ArgumentList?.Arguments.Select(x =>
                x.Expression.IsKind(SyntaxKind.StringLiteralExpression)
                    ? (x.Expression as LiteralExpressionSyntax)?.Token.Value
                    : null
            )
            .OfType<string>()
            .FirstOrDefault();

    /// <summary>
    /// Gets the native element type name indicated by the given attributes.
    /// </summary>
    /// <param name="attrs">The attributes.</param>
    /// <param name="info">The parsed native type info. Invalid if this method returns false.</param>
    /// <param name="requiredTargetSpecifier">
    /// The required attribute target specifier.
    /// Eg: <see cref="SyntaxKind.ReturnKeyword"/> for <c>[return: Attribute]</c>.
    /// </param>
    /// <returns>Whether the type name was successfully parsed.</returns>
    /// <remarks>
    /// This does not handle all of the possible cases.
    /// </remarks>
    public static bool TryParseNativeTypeName(
        this IEnumerable<AttributeListSyntax> attrs,
        out NativeTypeNameInfo info,
        SyntaxKind? requiredTargetSpecifier = null
    )
    {
        var nativeTypeNameString = attrs.GetNativeTypeName(requiredTargetSpecifier);
        var nativeTypeName = nativeTypeNameString.AsSpan();
        if (nativeTypeName.Length == 0)
        {
            // Name does not exist
            info = default;
            return false;
        }

        switch (nativeTypeName)
        {
            // Handle case: "#define NAME VALUE"
            case { } when nativeTypeName.StartsWith("#define "):
            {
                // Trim off the #define
                var nativeTypeSpan = nativeTypeName["#define ".Length..].Trim();

                var indexOfFirstSpace = nativeTypeSpan.IndexOf(' ');
                if (indexOfFirstSpace < 0)
                {
                    info = new NativeTypeNameInfo()
                    {
                        Name = nativeTypeName.ToString(),
                        Value = null,
                        IndirectionLevels = 0,
                        IsDefine = true,
                        IsConst = true,
                    };

                    return true;
                }

                var name = nativeTypeSpan[..indexOfFirstSpace];
                var value = nativeTypeSpan[indexOfFirstSpace..];

                info = new NativeTypeNameInfo()
                {
                    Name = name.ToString(),
                    Value = value.ToString(),
                    IndirectionLevels = 0,
                    IsDefine = true,
                    IsConst = true,
                };

                return true;
            }

            // Handle cases: "const NAME **", "NAME **"
            case { }:
            {
                // Trim off the const
                var isConst = false;
                if (nativeTypeName.StartsWith("const "))
                {
                    nativeTypeName = nativeTypeName["const ".Length..].Trim();
                    isConst = true;
                }

                // Isolate the name
                var indirectionLevels = nativeTypeName.Count('*');
                if (nativeTypeName.IndexOf('*') is not -1 and var idx)
                {
                    nativeTypeName = nativeTypeName[..idx];
                }
                nativeTypeName = nativeTypeName.Trim();

                if (nativeTypeName.ContainsAnyExcept(NameUtils.IdentifierChars))
                {
                    // Unsupported format
                    // Eg: const uint32_t[8]
                    info = default;
                    return false;
                }

                info = new NativeTypeNameInfo()
                {
                    Name = nativeTypeName.ToString(),
                    Value = null,
                    IndirectionLevels = indirectionLevels,
                    IsDefine = false,
                    IsConst = isConst,
                };

                return true;
            }
        }
    }

    /// <summary>
    /// Gets a native type name for a parameter.
    /// </summary>
    /// <param name="syntax">The parameter.</param>
    /// <returns>The native type name.</returns>
    public static string? GetNativeTypeName(this ParameterSyntax syntax) =>
        syntax.AttributeLists.GetNativeTypeName();

    /// <summary>
    /// Gets a native type name for the return type of a method.
    /// </summary>
    /// <param name="syntax">The method.</param>
    /// <returns>The native type name.</returns>
    public static string? GetNativeReturnTypeName(this BaseMethodDeclarationSyntax syntax) =>
        syntax.AttributeLists.GetNativeTypeName(SyntaxKind.ReturnKeyword);

    /// <summary>
    /// Gets an attribute list representing a <see cref="System.Runtime.CompilerServices.MethodImplAttribute"/> with
    /// <see cref="System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining"/> and
    /// <see cref="System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization"/> set.
    /// </summary>
    public static readonly AttributeListSyntax MaxOpt = AttributeList(
        SingletonSeparatedList(
            Attribute(IdentifierName("MethodImpl"))
                .WithArgumentList(
                    AttributeArgumentList(
                        SingletonSeparatedList(
                            AttributeArgument(
                                BinaryExpression(
                                    SyntaxKind.BitwiseOrExpression,
                                    MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        IdentifierName("MethodImplOptions"),
                                        IdentifierName("AggressiveInlining")
                                    ),
                                    MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        IdentifierName("MethodImplOptions"),
                                        IdentifierName("AggressiveOptimization")
                                    )
                                )
                            )
                        )
                    )
                )
        )
    );

    /// <summary>
    /// Gets an attribute list representing a <see cref="System.Diagnostics.CodeAnalysis.UnscopedRefAttribute"/>.
    /// </summary>
    public static readonly AttributeListSyntax UnscopedRef = AttributeList(
        SingletonSeparatedList(Attribute(IdentifierName("UnscopedRef")))
    );
}
