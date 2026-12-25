// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.RegularExpressions;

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

    [GeneratedRegex("(?<Suffix>MaskNone)$")]
    public static partial Regex MaskNoneEnumMember();

    // SpvMemoryAccessAliasScopeINTELMaskMask seems like an oversight in SPIRV's own naming
    [GeneratedRegex("(?<Suffix>Mask|Shift|MaskMask)$")]
    public static partial Regex MaskOrShiftEnumMember();
}
