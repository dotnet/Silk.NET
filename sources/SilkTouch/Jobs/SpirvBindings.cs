// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.RegularExpressions;
using Silk.NET.SilkTouch.Mods;
using Silk.NET.SilkTouch.Naming;

namespace Silk.NET.SilkTouch.Jobs;

/// <summary>
/// Utilities used by the SPIRV-related bindings.
/// </summary>
internal static partial class SpirvBindings
{
    // Name affix categories
    public const string SpirvTypeSuffix = nameof(SpirvTypeSuffix);
    public const string SpirvStructSuffix = nameof(SpirvStructSuffix);
    public const string SpirvMaskNoneEnumMember = nameof(SpirvMaskNoneEnumMember);
    public const string SpirvMaskOrShiftEnumMember = nameof(SpirvMaskOrShiftEnumMember);
    public const string SpirvNoneEnumMember = nameof(SpirvNoneEnumMember);
    public const string SpirvFlagBits = nameof(SpirvFlagBits);
    public const string SpirvFlags = nameof(SpirvFlags);

    [GeneratedRegex("(?<Suffix>MaskNone)$")]
    public static partial Regex MaskNoneEnumMember();

    // SpvMemoryAccessAliasScopeINTELMaskMask seems like an oversight in SPIRV's own naming
    [GeneratedRegex("(?<Suffix>Mask|Shift|MaskMask)$")]
    public static partial Regex MaskOrShiftEnumMember();

    [GeneratedRegex("(?<Suffix>KHR|EXT|ALTERA|AMD|AMDX|ARM|GOOGLE|INTEL|NV|QCOM|VALVE)$")]
    public static partial Regex VendorSuffixes();

    [GeneratedRegex("(Conv|CONV|Context|CONTEXT)$")]
    public static partial Regex NotVendorSuffixes();

    public static void IdentifyVendorSuffix(
        IdentifyAffixes.IdentifyAffixesCallbackContext context,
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
