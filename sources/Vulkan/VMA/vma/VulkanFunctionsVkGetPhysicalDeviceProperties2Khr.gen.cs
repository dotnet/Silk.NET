// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetPhysicalDeviceProperties2KHR")]
public readonly unsafe struct VulkanFunctionsVkGetPhysicalDeviceProperties2Khr : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        Silk.NET.Vulkan.PhysicalDeviceHandle,
        Silk.NET.Vulkan.PhysicalDeviceProperties2*,
        void> Handle =>
        ref *(delegate* unmanaged<
            Silk.NET.Vulkan.PhysicalDeviceHandle,
            Silk.NET.Vulkan.PhysicalDeviceProperties2*,
            void>*)Pointer;

    public VulkanFunctionsVkGetPhysicalDeviceProperties2Khr(
        delegate* unmanaged<
            Silk.NET.Vulkan.PhysicalDeviceHandle,
            Silk.NET.Vulkan.PhysicalDeviceProperties2*,
            void> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkGetPhysicalDeviceProperties2Khr(
        VulkanFunctionsVkGetPhysicalDeviceProperties2KhrDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkGetPhysicalDeviceProperties2Khr(
        delegate* unmanaged<
            Silk.NET.Vulkan.PhysicalDeviceHandle,
            Silk.NET.Vulkan.PhysicalDeviceProperties2*,
            void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        Silk.NET.Vulkan.PhysicalDeviceHandle,
        Silk.NET.Vulkan.PhysicalDeviceProperties2*,
        void>(VulkanFunctionsVkGetPhysicalDeviceProperties2Khr pfn) =>
        (delegate* unmanaged<
            Silk.NET.Vulkan.PhysicalDeviceHandle,
            Silk.NET.Vulkan.PhysicalDeviceProperties2*,
            void>)
            pfn.Pointer;
}
