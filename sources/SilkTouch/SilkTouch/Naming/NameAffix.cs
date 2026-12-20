// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.SilkTouch.Naming;

/// <summary>
/// Represents a parsed <see cref="NameAffixAttribute"/>.
/// </summary>
internal record struct NameAffix
{
    /// <summary>
    /// Creates a <see cref="NameAffixAttribute"/>.
    /// </summary>
    public NameAffix(NameAffixType Type, string Category, string Affix, bool IsReference = false)
    {
        this.Type = Type;
        this.Category = Category;
        this.Affix = Affix;
        this.IsReference = IsReference;
    }

    /// <summary>
    /// Creates a <see cref="NameAffixAttribute"/>.
    /// </summary>
    internal NameAffix(
        NameAffixType Type,
        string Category,
        string Affix,
        int DeclarationOrder,
        bool IsReference = false
    )
    {
        this.Type = Type;
        this.Category = Category;
        this.Affix = Affix;
        this.DeclarationOrder = DeclarationOrder;
        this.IsReference = IsReference;
    }

    /// <summary>
    /// The type of affix.
    /// </summary>
    public NameAffixType Type { get; set; }

    /// <summary>
    /// The category of the affix.
    /// </summary>
    public string Category { get; set; }

    /// <summary>
    /// The affix of the identifier.
    /// </summary>
    public string Affix { get; set; }

    /// <summary>
    /// Whether the affix uses the name of a referenced symbol.
    /// See <see cref="NameAffixer.AddReferencedNameAffix"/>.
    /// </summary>
    public bool IsReference { get; set; }

    /// <summary>
    /// The order that the attribute was declared in.
    /// 0 is the first and indicates that the affix is on the inside of the name.
    /// </summary>
    internal int DeclarationOrder { get; set; }
}
