// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaMemoryUsage")]
public enum MemoryUsage : uint
{
    [NativeName("VMA_MEMORY_USAGE_UNKNOWN")]
    Unknown = 0,

    [NativeName("VMA_MEMORY_USAGE_GPU_ONLY")]
    GpuOnly = 1,

    [NativeName("VMA_MEMORY_USAGE_CPU_ONLY")]
    CpuOnly = 2,

    [NativeName("VMA_MEMORY_USAGE_CPU_TO_GPU")]
    CpuToGpu = 3,

    [NativeName("VMA_MEMORY_USAGE_GPU_TO_CPU")]
    GpuToCpu = 4,

    [NativeName("VMA_MEMORY_USAGE_CPU_COPY")]
    CpuCopy = 5,

    [NativeName("VMA_MEMORY_USAGE_GPU_LAZILY_ALLOCATED")]
    GpuLazilyAllocated = 6,

    [NativeName("VMA_MEMORY_USAGE_AUTO")]
    Auto = 7,

    [NativeName("VMA_MEMORY_USAGE_AUTO_PREFER_DEVICE")]
    AutoPreferDevice = 8,

    [NativeName("VMA_MEMORY_USAGE_AUTO_PREFER_HOST")]
    AutoPreferHost = 9,

    [NativeName("VMA_MEMORY_USAGE_MAX_ENUM")]
    MaxEnum = 2147483647,
}
