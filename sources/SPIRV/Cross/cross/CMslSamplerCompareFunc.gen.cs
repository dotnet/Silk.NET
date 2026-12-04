// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_sampler_compare_func")]
public enum CMslSamplerCompareFunc : uint
{
    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_NEVER")]
    Never = 0,

    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_LESS")]
    Less = 1,

    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_LESS_EQUAL")]
    LessEqual = 2,

    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_GREATER")]
    Greater = 3,

    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_GREATER_EQUAL")]
    GreaterEqual = 4,

    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_EQUAL")]
    Equal = 5,

    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_NOT_EQUAL")]
    NotEqual = 6,

    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_ALWAYS")]
    Always = 7,

    [NativeName("SPVC_MSL_SAMPLER_COMPARE_FUNC_INT_MAX")]
    IntMax = 2147483647,
}
