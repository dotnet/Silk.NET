// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_env_version")]
public enum EnvVersion : uint
{
    [NativeName("shaderc_env_version_opengl_4_5")]
    Opengl4x5 = 450,

    [NativeName("shaderc_env_version_webgpu")]
    Webgpu = 451,

    [NativeName("shaderc_env_version_vulkan_1_0")]
    Vulkan1x0 = 4194304,

    [NativeName("shaderc_env_version_vulkan_1_1")]
    Vulkan1x1 = 4198400,

    [NativeName("shaderc_env_version_vulkan_1_2")]
    Vulkan1x2 = 4202496,

    [NativeName("shaderc_env_version_vulkan_1_3")]
    Vulkan1x3 = 4206592,

    [NativeName("shaderc_env_version_vulkan_1_4")]
    Vulkan1x4 = 4210688,
}
