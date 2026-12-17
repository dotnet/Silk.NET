// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiFileFlushProc")]
public readonly unsafe struct FileFlushProc : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<File*, void> Handle =>
        ref *(delegate* unmanaged<File*, void>*)Pointer;

    public FileFlushProc(delegate* unmanaged<File*, void> ptr) => Pointer = ptr;

    public FileFlushProc(FileFlushProcDelegate proc) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator FileFlushProc(delegate* unmanaged<File*, void> pfn) => new(pfn);

    public static implicit operator delegate* unmanaged<File*, void>(FileFlushProc pfn) =>
        (delegate* unmanaged<File*, void>)pfn.Pointer;
}
