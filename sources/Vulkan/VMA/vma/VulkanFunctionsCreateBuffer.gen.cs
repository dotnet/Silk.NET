// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkCreateBuffer")]
public readonly unsafe struct VulkanFunctionsCreateBuffer : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        Silk.NET.Vulkan.DeviceHandle,
        Silk.NET.Vulkan.BufferCreateInfo*,
        Silk.NET.Vulkan.AllocationCallbacks*,
        Silk.NET.Vulkan.BufferHandle*,
        Silk.NET.Vulkan.Result> Handle =>
        ref *(delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.BufferCreateInfo*,
            Silk.NET.Vulkan.AllocationCallbacks*,
            Silk.NET.Vulkan.BufferHandle*,
            Silk.NET.Vulkan.Result>*)Pointer;

    public VulkanFunctionsCreateBuffer(
        delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.BufferCreateInfo*,
            Silk.NET.Vulkan.AllocationCallbacks*,
            Silk.NET.Vulkan.BufferHandle*,
            Silk.NET.Vulkan.Result> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsCreateBuffer(VulkanFunctionsCreateBufferDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsCreateBuffer(
        delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.BufferCreateInfo*,
            Silk.NET.Vulkan.AllocationCallbacks*,
            Silk.NET.Vulkan.BufferHandle*,
            Silk.NET.Vulkan.Result> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        Silk.NET.Vulkan.DeviceHandle,
        Silk.NET.Vulkan.BufferCreateInfo*,
        Silk.NET.Vulkan.AllocationCallbacks*,
        Silk.NET.Vulkan.BufferHandle*,
        Silk.NET.Vulkan.Result>(VulkanFunctionsCreateBuffer pfn) =>
        (delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.BufferCreateInfo*,
            Silk.NET.Vulkan.AllocationCallbacks*,
            Silk.NET.Vulkan.BufferHandle*,
            Silk.NET.Vulkan.Result>)
            pfn.Pointer;
}
