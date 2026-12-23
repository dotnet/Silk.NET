// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetInstanceProcAddr")]
public readonly unsafe struct VulkanFunctionsVkGetInstanceProcAddr : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        Silk.NET.Vulkan.InstanceHandle,
        sbyte*,
        VulkanFunctionsVkGetInstanceProcAddrP2> Handle =>
        ref *(delegate* unmanaged<
            Silk.NET.Vulkan.InstanceHandle,
            sbyte*,
            VulkanFunctionsVkGetInstanceProcAddrP2>*)Pointer;

    public VulkanFunctionsVkGetInstanceProcAddr(
        delegate* unmanaged<
            Silk.NET.Vulkan.InstanceHandle,
            sbyte*,
            VulkanFunctionsVkGetInstanceProcAddrP2> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkGetInstanceProcAddr(
        VulkanFunctionsVkGetInstanceProcAddrDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkGetInstanceProcAddr(
        delegate* unmanaged<
            Silk.NET.Vulkan.InstanceHandle,
            sbyte*,
            VulkanFunctionsVkGetInstanceProcAddrP2> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        Silk.NET.Vulkan.InstanceHandle,
        sbyte*,
        VulkanFunctionsVkGetInstanceProcAddrP2>(VulkanFunctionsVkGetInstanceProcAddr pfn) =>
        (delegate* unmanaged<
            Silk.NET.Vulkan.InstanceHandle,
            sbyte*,
            VulkanFunctionsVkGetInstanceProcAddrP2>)
            pfn.Pointer;
}
