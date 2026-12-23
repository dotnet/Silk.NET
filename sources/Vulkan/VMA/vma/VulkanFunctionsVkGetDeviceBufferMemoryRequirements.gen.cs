// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkGetDeviceBufferMemoryRequirements")]
public readonly unsafe struct VulkanFunctionsVkGetDeviceBufferMemoryRequirements : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        Silk.NET.Vulkan.DeviceHandle,
        Silk.NET.Vulkan.DeviceBufferMemoryRequirements*,
        Silk.NET.Vulkan.MemoryRequirements2*,
        void> Handle =>
        ref *(delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.DeviceBufferMemoryRequirements*,
            Silk.NET.Vulkan.MemoryRequirements2*,
            void>*)Pointer;

    public VulkanFunctionsVkGetDeviceBufferMemoryRequirements(
        delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.DeviceBufferMemoryRequirements*,
            Silk.NET.Vulkan.MemoryRequirements2*,
            void> ptr
    ) => Pointer = ptr;

    public VulkanFunctionsVkGetDeviceBufferMemoryRequirements(
        VulkanFunctionsVkGetDeviceBufferMemoryRequirementsDelegate proc
    ) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator VulkanFunctionsVkGetDeviceBufferMemoryRequirements(
        delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.DeviceBufferMemoryRequirements*,
            Silk.NET.Vulkan.MemoryRequirements2*,
            void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        Silk.NET.Vulkan.DeviceHandle,
        Silk.NET.Vulkan.DeviceBufferMemoryRequirements*,
        Silk.NET.Vulkan.MemoryRequirements2*,
        void>(VulkanFunctionsVkGetDeviceBufferMemoryRequirements pfn) =>
        (delegate* unmanaged<
            Silk.NET.Vulkan.DeviceHandle,
            Silk.NET.Vulkan.DeviceBufferMemoryRequirements*,
            Silk.NET.Vulkan.MemoryRequirements2*,
            void>)
            pfn.Pointer;
}
