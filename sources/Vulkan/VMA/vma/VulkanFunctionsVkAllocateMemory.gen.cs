// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkAllocateMemory")]
public readonly unsafe struct VulkanFunctionsVkAllocateMemory : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        VkDeviceTHandle,
        VkMemoryAllocateInfo*,
        VkAllocationCallbacksHandle,
        VkDeviceMemoryTHandle*,
        VkResult> Handle =>
        ref *(delegate* unmanaged<
            VkDeviceTHandle,
            VkMemoryAllocateInfo*,
            VkAllocationCallbacksHandle,
            VkDeviceMemoryTHandle*,
            VkResult>*)Pointer;

    public VulkanFunctionsVkAllocateMemory(
        delegate* unmanaged<
            VkDeviceTHandle,
            VkMemoryAllocateInfo*,
            VkAllocationCallbacksHandle,
            VkDeviceMemoryTHandle*,
            VkResult> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkAllocateMemory(VulkanFunctionsVkAllocateMemoryDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkAllocateMemory(
        delegate* unmanaged<
            VkDeviceTHandle,
            VkMemoryAllocateInfo*,
            VkAllocationCallbacksHandle,
            VkDeviceMemoryTHandle*,
            VkResult> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        VkDeviceTHandle,
        VkMemoryAllocateInfo*,
        VkAllocationCallbacksHandle,
        VkDeviceMemoryTHandle*,
        VkResult>(VulkanFunctionsVkAllocateMemory pfn) =>
        (delegate* unmanaged<
            VkDeviceTHandle,
            VkMemoryAllocateInfo*,
            VkAllocationCallbacksHandle,
            VkDeviceMemoryTHandle*,
            VkResult>)
            pfn.Pointer;
}
