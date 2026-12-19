// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.OpenXR;

[NativeName("PFN_xrEglGetProcAddressMNDX")]
[SupportedApiProfile("openxr")]
public readonly unsafe struct EglGetProcAddressMNDX : IDisposable
{
    [SupportedApiProfile("openxr")]
    private readonly void* Pointer;

    [UnscopedRef]
    [SupportedApiProfile("openxr")]
    public ref delegate* unmanaged<sbyte*, EglGetProcAddressMNDXP1> Handle =>
        ref *(delegate* unmanaged<sbyte*, EglGetProcAddressMNDXP1>*)Pointer;

    [SupportedApiProfile("openxr")]
    public EglGetProcAddressMNDX(delegate* unmanaged<sbyte*, EglGetProcAddressMNDXP1> ptr) =>
        Pointer = ptr;

    [SupportedApiProfile("openxr")]
    public EglGetProcAddressMNDX(EglGetProcAddressMNDXDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    [SupportedApiProfile("openxr")]
    public void Dispose() => SilkMarshal.Free(Pointer);

    [SupportedApiProfile("openxr")]
    public static implicit operator EglGetProcAddressMNDX(
        delegate* unmanaged<sbyte*, EglGetProcAddressMNDXP1> pfn
    ) => new(pfn);

    [SupportedApiProfile("openxr")]
    public static implicit operator delegate* unmanaged<sbyte*, EglGetProcAddressMNDXP1>(
        EglGetProcAddressMNDX pfn
    ) => (delegate* unmanaged<sbyte*, EglGetProcAddressMNDXP1>)pfn.Pointer;
}
