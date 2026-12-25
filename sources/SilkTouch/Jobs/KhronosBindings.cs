// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.RegularExpressions;
using Silk.NET.SilkTouch.Mods;
using Silk.NET.SilkTouch.Naming;

namespace Silk.NET.SilkTouch.Jobs;

/// <summary>
/// Utilities used by the Khronos-related bindings.
/// </summary>
/// <remarks>
/// Note that <see cref="MixKhronosData"/> handles APIs that have a Khronos XML.
/// </remarks>
internal static partial class KhronosBindings
{
    // Name affix categories
    public const string KhronosTypeSuffix = nameof(KhronosTypeSuffix);
    public const string KhronosFlagBits = nameof(KhronosFlagBits);
    public const string KhronosFlags = nameof(KhronosFlags);

    [GeneratedRegex(
        "(?<Suffix>KHR|EXT|ALTERA|AMD|AMDX|ARM|GOOGLE|INTEL|NV|QCOM|VALVE)$",
        RegexOptions.IgnoreCase
    )]
    public static partial Regex VendorSuffixes();

    [GeneratedRegex("(Conv|CONV|Context|CONTEXT|_env|_text)$")]
    public static partial Regex NotVendorSuffixes();

    public static void IdentifyVendorSuffix(
        IdentifyAffixes.CallbackContext context,
        ref string name
    )
    {
        var vendorSuffixesMatch = VendorSuffixes().Match(name);
        if (vendorSuffixesMatch.Success && !NotVendorSuffixes().IsMatch(name))
        {
            name = name[..^vendorSuffixesMatch.Groups["Suffix"].Length];
            context.AddNameAffix(
                NameAffixPosition.Inner,
                NameAffixType.Suffix,
                NameAffixes.KhronosVendor,
                vendorSuffixesMatch.Groups["Suffix"].Value
            );
        }
    }
}
