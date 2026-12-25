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
    public AllocatorCreateFlags Flags;

    [NativeName("physicalDevice")]
    public Silk.NET.Vulkan.PhysicalDeviceHandle PhysicalDevice;

    [NativeName("device")]
    public Silk.NET.Vulkan.DeviceHandle Device;

    [NativeName("preferredLargeHeapBlockSize")]
    public ulong PreferredLargeHeapBlockSize;

    [NativeName("pAllocationCallbacks")]
    public Silk.NET.Vulkan.AllocationCallbacks* PAllocationCallbacks;

    [NativeName("pDeviceMemoryCallbacks")]
    public DeviceMemoryCallbacks* PDeviceMemoryCallbacks;

    [NativeName("pHeapSizeLimit")]
    public ulong* PHeapSizeLimit;

    [NativeName("pVulkanFunctions")]
    public VulkanFunctions* PVulkanFunctions;

    [NativeName("instance")]
    public Silk.NET.Vulkan.InstanceHandle Instance;

    [NativeName("vulkanApiVersion")]
    public uint VulkanApiVersion;

    [NativeName("pTypeExternalMemoryHandleTypes")]
    public Silk.NET.Vulkan.ExternalMemoryHandleTypeFlags* PTypeExternalMemoryHandleTypes;
}
