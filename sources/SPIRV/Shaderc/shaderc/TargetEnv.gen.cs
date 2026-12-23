// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_target_env")]
public enum TargetEnv : uint
{
    [NativeName("shaderc_target_env_vulkan")]
    Vulkan = 0,

    [NativeName("shaderc_target_env_default")]
    Default = Vulkan,

    [NativeName("shaderc_target_env_opengl")]
    Opengl = 1,

    [NativeName("shaderc_target_env_opengl_compat")]
    OpenglCompat = 2,

    [NativeName("shaderc_target_env_webgpu")]
    Webgpu = 3,
}
