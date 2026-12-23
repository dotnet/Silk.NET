// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkBindImageMemory")]
public readonly unsafe struct VulkanFunctionsVkBindImageMemory : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        VkDeviceTHandle,
        VkImageTHandle,
        VkDeviceMemoryTHandle,
        ulong,
        VkResult> Handle =>
        ref *(delegate* unmanaged<
            VkDeviceTHandle,
            VkImageTHandle,
            VkDeviceMemoryTHandle,
            ulong,
            VkResult>*)Pointer;

    public VulkanFunctionsVkBindImageMemory(
        delegate* unmanaged<
            VkDeviceTHandle,
            VkImageTHandle,
            VkDeviceMemoryTHandle,
            ulong,
            VkResult> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkBindImageMemory(VulkanFunctionsVkBindImageMemoryDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkBindImageMemory(
        delegate* unmanaged<
            VkDeviceTHandle,
            VkImageTHandle,
            VkDeviceMemoryTHandle,
            ulong,
            VkResult> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        VkDeviceTHandle,
        VkImageTHandle,
        VkDeviceMemoryTHandle,
        ulong,
        VkResult>(VulkanFunctionsVkBindImageMemory pfn) =>
        (delegate* unmanaged<
            VkDeviceTHandle,
            VkImageTHandle,
            VkDeviceMemoryTHandle,
            ulong,
            VkResult>)
            pfn.Pointer;
}
