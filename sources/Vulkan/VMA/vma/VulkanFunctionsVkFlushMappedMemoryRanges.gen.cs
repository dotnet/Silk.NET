// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkFlushMappedMemoryRanges")]
public readonly unsafe struct VulkanFunctionsVkFlushMappedMemoryRanges : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<VkDeviceTHandle, uint, VkMappedMemoryRange*, VkResult> Handle =>
        ref *(delegate* unmanaged<VkDeviceTHandle, uint, VkMappedMemoryRange*, VkResult>*)Pointer;

    public VulkanFunctionsVkFlushMappedMemoryRanges(
        delegate* unmanaged<VkDeviceTHandle, uint, VkMappedMemoryRange*, VkResult> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkFlushMappedMemoryRanges(
        VulkanFunctionsVkFlushMappedMemoryRangesDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkFlushMappedMemoryRanges(
        delegate* unmanaged<VkDeviceTHandle, uint, VkMappedMemoryRange*, VkResult> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        VkDeviceTHandle,
        uint,
        VkMappedMemoryRange*,
        VkResult>(VulkanFunctionsVkFlushMappedMemoryRanges pfn) =>
        (delegate* unmanaged<VkDeviceTHandle, uint, VkMappedMemoryRange*, VkResult>)pfn.Pointer;
}
