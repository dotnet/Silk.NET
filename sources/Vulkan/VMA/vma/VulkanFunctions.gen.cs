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
    public VulkanFunctionsGetInstanceProcAddr VkGetInstanceProcAddr;

    [NativeName("vkGetDeviceProcAddr")]
    public VulkanFunctionsGetDeviceProcAddr VkGetDeviceProcAddr;

    [NativeName("vkGetPhysicalDeviceProperties")]
    public VulkanFunctionsGetPhysicalDeviceProperties VkGetPhysicalDeviceProperties;

    [NativeName("vkGetPhysicalDeviceMemoryProperties")]
    public VulkanFunctionsGetPhysicalDeviceMemoryProperties VkGetPhysicalDeviceMemoryProperties;

    [NativeName("vkAllocateMemory")]
    public VulkanFunctionsAllocateMemory VkAllocateMemory;

    [NativeName("vkFreeMemory")]
    public VulkanFunctionsFreeMemory VkFreeMemory;

    [NativeName("vkMapMemory")]
    public VulkanFunctionsMapMemory VkMapMemory;

    [NativeName("vkUnmapMemory")]
    public VulkanFunctionsUnmapMemory VkUnmapMemory;

    [NativeName("vkFlushMappedMemoryRanges")]
    public VulkanFunctionsFlushMappedMemoryRanges VkFlushMappedMemoryRanges;

    [NativeName("vkInvalidateMappedMemoryRanges")]
    public VulkanFunctionsInvalidateMappedMemoryRanges VkInvalidateMappedMemoryRanges;

    [NativeName("vkBindBufferMemory")]
    public VulkanFunctionsBindBufferMemory VkBindBufferMemory;

    [NativeName("vkBindImageMemory")]
    public VulkanFunctionsBindImageMemory VkBindImageMemory;

    [NativeName("vkGetBufferMemoryRequirements")]
    public VulkanFunctionsGetBufferMemoryRequirements VkGetBufferMemoryRequirements;

    [NativeName("vkGetImageMemoryRequirements")]
    public VulkanFunctionsGetImageMemoryRequirements VkGetImageMemoryRequirements;

    [NativeName("vkCreateBuffer")]
    public VulkanFunctionsCreateBuffer VkCreateBuffer;

    [NativeName("vkDestroyBuffer")]
    public VulkanFunctionsDestroyBuffer VkDestroyBuffer;

    [NativeName("vkCreateImage")]
    public VulkanFunctionsCreateImage VkCreateImage;

    [NativeName("vkDestroyImage")]
    public VulkanFunctionsDestroyImage VkDestroyImage;

    [NativeName("vkCmdCopyBuffer")]
    public VulkanFunctionsCmdCopyBuffer VkCmdCopyBuffer;

    [NativeName("vkGetBufferMemoryRequirements2KHR")]
    public VulkanFunctionsGetBufferMemoryRequirements2KHR VkGetBufferMemoryRequirements2KHR;

    [NativeName("vkGetImageMemoryRequirements2KHR")]
    public VulkanFunctionsGetImageMemoryRequirements2KHR VkGetImageMemoryRequirements2KHR;

    [NativeName("vkBindBufferMemory2KHR")]
    public VulkanFunctionsBindBufferMemory2KHR VkBindBufferMemory2KHR;

    [NativeName("vkBindImageMemory2KHR")]
    public VulkanFunctionsBindImageMemory2KHR VkBindImageMemory2KHR;

    [NativeName("vkGetPhysicalDeviceMemoryProperties2KHR")]
    public VulkanFunctionsGetPhysicalDeviceMemoryProperties2KHR VkGetPhysicalDeviceMemoryProperties2KHR;

    [NativeName("vkGetDeviceBufferMemoryRequirements")]
    public VulkanFunctionsGetDeviceBufferMemoryRequirements VkGetDeviceBufferMemoryRequirements;

    [NativeName("vkGetDeviceImageMemoryRequirements")]
    public VulkanFunctionsGetDeviceImageMemoryRequirements VkGetDeviceImageMemoryRequirements;

    [NativeName("vkGetMemoryWin32HandleKHR")]
    public void* VkGetMemoryWin32HandleKHR;

    [NativeName("vkGetPhysicalDeviceProperties2KHR")]
    public VulkanFunctionsGetPhysicalDeviceProperties2KHR VkGetPhysicalDeviceProperties2KHR;
}
