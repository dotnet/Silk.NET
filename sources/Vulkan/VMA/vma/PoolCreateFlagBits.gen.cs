// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaPoolCreateFlagBits")]
public enum PoolCreateFlagBits : uint
{
    [NativeName("VMA_POOL_CREATE_IGNORE_BUFFER_IMAGE_GRANULARITY_BIT")]
    IgnoreBufferImageGranularityBit = 2,

    [NativeName("VMA_POOL_CREATE_LINEAR_ALGORITHM_BIT")]
    LinearAlgorithmBit = 4,

    [NativeName("VMA_POOL_CREATE_ALGORITHM_MASK")]
    AlgorithmMask = LinearAlgorithmBit,

    [NativeName("VMA_POOL_CREATE_FLAG_BITS_MAX_ENUM")]
    FlagBitsMaxEnum = 2147483647,
}
