// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiFileTellProc")]
public readonly unsafe struct FileTellProc : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<File*, nuint> Handle =>
        ref *(delegate* unmanaged<File*, nuint>*)Pointer;

    public FileTellProc(delegate* unmanaged<File*, nuint> ptr) => Pointer = ptr;

    public FileTellProc(FileTellProcDelegate proc) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator FileTellProc(delegate* unmanaged<File*, nuint> pfn) => new(pfn);

    public static implicit operator delegate* unmanaged<File*, nuint>(FileTellProc pfn) =>
        (delegate* unmanaged<File*, nuint>)pfn.Pointer;
}
