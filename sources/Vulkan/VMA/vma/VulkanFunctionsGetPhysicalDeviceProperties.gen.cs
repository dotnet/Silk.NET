// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetPhysicalDeviceProperties")]
public readonly unsafe struct VulkanFunctionsGetPhysicalDeviceProperties : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        Silk.NET.Vulkan.PhysicalDeviceHandle,
        Silk.NET.Vulkan.PhysicalDeviceProperties*,
        void> Handle =>
        ref *(delegate* unmanaged<
            Silk.NET.Vulkan.PhysicalDeviceHandle,
            Silk.NET.Vulkan.PhysicalDeviceProperties*,
            void>*)Pointer;

    public VulkanFunctionsGetPhysicalDeviceProperties(
        delegate* unmanaged<
            Silk.NET.Vulkan.PhysicalDeviceHandle,
            Silk.NET.Vulkan.PhysicalDeviceProperties*,
            void> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsGetPhysicalDeviceProperties(
        VulkanFunctionsGetPhysicalDevicePropertiesDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsGetPhysicalDeviceProperties(
        delegate* unmanaged<
            Silk.NET.Vulkan.PhysicalDeviceHandle,
            Silk.NET.Vulkan.PhysicalDeviceProperties*,
            void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        Silk.NET.Vulkan.PhysicalDeviceHandle,
        Silk.NET.Vulkan.PhysicalDeviceProperties*,
        void>(VulkanFunctionsGetPhysicalDeviceProperties pfn) =>
        (delegate* unmanaged<
            Silk.NET.Vulkan.PhysicalDeviceHandle,
            Silk.NET.Vulkan.PhysicalDeviceProperties*,
            void>)
            pfn.Pointer;
}
