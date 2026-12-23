// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkMapMemory")]
public readonly unsafe struct VulkanFunctionsVkMapMemory : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        VkDeviceTHandle,
        VkDeviceMemoryTHandle,
        ulong,
        ulong,
        uint,
        void**,
        VkResult> Handle =>
        ref *(delegate* unmanaged<
            VkDeviceTHandle,
            VkDeviceMemoryTHandle,
            ulong,
            ulong,
            uint,
            void**,
            VkResult>*)Pointer;

    public VulkanFunctionsVkMapMemory(
        delegate* unmanaged<
            VkDeviceTHandle,
            VkDeviceMemoryTHandle,
            ulong,
            ulong,
            uint,
            void**,
            VkResult> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkMapMemory(VulkanFunctionsVkMapMemoryDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkMapMemory(
        delegate* unmanaged<
            VkDeviceTHandle,
            VkDeviceMemoryTHandle,
            ulong,
            ulong,
            uint,
            void**,
            VkResult> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        VkDeviceTHandle,
        VkDeviceMemoryTHandle,
        ulong,
        ulong,
        uint,
        void**,
        VkResult>(VulkanFunctionsVkMapMemory pfn) =>
        (delegate* unmanaged<
            VkDeviceTHandle,
            VkDeviceMemoryTHandle,
            ulong,
            ulong,
            uint,
            void**,
            VkResult>)
            pfn.Pointer;
}
