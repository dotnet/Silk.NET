// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaDetailedStatistics")]
public partial struct DetailedStatistics
{
    [NativeName("statistics")]
    public Statistics Statistics;

    [NativeName("unusedRangeCount")]
    public uint UnusedRangeCount;

    [NativeName("allocationSizeMin")]
    public ulong AllocationSizeMin;

    [NativeName("allocationSizeMax")]
    public ulong AllocationSizeMax;

    [NativeName("unusedRangeSizeMin")]
    public ulong UnusedRangeSizeMin;

    [NativeName("unusedRangeSizeMax")]
    public ulong UnusedRangeSizeMax;
}
