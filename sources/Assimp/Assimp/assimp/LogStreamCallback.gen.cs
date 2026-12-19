// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiLogStreamCallback")]
public readonly unsafe struct LogStreamCallback : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<sbyte*, sbyte*, void> Handle =>
        ref *(delegate* unmanaged<sbyte*, sbyte*, void>*)Pointer;

    public LogStreamCallback(delegate* unmanaged<sbyte*, sbyte*, void> ptr) => Pointer = ptr;

    public LogStreamCallback(LogStreamCallbackDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator LogStreamCallback(
        delegate* unmanaged<sbyte*, sbyte*, void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<sbyte*, sbyte*, void>(
        LogStreamCallback pfn
    ) => (delegate* unmanaged<sbyte*, sbyte*, void>)pfn.Pointer;
}
