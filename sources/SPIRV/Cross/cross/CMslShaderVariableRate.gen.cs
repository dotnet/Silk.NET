// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_shader_variable_rate")]
public enum CMslShaderVariableRate : uint
{
    [NativeName("SPVC_MSL_SHADER_VARIABLE_RATE_PER_VERTEX")]
    PerVertex = 0,

    [NativeName("SPVC_MSL_SHADER_VARIABLE_RATE_PER_PRIMITIVE")]
    PerPrimitive = 1,

    [NativeName("SPVC_MSL_SHADER_VARIABLE_RATE_PER_PATCH")]
    PerPatch = 2,

    [NativeName("SPVC_MSL_SHADER_VARIABLE_RATE_INT_MAX")]
    IntMax = 2147483647,
}
