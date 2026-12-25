// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaAllocationInfo")]
public unsafe partial struct AllocationInfo
{
    [NativeName("memoryType")]
    public uint MemoryType;

    [NativeName("deviceMemory")]
    public Silk.NET.Vulkan.DeviceMemoryHandle DeviceMemory;

    [NativeName("offset")]
    public ulong Offset;

    [NativeName("size")]
    public ulong Size;

    [NativeName("pMappedData")]
    public void* PMappedData;

    [NativeName("pUserData")]
    public void* PUserData;

    [NativeName("pName")]
    public sbyte* PName;
}
