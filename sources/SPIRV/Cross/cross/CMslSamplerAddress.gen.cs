// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_sampler_address")]
public enum CMslSamplerAddress : uint
{
    [NativeName("SPVC_MSL_SAMPLER_ADDRESS_CLAMP_TO_ZERO")]
    ClampToZero = 0,

    [NativeName("SPVC_MSL_SAMPLER_ADDRESS_CLAMP_TO_EDGE")]
    ClampToEdge = 1,

    [NativeName("SPVC_MSL_SAMPLER_ADDRESS_CLAMP_TO_BORDER")]
    ClampToBorder = 2,

    [NativeName("SPVC_MSL_SAMPLER_ADDRESS_REPEAT")]
    Repeat = 3,

    [NativeName("SPVC_MSL_SAMPLER_ADDRESS_MIRRORED_REPEAT")]
    MirroredRepeat = 4,

    [NativeName("SPVC_MSL_SAMPLER_ADDRESS_INT_MAX")]
    IntMax = 2147483647,
}
