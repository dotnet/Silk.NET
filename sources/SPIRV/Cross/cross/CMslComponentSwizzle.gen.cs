// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_component_swizzle")]
public enum CMslComponentSwizzle : uint
{
    [NativeName("SPVC_MSL_COMPONENT_SWIZZLE_IDENTITY")]
    Identity = 0,

    [NativeName("SPVC_MSL_COMPONENT_SWIZZLE_ZERO")]
    Zero = 1,

    [NativeName("SPVC_MSL_COMPONENT_SWIZZLE_ONE")]
    One = 2,

    [NativeName("SPVC_MSL_COMPONENT_SWIZZLE_R")]
    R = 3,

    [NativeName("SPVC_MSL_COMPONENT_SWIZZLE_G")]
    G = 4,

    [NativeName("SPVC_MSL_COMPONENT_SWIZZLE_B")]
    B = 5,

    [NativeName("SPVC_MSL_COMPONENT_SWIZZLE_A")]
    A = 6,

    [NativeName("SPVC_MSL_COMPONENT_SWIZZLE_INT_MAX")]
    IntMax = 2147483647,
}
