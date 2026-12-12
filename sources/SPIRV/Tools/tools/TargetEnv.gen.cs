// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_target_env")]
public enum TargetEnv : uint
{
    [NativeName("SPV_ENV_UNIVERSAL_1_0")]
    Universal1x0 = 0,

    [NativeName("SPV_ENV_VULKAN_1_0")]
    Vulkan1x0 = 1,

    [NativeName("SPV_ENV_UNIVERSAL_1_1")]
    Universal1x1 = 2,

    [NativeName("SPV_ENV_OPENCL_2_1")]
    Opencl2x1 = 3,

    [NativeName("SPV_ENV_OPENCL_2_2")]
    Opencl2x2 = 4,

    [NativeName("SPV_ENV_OPENGL_4_0")]
    Opengl4x0 = 5,

    [NativeName("SPV_ENV_OPENGL_4_1")]
    Opengl4x1 = 6,

    [NativeName("SPV_ENV_OPENGL_4_2")]
    Opengl4x2 = 7,

    [NativeName("SPV_ENV_OPENGL_4_3")]
    Opengl4x3 = 8,

    [NativeName("SPV_ENV_OPENGL_4_5")]
    Opengl4x5 = 9,

    [NativeName("SPV_ENV_UNIVERSAL_1_2")]
    Universal1x2 = 10,

    [NativeName("SPV_ENV_OPENCL_1_2")]
    Opencl1x2 = 11,

    [NativeName("SPV_ENV_OPENCL_EMBEDDED_1_2")]
    OpenclEmbedded1x2 = 12,

    [NativeName("SPV_ENV_OPENCL_2_0")]
    Opencl2x0 = 13,

    [NativeName("SPV_ENV_OPENCL_EMBEDDED_2_0")]
    OpenclEmbedded2x0 = 14,

    [NativeName("SPV_ENV_OPENCL_EMBEDDED_2_1")]
    OpenclEmbedded2x1 = 15,

    [NativeName("SPV_ENV_OPENCL_EMBEDDED_2_2")]
    OpenclEmbedded2x2 = 16,

    [NativeName("SPV_ENV_UNIVERSAL_1_3")]
    Universal1x3 = 17,

    [NativeName("SPV_ENV_VULKAN_1_1")]
    Vulkan1x1 = 18,

    [NativeName("SPV_ENV_WEBGPU_0")]
    Webgpu0 = 19,

    [NativeName("SPV_ENV_UNIVERSAL_1_4")]
    Universal1x4 = 20,

    [NativeName("SPV_ENV_VULKAN_1_1_SPIRV_1_4")]
    Vulkan1x1Spirv1x4 = 21,

    [NativeName("SPV_ENV_UNIVERSAL_1_5")]
    Universal1x5 = 22,

    [NativeName("SPV_ENV_VULKAN_1_2")]
    Vulkan1x2 = 23,

    [NativeName("SPV_ENV_UNIVERSAL_1_6")]
    Universal1x6 = 24,

    [NativeName("SPV_ENV_VULKAN_1_3")]
    Vulkan1x3 = 25,

    [NativeName("SPV_ENV_VULKAN_1_4")]
    Vulkan1x4 = 26,

    [NativeName("SPV_ENV_MAX")]
    Max = 27,
}
