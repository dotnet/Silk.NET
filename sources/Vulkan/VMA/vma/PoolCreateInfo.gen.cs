// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaPoolCreateInfo")]
public unsafe partial struct PoolCreateInfo
{
    [NativeName("memoryTypeIndex")]
    public uint MemoryTypeIndex;

    [NativeName("flags")]
    public PoolCreateFlags Flags;

    [NativeName("blockSize")]
    public ulong BlockSize;

    [NativeName("minBlockCount")]
    public nuint MinBlockCount;

    [NativeName("maxBlockCount")]
    public nuint MaxBlockCount;

    [NativeName("priority")]
    public float Priority;

    [NativeName("minAllocationAlignment")]
    public ulong MinAllocationAlignment;

    [NativeName("pMemoryAllocateNext")]
    public void* PMemoryAllocateNext;
}
