// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Shadow;

/// <summary>
/// Contains options that tailor the strings produced by <see cref="MemberDiscriminators"/> for particular purposes.
/// </summary>
public struct MemberDiscriminatorOptions
{
    /// <summary>
    /// The default option, for identification purposes.
    /// </summary>
    public static readonly MemberDiscriminatorOptions Default = new()
    {
        IncludeContainingNamespace = true,
        IncludeContainingType = true,
        IncludeNonParameterTypes = false,
    };

    /// <summary>
    /// The discriminator strings are for duplicate member detection purposes. In practice, this means things like
    /// return types and field types are excluded from the strings.
    /// </summary>
    public static readonly MemberDiscriminatorOptions DuplicateMemberDetection = new()
    {
        IncludeContainingNamespace = false,
        IncludeContainingType = false,
        IncludeNonParameterTypes = false,
    };

    /// <summary>
    /// Whether the containing namespace of the type should be included in the string.
    /// </summary>
    public bool IncludeContainingNamespace;

    /// <summary>
    /// Whether the containing type name should be included in the string.
    /// </summary>
    public bool IncludeContainingType;

    /// <summary>
    /// Whether the non-parameter types of the member (e.g. the field type or the method return type) should be included
    /// in the string.
    /// </summary>
    /// <remarks>These are typically excluded when doing conflict detection.</remarks>
    public bool IncludeNonParameterTypes;

    /// <summary>
    /// Use this string instead of the given member's name in the discriminator string.
    /// </summary>
    public string? MemberNameOverride;
}
