// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkAllocateMemory")]
public unsafe delegate Silk.NET.Vulkan.Result VulkanFunctionsVkAllocateMemoryDelegate(
    Silk.NET.Vulkan.DeviceHandle arg0,
    Silk.NET.Vulkan.MemoryAllocateInfo* arg1,
    Silk.NET.Vulkan.AllocationCallbacks* arg2,
    Silk.NET.Vulkan.DeviceMemoryHandle* arg3
);
