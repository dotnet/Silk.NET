// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_text_to_binary_options_t")]
public enum TextToBinaryOptionsT : uint
{
    [NativeName("SPV_TEXT_TO_BINARY_OPTION_NONE")]
    TextToBinaryOptionNone = 1,

    [NativeName("SPV_TEXT_TO_BINARY_OPTION_PRESERVE_NUMERIC_IDS")]
    TextToBinaryOptionPreserveNumericIds = 2,

    [NativeName("SPV_FORCE_32BIT_spv_text_to_binary_options_t")]
    Force32BitSpvTextToBinaryOptionsT = 2147483647,
}
