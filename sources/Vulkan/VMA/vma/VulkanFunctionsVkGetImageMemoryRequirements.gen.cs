// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetImageMemoryRequirements")]
public readonly unsafe struct VulkanFunctionsVkGetImageMemoryRequirements : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        VkDeviceTHandle,
        VkImageTHandle,
        VkMemoryRequirementsHandle,
        void> Handle =>
        ref *(delegate* unmanaged<
            VkDeviceTHandle,
            VkImageTHandle,
            VkMemoryRequirementsHandle,
            void>*)Pointer;

    public VulkanFunctionsVkGetImageMemoryRequirements(
        delegate* unmanaged<VkDeviceTHandle, VkImageTHandle, VkMemoryRequirementsHandle, void> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkGetImageMemoryRequirements(
        VulkanFunctionsVkGetImageMemoryRequirementsDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkGetImageMemoryRequirements(
        delegate* unmanaged<VkDeviceTHandle, VkImageTHandle, VkMemoryRequirementsHandle, void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        VkDeviceTHandle,
        VkImageTHandle,
        VkMemoryRequirementsHandle,
        void>(VulkanFunctionsVkGetImageMemoryRequirements pfn) =>
        (delegate* unmanaged<VkDeviceTHandle, VkImageTHandle, VkMemoryRequirementsHandle, void>)
            pfn.Pointer;
}
