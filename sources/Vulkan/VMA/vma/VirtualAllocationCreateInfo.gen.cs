// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVirtualAllocationCreateInfo")]
public unsafe partial struct VirtualAllocationCreateInfo
{
    [NativeName("size")]
    public ulong Size;

    [NativeName("alignment")]
    public ulong Alignment;

    [NativeName("flags")]
    public VirtualAllocationCreateFlags Flags;

    [NativeName("pUserData")]
    public void* PUserData;
}
