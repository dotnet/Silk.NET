// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkCreateBuffer")]
public readonly unsafe struct VulkanFunctionsVkCreateBuffer : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        VkDeviceTHandle,
        VkBufferCreateInfoHandle,
        VkAllocationCallbacksHandle,
        VkBufferTHandle*,
        VkResult> Handle =>
        ref *(delegate* unmanaged<
            VkDeviceTHandle,
            VkBufferCreateInfoHandle,
            VkAllocationCallbacksHandle,
            VkBufferTHandle*,
            VkResult>*)Pointer;

    public VulkanFunctionsVkCreateBuffer(
        delegate* unmanaged<
            VkDeviceTHandle,
            VkBufferCreateInfoHandle,
            VkAllocationCallbacksHandle,
            VkBufferTHandle*,
            VkResult> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkCreateBuffer(VulkanFunctionsVkCreateBufferDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkCreateBuffer(
        delegate* unmanaged<
            VkDeviceTHandle,
            VkBufferCreateInfoHandle,
            VkAllocationCallbacksHandle,
            VkBufferTHandle*,
            VkResult> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        VkDeviceTHandle,
        VkBufferCreateInfoHandle,
        VkAllocationCallbacksHandle,
        VkBufferTHandle*,
        VkResult>(VulkanFunctionsVkCreateBuffer pfn) =>
        (delegate* unmanaged<
            VkDeviceTHandle,
            VkBufferCreateInfoHandle,
            VkAllocationCallbacksHandle,
            VkBufferTHandle*,
            VkResult>)
            pfn.Pointer;
}
