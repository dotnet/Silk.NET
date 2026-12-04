// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_sampler_border_color")]
public enum CMslSamplerBorderColor : uint
{
    [NativeName("SPVC_MSL_SAMPLER_BORDER_COLOR_TRANSPARENT_BLACK")]
    TransparentBlack = 0,

    [NativeName("SPVC_MSL_SAMPLER_BORDER_COLOR_OPAQUE_BLACK")]
    OpaqueBlack = 1,

    [NativeName("SPVC_MSL_SAMPLER_BORDER_COLOR_OPAQUE_WHITE")]
    OpaqueWhite = 2,

    [NativeName("SPVC_MSL_SAMPLER_BORDER_COLOR_INT_MAX")]
    IntMax = 2147483647,
}
