// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkBindBufferMemory2KHR")]
public readonly unsafe struct VulkanFunctionsVkBindBufferMemory2Khr : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        VkDeviceTHandle,
        uint,
        VkBindBufferMemoryInfo*,
        VkResult> Handle =>
        ref *(delegate* unmanaged<
            VkDeviceTHandle,
            uint,
            VkBindBufferMemoryInfo*,
            VkResult>*)Pointer;

    public VulkanFunctionsVkBindBufferMemory2Khr(
        delegate* unmanaged<VkDeviceTHandle, uint, VkBindBufferMemoryInfo*, VkResult> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkBindBufferMemory2Khr(
        VulkanFunctionsVkBindBufferMemory2KhrDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkBindBufferMemory2Khr(
        delegate* unmanaged<VkDeviceTHandle, uint, VkBindBufferMemoryInfo*, VkResult> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        VkDeviceTHandle,
        uint,
        VkBindBufferMemoryInfo*,
        VkResult>(VulkanFunctionsVkBindBufferMemory2Khr pfn) =>
        (delegate* unmanaged<VkDeviceTHandle, uint, VkBindBufferMemoryInfo*, VkResult>)pfn.Pointer;
}
