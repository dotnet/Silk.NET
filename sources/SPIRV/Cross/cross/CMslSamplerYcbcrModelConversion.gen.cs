// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_sampler_ycbcr_model_conversion")]
public enum CMslSamplerYcbcrModelConversion : uint
{
    [NativeName("SPVC_MSL_SAMPLER_YCBCR_MODEL_CONVERSION_RGB_IDENTITY")]
    RgbIdentity = 0,

    [NativeName("SPVC_MSL_SAMPLER_YCBCR_MODEL_CONVERSION_YCBCR_IDENTITY")]
    YcbcrIdentity = 1,

    [NativeName("SPVC_MSL_SAMPLER_YCBCR_MODEL_CONVERSION_YCBCR_BT_709")]
    YcbcrBt709 = 2,

    [NativeName("SPVC_MSL_SAMPLER_YCBCR_MODEL_CONVERSION_YCBCR_BT_601")]
    YcbcrBt601 = 3,

    [NativeName("SPVC_MSL_SAMPLER_YCBCR_MODEL_CONVERSION_YCBCR_BT_2020")]
    YcbcrBt2020 = 4,

    [NativeName("SPVC_MSL_SAMPLER_YCBCR_MODEL_CONVERSION_INT_MAX")]
    IntMax = 2147483647,
}
