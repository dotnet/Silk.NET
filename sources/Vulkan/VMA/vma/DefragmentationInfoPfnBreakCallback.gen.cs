// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaDefragmentationInfo_pfnBreakCallback")]
public readonly unsafe struct DefragmentationInfoPfnBreakCallback : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<void*, uint> Handle =>
        ref *(delegate* unmanaged<void*, uint>*)Pointer;

    public DefragmentationInfoPfnBreakCallback(delegate* unmanaged<void*, uint> ptr) =>
        Pointer = ptr;

    public DefragmentationInfoPfnBreakCallback(DefragmentationInfoPfnBreakCallbackDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator DefragmentationInfoPfnBreakCallback(
        delegate* unmanaged<void*, uint> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<void*, uint>(
        DefragmentationInfoPfnBreakCallback pfn
    ) => (delegate* unmanaged<void*, uint>)pfn.Pointer;
}
