// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemoryModel_")]
public enum VMemoryModel : uint
{
    [NativeName("SpvMemoryModelSimple")]
    Simple = 0,

    [NativeName("SpvMemoryModelGLSL450")]
    Glsl450 = 1,

    [NativeName("SpvMemoryModelOpenCL")]
    OpenCL = 2,

    [NativeName("SpvMemoryModelVulkan")]
    Vulkan = 3,

    [NativeName("SpvMemoryModelVulkanKHR")]
    VulkanKhr = 3,

    [NativeName("SpvMemoryModelMax")]
    Max = 2147483647,
}
