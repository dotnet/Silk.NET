// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVirtualAllocationCreateFlagBits")]
public enum VirtualAllocationCreateFlagBits : uint
{
    [NativeName("VMA_VIRTUAL_ALLOCATION_CREATE_UPPER_ADDRESS_BIT")]
    UpperAddressBit = AllocationCreateFlagBits.UpperAddressBit,

    [NativeName("VMA_VIRTUAL_ALLOCATION_CREATE_STRATEGY_MIN_MEMORY_BIT")]
    StrategyMinMemoryBit = AllocationCreateFlagBits.StrategyMinMemoryBit,

    [NativeName("VMA_VIRTUAL_ALLOCATION_CREATE_STRATEGY_MIN_TIME_BIT")]
    StrategyMinTimeBit = AllocationCreateFlagBits.StrategyMinTimeBit,

    [NativeName("VMA_VIRTUAL_ALLOCATION_CREATE_STRATEGY_MIN_OFFSET_BIT")]
    StrategyMinOffsetBit = AllocationCreateFlagBits.StrategyMinOffsetBit,

    [NativeName("VMA_VIRTUAL_ALLOCATION_CREATE_STRATEGY_MASK")]
    StrategyMask = AllocationCreateFlagBits.StrategyMask,

    [NativeName("VMA_VIRTUAL_ALLOCATION_CREATE_FLAG_BITS_MAX_ENUM")]
    FlagBitsMaxEnum = 2147483647,
}
