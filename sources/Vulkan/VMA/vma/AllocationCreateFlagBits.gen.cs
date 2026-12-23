// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaAllocationCreateFlagBits")]
public enum AllocationCreateFlagBits : uint
{
    [NativeName("VMA_ALLOCATION_CREATE_DEDICATED_MEMORY_BIT")]
    DedicatedMemoryBit = 1,

    [NativeName("VMA_ALLOCATION_CREATE_NEVER_ALLOCATE_BIT")]
    NeverAllocateBit = 2,

    [NativeName("VMA_ALLOCATION_CREATE_MAPPED_BIT")]
    MappedBit = 4,

    [NativeName("VMA_ALLOCATION_CREATE_USER_DATA_COPY_STRING_BIT")]
    UserDataCopyStringBit = 32,

    [NativeName("VMA_ALLOCATION_CREATE_UPPER_ADDRESS_BIT")]
    UpperAddressBit = 64,

    [NativeName("VMA_ALLOCATION_CREATE_DONT_BIND_BIT")]
    DontBindBit = 128,

    [NativeName("VMA_ALLOCATION_CREATE_WITHIN_BUDGET_BIT")]
    WithinBudgetBit = 256,

    [NativeName("VMA_ALLOCATION_CREATE_CAN_ALIAS_BIT")]
    CanAliasBit = 512,

    [NativeName("VMA_ALLOCATION_CREATE_HOST_ACCESS_SEQUENTIAL_WRITE_BIT")]
    HostAccessSequentialWriteBit = 1024,

    [NativeName("VMA_ALLOCATION_CREATE_HOST_ACCESS_RANDOM_BIT")]
    HostAccessRandomBit = 2048,

    [NativeName("VMA_ALLOCATION_CREATE_HOST_ACCESS_ALLOW_TRANSFER_INSTEAD_BIT")]
    HostAccessAllowTransferInsteadBit = 4096,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_MIN_MEMORY_BIT")]
    StrategyMinMemoryBit = 65536,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_BEST_FIT_BIT")]
    StrategyBestFitBit = StrategyMinMemoryBit,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_MIN_TIME_BIT")]
    StrategyMinTimeBit = 131072,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_FIRST_FIT_BIT")]
    StrategyFirstFitBit = StrategyMinTimeBit,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_MIN_OFFSET_BIT")]
    StrategyMinOffsetBit = 262144,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_MASK")]
    StrategyMask = StrategyMinMemoryBit | StrategyMinTimeBit | StrategyMinOffsetBit,

    [NativeName("VMA_ALLOCATION_CREATE_FLAG_BITS_MAX_ENUM")]
    FlagBitsMaxEnum = 2147483647,
}
