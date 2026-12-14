// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.RegularExpressions;

namespace Silk.NET.SilkTouch.Jobs;

/// <summary>
/// Utilities used by the SPIRV-related bindings.
/// </summary>
internal static partial class SpirvBindings
{
    // SpvMemoryAccessAliasScopeINTELMaskMask seems like an oversight in SPIRV's own naming
    [GeneratedRegex("(?<Suffix>Mask|Shift|MaskMask)$")]
    public static partial Regex MaskOrShift();

    [GeneratedRegex("(?<Suffix>KHR|EXT|ALTERA|AMD|AMDX|ARM|GOOGLE|INTEL|NV|QCOM|VALVE)$")]
    public static partial Regex VendorSuffixes();

    [GeneratedRegex("(Conv|CONV|Context|CONTEXT)$")]
    public static partial Regex NotVendorSuffixes();
}
