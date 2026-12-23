// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaAllocatorCreateInfo")]
public unsafe partial struct AllocatorCreateInfo
{
    [NativeName("flags")]
    public uint Flags;

    [NativeName("physicalDevice")]
    public VkPhysicalDeviceTHandle PhysicalDevice;

    [NativeName("device")]
    public VkDeviceTHandle Device;

    [NativeName("preferredLargeHeapBlockSize")]
    public ulong PreferredLargeHeapBlockSize;

    [NativeName("pAllocationCallbacks")]
    public VkAllocationCallbacksHandle PAllocationCallbacks;

    [NativeName("pDeviceMemoryCallbacks")]
    public DeviceMemoryCallbacks* PDeviceMemoryCallbacks;

    [NativeName("pHeapSizeLimit")]
    public ulong* PHeapSizeLimit;

    [NativeName("pVulkanFunctions")]
    public VulkanFunctions* PVulkanFunctions;

    [NativeName("instance")]
    public VkInstanceTHandle Instance;

    [NativeName("vulkanApiVersion")]
    public uint VulkanApiVersion;

    [NativeName("pTypeExternalMemoryHandleTypes")]
    public uint* PTypeExternalMemoryHandleTypes;
}
