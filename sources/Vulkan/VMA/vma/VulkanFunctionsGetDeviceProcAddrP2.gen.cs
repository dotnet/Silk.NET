// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetDeviceProcAddr_p2")]
public readonly unsafe struct VulkanFunctionsGetDeviceProcAddrP2 : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<void> Handle => ref *(delegate* unmanaged<void>*)Pointer;

    public VulkanFunctionsGetDeviceProcAddrP2(delegate* unmanaged<void> ptr) => Pointer = ptr;

    public VulkanFunctionsGetDeviceProcAddrP2(VulkanFunctionsGetDeviceProcAddrP2Delegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsGetDeviceProcAddrP2(
        delegate* unmanaged<void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<void>(
        VulkanFunctionsGetDeviceProcAddrP2 pfn
    ) => (delegate* unmanaged<void>)pfn.Pointer;
}
