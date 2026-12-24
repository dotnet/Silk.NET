// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_include_resolve_fn")]
public readonly unsafe struct IncludeResolveFn : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<void*, sbyte*, int, sbyte*, nuint, IncludeResult*> Handle =>
        ref *(delegate* unmanaged<void*, sbyte*, int, sbyte*, nuint, IncludeResult*>*)Pointer;

    public IncludeResolveFn(
        delegate* unmanaged<void*, sbyte*, int, sbyte*, nuint, IncludeResult*> ptr
    ) => Pointer = ptr;

    public IncludeResolveFn(IncludeResolveFnDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator IncludeResolveFn(
        delegate* unmanaged<void*, sbyte*, int, sbyte*, nuint, IncludeResult*> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        void*,
        sbyte*,
        int,
        sbyte*,
        nuint,
        IncludeResult*>(IncludeResolveFn pfn) =>
        (delegate* unmanaged<void*, sbyte*, int, sbyte*, nuint, IncludeResult*>)pfn.Pointer;
}
