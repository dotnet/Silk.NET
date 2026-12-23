// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetBufferMemoryRequirements")]
public readonly unsafe struct VulkanFunctionsVkGetBufferMemoryRequirements : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        Silk.NET.Vulkan.DeviceHandle,
        Silk.NET.Vulkan.BufferHandle,
        Silk.NET.Vulkan.MemoryRequirements*,
        void> Handle =>
        ref *(delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.MemoryRequirements*,
            void>*)Pointer;

    public VulkanFunctionsVkGetBufferMemoryRequirements(
        delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.MemoryRequirements*,
            void> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkGetBufferMemoryRequirements(
        VulkanFunctionsVkGetBufferMemoryRequirementsDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkGetBufferMemoryRequirements(
        delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.MemoryRequirements*,
            void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        Silk.NET.Vulkan.DeviceHandle,
        Silk.NET.Vulkan.BufferHandle,
        Silk.NET.Vulkan.MemoryRequirements*,
        void>(VulkanFunctionsVkGetBufferMemoryRequirements pfn) =>
        (delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.MemoryRequirements*,
            void>)
            pfn.Pointer;
}
