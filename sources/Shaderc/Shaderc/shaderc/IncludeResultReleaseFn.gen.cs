// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_include_result_release_fn")]
public readonly unsafe struct IncludeResultReleaseFn : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<void*, IncludeResult*, void> Handle =>
        ref *(delegate* unmanaged<void*, IncludeResult*, void>*)Pointer;

    public IncludeResultReleaseFn(delegate* unmanaged<void*, IncludeResult*, void> ptr) =>
        Pointer = ptr;

    public IncludeResultReleaseFn(IncludeResultReleaseFnDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator IncludeResultReleaseFn(
        delegate* unmanaged<void*, IncludeResult*, void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<void*, IncludeResult*, void>(
        IncludeResultReleaseFn pfn
    ) => (delegate* unmanaged<void*, IncludeResult*, void>)pfn.Pointer;
}
