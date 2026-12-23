// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkCmdCopyBuffer")]
public unsafe delegate void VulkanFunctionsVkCmdCopyBufferDelegate(
    VkCommandBuffer_T* arg0,
    VkBufferTHandle arg1,
    VkBufferTHandle arg2,
    uint arg3,
    VkBufferCopy* arg4
);
