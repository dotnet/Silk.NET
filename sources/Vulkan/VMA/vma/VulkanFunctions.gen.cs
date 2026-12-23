// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions")]
public unsafe partial struct VulkanFunctions
{
    [NativeName("vkGetInstanceProcAddr")]
    public VulkanFunctionsVkGetInstanceProcAddr VkGetInstanceProcAddr;

    [NativeName("vkGetDeviceProcAddr")]
    public VulkanFunctionsVkGetDeviceProcAddr VkGetDeviceProcAddr;

    [NativeName("vkGetPhysicalDeviceProperties")]
    public VulkanFunctionsVkGetPhysicalDeviceProperties VkGetPhysicalDeviceProperties;

    [NativeName("vkGetPhysicalDeviceMemoryProperties")]
    public VulkanFunctionsVkGetPhysicalDeviceMemoryProperties VkGetPhysicalDeviceMemoryProperties;

    [NativeName("vkAllocateMemory")]
    public VulkanFunctionsVkAllocateMemory VkAllocateMemory;

    [NativeName("vkFreeMemory")]
    public VulkanFunctionsVkFreeMemory VkFreeMemory;

    [NativeName("vkMapMemory")]
    public VulkanFunctionsVkMapMemory VkMapMemory;

    [NativeName("vkUnmapMemory")]
    public VulkanFunctionsVkUnmapMemory VkUnmapMemory;

    [NativeName("vkFlushMappedMemoryRanges")]
    public VulkanFunctionsVkFlushMappedMemoryRanges VkFlushMappedMemoryRanges;

    [NativeName("vkInvalidateMappedMemoryRanges")]
    public VulkanFunctionsVkInvalidateMappedMemoryRanges VkInvalidateMappedMemoryRanges;

    [NativeName("vkBindBufferMemory")]
    public VulkanFunctionsVkBindBufferMemory VkBindBufferMemory;

    [NativeName("vkBindImageMemory")]
    public VulkanFunctionsVkBindImageMemory VkBindImageMemory;

    [NativeName("vkGetBufferMemoryRequirements")]
    public VulkanFunctionsVkGetBufferMemoryRequirements VkGetBufferMemoryRequirements;

    [NativeName("vkGetImageMemoryRequirements")]
    public VulkanFunctionsVkGetImageMemoryRequirements VkGetImageMemoryRequirements;

    [NativeName("vkCreateBuffer")]
    public VulkanFunctionsVkCreateBuffer VkCreateBuffer;

    [NativeName("vkDestroyBuffer")]
    public VulkanFunctionsVkDestroyBuffer VkDestroyBuffer;

    [NativeName("vkCreateImage")]
    public VulkanFunctionsVkCreateImage VkCreateImage;

    [NativeName("vkDestroyImage")]
    public VulkanFunctionsVkDestroyImage VkDestroyImage;

    [NativeName("vkCmdCopyBuffer")]
    public VulkanFunctionsVkCmdCopyBuffer VkCmdCopyBuffer;

    [NativeName("vkGetBufferMemoryRequirements2KHR")]
    public VulkanFunctionsVkGetBufferMemoryRequirements2KHR VkGetBufferMemoryRequirements2KHR;

    [NativeName("vkGetImageMemoryRequirements2KHR")]
    public VulkanFunctionsVkGetImageMemoryRequirements2KHR VkGetImageMemoryRequirements2KHR;

    [NativeName("vkBindBufferMemory2KHR")]
    public VulkanFunctionsVkBindBufferMemory2KHR VkBindBufferMemory2KHR;

    [NativeName("vkBindImageMemory2KHR")]
    public VulkanFunctionsVkBindImageMemory2KHR VkBindImageMemory2KHR;

    [NativeName("vkGetPhysicalDeviceMemoryProperties2KHR")]
    public VulkanFunctionsVkGetPhysicalDeviceMemoryProperties2KHR VkGetPhysicalDeviceMemoryProperties2KHR;

    [NativeName("vkGetDeviceBufferMemoryRequirements")]
    public VulkanFunctionsVkGetDeviceBufferMemoryRequirements VkGetDeviceBufferMemoryRequirements;

    [NativeName("vkGetDeviceImageMemoryRequirements")]
    public VulkanFunctionsVkGetDeviceImageMemoryRequirements VkGetDeviceImageMemoryRequirements;

    [NativeName("vkGetMemoryWin32HandleKHR")]
    public void* VkGetMemoryWin32HandleKHR;

    [NativeName("vkGetPhysicalDeviceProperties2KHR")]
    public VulkanFunctionsVkGetPhysicalDeviceProperties2KHR VkGetPhysicalDeviceProperties2KHR;
}
