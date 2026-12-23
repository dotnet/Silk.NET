// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaAllocationCreateInfo")]
public unsafe partial struct AllocationCreateInfo
{
    [NativeName("flags")]
    public AllocationCreateFlags Flags;

    [NativeName("usage")]
    public MemoryUsage Usage;

    [NativeName("requiredFlags")]
    public Silk.NET.Vulkan.MemoryPropertyFlags RequiredFlags;

    [NativeName("preferredFlags")]
    public Silk.NET.Vulkan.MemoryPropertyFlags PreferredFlags;

    [NativeName("memoryTypeBits")]
    public uint MemoryTypeBits;

    [NativeName("pool")]
    public PoolHandle Pool;

    [NativeName("pUserData")]
    public void* PUserData;

    [NativeName("priority")]
    public float Priority;

    [NativeName("minAlignment")]
    public ulong MinAlignment;
}
