// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetPhysicalDeviceMemoryProperties")]
public readonly unsafe struct VulkanFunctionsVkGetPhysicalDeviceMemoryProperties : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        VkPhysicalDeviceTHandle,
        VkPhysicalDeviceMemoryPropertiesHandle,
        void> Handle =>
        ref *(delegate* unmanaged<
            VkPhysicalDeviceTHandle,
            VkPhysicalDeviceMemoryPropertiesHandle,
            void>*)Pointer;

    public VulkanFunctionsVkGetPhysicalDeviceMemoryProperties(
        delegate* unmanaged<
            VkPhysicalDeviceTHandle,
            VkPhysicalDeviceMemoryPropertiesHandle,
            void> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkGetPhysicalDeviceMemoryProperties(
        VulkanFunctionsVkGetPhysicalDeviceMemoryPropertiesDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkGetPhysicalDeviceMemoryProperties(
        delegate* unmanaged<
            VkPhysicalDeviceTHandle,
            VkPhysicalDeviceMemoryPropertiesHandle,
            void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        VkPhysicalDeviceTHandle,
        VkPhysicalDeviceMemoryPropertiesHandle,
        void>(VulkanFunctionsVkGetPhysicalDeviceMemoryProperties pfn) =>
        (delegate* unmanaged<VkPhysicalDeviceTHandle, VkPhysicalDeviceMemoryPropertiesHandle, void>)
            pfn.Pointer;
}
