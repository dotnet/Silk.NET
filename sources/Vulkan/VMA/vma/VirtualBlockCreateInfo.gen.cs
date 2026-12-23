// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVirtualBlockCreateInfo")]
public unsafe partial struct VirtualBlockCreateInfo
{
    [NativeName("size")]
    public ulong Size;

    [NativeName("flags")]
    public VirtualBlockCreateFlags Flags;

    [NativeName("pAllocationCallbacks")]
    public Silk.NET.Vulkan.AllocationCallbacks* PAllocationCallbacks;
}
