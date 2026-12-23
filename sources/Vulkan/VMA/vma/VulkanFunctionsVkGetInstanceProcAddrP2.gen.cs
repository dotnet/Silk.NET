// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetInstanceProcAddr_p2")]
public readonly unsafe struct VulkanFunctionsVkGetInstanceProcAddrP2 : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<void> Handle => ref *(delegate* unmanaged<void>*)Pointer;

    public VulkanFunctionsVkGetInstanceProcAddrP2(delegate* unmanaged<void> ptr) => Pointer = ptr;

    public VulkanFunctionsVkGetInstanceProcAddrP2(
        VulkanFunctionsVkGetInstanceProcAddrP2Delegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkGetInstanceProcAddrP2(
        delegate* unmanaged<void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<void>(
        VulkanFunctionsVkGetInstanceProcAddrP2 pfn
    ) => (delegate* unmanaged<void>)pfn.Pointer;
}
