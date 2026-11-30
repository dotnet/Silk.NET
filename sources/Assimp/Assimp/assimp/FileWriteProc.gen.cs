// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiFileWriteProc")]
public readonly unsafe struct FileWriteProc : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<File*, sbyte*, nuint, nuint, nuint> Handle =>
        ref *(delegate* unmanaged<File*, sbyte*, nuint, nuint, nuint>*)Pointer;

    public FileWriteProc(delegate* unmanaged<File*, sbyte*, nuint, nuint, nuint> ptr) =>
        Pointer = ptr;

    public FileWriteProc(FileWriteProcDelegate proc) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator FileWriteProc(
        delegate* unmanaged<File*, sbyte*, nuint, nuint, nuint> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<File*, sbyte*, nuint, nuint, nuint>(
        FileWriteProc pfn
    ) => (delegate* unmanaged<File*, sbyte*, nuint, nuint, nuint>)pfn.Pointer;
}
