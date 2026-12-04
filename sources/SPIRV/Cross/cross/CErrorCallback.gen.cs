// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_error_callback")]
public readonly unsafe struct CErrorCallback : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<void*, sbyte*, void> Handle =>
        ref *(delegate* unmanaged<void*, sbyte*, void>*)Pointer;

    public CErrorCallback(delegate* unmanaged<void*, sbyte*, void> ptr) => Pointer = ptr;

    public CErrorCallback(CErrorCallbackDelegate proc) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator CErrorCallback(delegate* unmanaged<void*, sbyte*, void> pfn) =>
        new(pfn);

    public static implicit operator delegate* unmanaged<void*, sbyte*, void>(CErrorCallback pfn) =>
        (delegate* unmanaged<void*, sbyte*, void>)pfn.Pointer;
}
