// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkCmdCopyBuffer")]
public readonly unsafe struct VulkanFunctionsCmdCopyBuffer : IDisposable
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

    public VulkanFunctionsCmdCopyBuffer(
        delegate* unmanaged<
            Silk.NET.Vulkan.CommandBufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            uint,
            Silk.NET.Vulkan.BufferCopy*,
            void> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsCmdCopyBuffer(VulkanFunctionsCmdCopyBufferDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsCmdCopyBuffer(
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
        void>(VulkanFunctionsCmdCopyBuffer pfn) =>
        (delegate* unmanaged<
            Silk.NET.Vulkan.CommandBufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            Silk.NET.Vulkan.BufferHandle,
            uint,
            Silk.NET.Vulkan.BufferCopy*,
            void>)
            pfn.Pointer;
}
