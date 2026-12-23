// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaAllocatorCreateFlagBits")]
public enum AllocatorCreateFlagBits : uint
{
    [NativeName("VMA_ALLOCATOR_CREATE_EXTERNALLY_SYNCHRONIZED_BIT")]
    ExternallySynchronizedBit = 1,

    [NativeName("VMA_ALLOCATOR_CREATE_KHR_DEDICATED_ALLOCATION_BIT")]
    KhrDedicatedAllocationBit = 2,

    [NativeName("VMA_ALLOCATOR_CREATE_KHR_BIND_MEMORY2_BIT")]
    KhrBindMemory2Bit = 4,

    [NativeName("VMA_ALLOCATOR_CREATE_EXT_MEMORY_BUDGET_BIT")]
    ExtMemoryBudgetBit = 8,

    [NativeName("VMA_ALLOCATOR_CREATE_AMD_DEVICE_COHERENT_MEMORY_BIT")]
    AmdDeviceCoherentMemoryBit = 16,

    [NativeName("VMA_ALLOCATOR_CREATE_BUFFER_DEVICE_ADDRESS_BIT")]
    BufferDeviceAddressBit = 32,

    [NativeName("VMA_ALLOCATOR_CREATE_EXT_MEMORY_PRIORITY_BIT")]
    ExtMemoryPriorityBit = 64,

    [NativeName("VMA_ALLOCATOR_CREATE_KHR_MAINTENANCE4_BIT")]
    KhrMaintenance4Bit = 128,

    [NativeName("VMA_ALLOCATOR_CREATE_KHR_MAINTENANCE5_BIT")]
    KhrMaintenance5Bit = 256,

    [NativeName("VMA_ALLOCATOR_CREATE_KHR_EXTERNAL_MEMORY_WIN32_BIT")]
    KhrExternalMemoryWin32Bit = 512,

    [NativeName("VMA_ALLOCATOR_CREATE_KHR_EXTENDED_FLAGS_BIT")]
    KhrExtendedFlagsBit = 1024,

    [NativeName("VMA_ALLOCATOR_CREATE_FLAG_BITS_MAX_ENUM")]
    FlagBitsMaxEnum = 2147483647,
}
