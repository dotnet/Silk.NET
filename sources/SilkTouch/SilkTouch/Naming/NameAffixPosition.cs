// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.SilkTouch.Naming;

/// <summary>
/// The position of the name affix.
/// </summary>
public enum NameAffixPosition
{
    /// <summary>
    /// The affix goes on the inside of the name.
    /// </summary>
    /// <remarks>
    /// This is recommended to be used when identifying affixes that already exist on the name.
    /// This is because identifying affixes usually involves stripping existing/outer affixes first.
    /// </remarks>
    Inner,

    /// <summary>
    /// The affix goes on the outside of the name.
    /// </summary>
    Outer,
}
