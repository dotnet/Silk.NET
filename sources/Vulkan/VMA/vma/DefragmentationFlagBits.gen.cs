// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaDefragmentationFlagBits")]
public enum DefragmentationFlagBits : uint
{
    [NativeName("VMA_DEFRAGMENTATION_FLAG_ALGORITHM_FAST_BIT")]
    AlgorithmFastBit = 1,

    [NativeName("VMA_DEFRAGMENTATION_FLAG_ALGORITHM_BALANCED_BIT")]
    AlgorithmBalancedBit = 2,

    [NativeName("VMA_DEFRAGMENTATION_FLAG_ALGORITHM_FULL_BIT")]
    AlgorithmFullBit = 4,

    [NativeName("VMA_DEFRAGMENTATION_FLAG_ALGORITHM_EXTENSIVE_BIT")]
    AlgorithmExtensiveBit = 8,

    [NativeName("VMA_DEFRAGMENTATION_FLAG_ALGORITHM_MASK")]
    AlgorithmMask =
        AlgorithmFastBit | AlgorithmBalancedBit | AlgorithmFullBit | AlgorithmExtensiveBit,

    [NativeName("VMA_DEFRAGMENTATION_FLAG_BITS_MAX_ENUM")]
    BitsMaxEnum = 2147483647,
}
