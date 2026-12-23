// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaAllocationCreateFlagBits")]
[Flags]
public enum AllocationCreateFlags : uint
{
    None = 0x0,

    [NativeName("VMA_ALLOCATION_CREATE_DEDICATED_MEMORY_BIT")]
    DedicatedMemoryBit = 0x1,

    [NativeName("VMA_ALLOCATION_CREATE_NEVER_ALLOCATE_BIT")]
    NeverAllocateBit = 0x2,

    [NativeName("VMA_ALLOCATION_CREATE_MAPPED_BIT")]
    MappedBit = 0x4,

    [NativeName("VMA_ALLOCATION_CREATE_USER_DATA_COPY_STRING_BIT")]
    UserDataCopyStringBit = 0x20,

    [NativeName("VMA_ALLOCATION_CREATE_UPPER_ADDRESS_BIT")]
    UpperAddressBit = 0x40,

    [NativeName("VMA_ALLOCATION_CREATE_DONT_BIND_BIT")]
    DontBindBit = 0x80,

    [NativeName("VMA_ALLOCATION_CREATE_WITHIN_BUDGET_BIT")]
    WithinBudgetBit = 0x100,

    [NativeName("VMA_ALLOCATION_CREATE_CAN_ALIAS_BIT")]
    CanAliasBit = 0x200,

    [NativeName("VMA_ALLOCATION_CREATE_HOST_ACCESS_SEQUENTIAL_WRITE_BIT")]
    HostAccessSequentialWriteBit = 0x400,

    [NativeName("VMA_ALLOCATION_CREATE_HOST_ACCESS_RANDOM_BIT")]
    HostAccessRandomBit = 0x800,

    [NativeName("VMA_ALLOCATION_CREATE_HOST_ACCESS_ALLOW_TRANSFER_INSTEAD_BIT")]
    HostAccessAllowTransferInsteadBit = 0x1000,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_MIN_MEMORY_BIT")]
    StrategyMinMemoryBit = 0x10000,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_BEST_FIT_BIT")]
    StrategyBestFitBit = StrategyMinMemoryBit,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_MIN_TIME_BIT")]
    StrategyMinTimeBit = 0x20000,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_FIRST_FIT_BIT")]
    StrategyFirstFitBit = StrategyMinTimeBit,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_MIN_OFFSET_BIT")]
    StrategyMinOffsetBit = 0x40000,

    [NativeName("VMA_ALLOCATION_CREATE_STRATEGY_MASK")]
    StrategyMask = StrategyMinMemoryBit | StrategyMinTimeBit | StrategyMinOffsetBit,
}
