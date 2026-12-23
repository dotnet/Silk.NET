// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaDeviceMemoryCallbacks_pfnAllocate")]
public readonly unsafe struct DeviceMemoryCallbacksPfnAllocate : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        AllocatorTHandle,
        uint,
        Silk.NET.Vulkan.DeviceMemoryHandle,
        ulong,
        void*,
        void> Handle =>
        ref *(delegate* unmanaged<
            AllocatorTHandle,
            uint,
            Silk.NET.Vulkan.DeviceMemoryHandle,
            ulong,
            void*,
            void>*)Pointer;

    public DeviceMemoryCallbacksPfnAllocate(
        delegate* unmanaged<
            AllocatorTHandle,
            uint,
            Silk.NET.Vulkan.DeviceMemoryHandle,
            ulong,
            void*,
            void> ptr
    ) => Pointer = ptr;

    public DeviceMemoryCallbacksPfnAllocate(DeviceMemoryCallbacksPfnAllocateDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator DeviceMemoryCallbacksPfnAllocate(
        delegate* unmanaged<
            AllocatorTHandle,
            uint,
            Silk.NET.Vulkan.DeviceMemoryHandle,
            ulong,
            void*,
            void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        AllocatorTHandle,
        uint,
        Silk.NET.Vulkan.DeviceMemoryHandle,
        ulong,
        void*,
        void>(DeviceMemoryCallbacksPfnAllocate pfn) =>
        (delegate* unmanaged<
            AllocatorTHandle,
            uint,
            Silk.NET.Vulkan.DeviceMemoryHandle,
            ulong,
            void*,
            void>)
            pfn.Pointer;
}
