// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkCmdCopyBuffer")]
public readonly unsafe struct VulkanFunctionsVkCmdCopyBuffer : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        Silk.NET.Vulkan.CommandBufferHandle,
        Silk.NET.Vulkan.BufferHandle,
        Silk.NET.Vulkan.BufferHandle,
        uint,
        Silk.NET.Vulkan.BufferCopy*,
        void> Handle =>
        ref *(delegate* unmanaged<
            Silk.NET.Vulkan.CommandBufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            uint,
            Silk.NET.Vulkan.BufferCopy*,
            void>*)Pointer;

    public VulkanFunctionsVkCmdCopyBuffer(
        delegate* unmanaged<
            Silk.NET.Vulkan.CommandBufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            uint,
            Silk.NET.Vulkan.BufferCopy*,
            void> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkCmdCopyBuffer(VulkanFunctionsVkCmdCopyBufferDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkCmdCopyBuffer(
        delegate* unmanaged<
            Silk.NET.Vulkan.CommandBufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            uint,
            Silk.NET.Vulkan.BufferCopy*,
            void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        Silk.NET.Vulkan.CommandBufferHandle,
        Silk.NET.Vulkan.BufferHandle,
        Silk.NET.Vulkan.BufferHandle,
        uint,
        Silk.NET.Vulkan.BufferCopy*,
        void>(VulkanFunctionsVkCmdCopyBuffer pfn) =>
        (delegate* unmanaged<
            Silk.NET.Vulkan.CommandBufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            uint,
            Silk.NET.Vulkan.BufferCopy*,
            void>)
            pfn.Pointer;
}
