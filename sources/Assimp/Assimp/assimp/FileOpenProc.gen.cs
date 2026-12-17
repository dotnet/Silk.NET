// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiFileOpenProc")]
public readonly unsafe struct FileOpenProc : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<FileIO*, sbyte*, sbyte*, File*> Handle =>
        ref *(delegate* unmanaged<FileIO*, sbyte*, sbyte*, File*>*)Pointer;

    public FileOpenProc(delegate* unmanaged<FileIO*, sbyte*, sbyte*, File*> ptr) => Pointer = ptr;

    public FileOpenProc(FileOpenProcDelegate proc) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator FileOpenProc(
        delegate* unmanaged<FileIO*, sbyte*, sbyte*, File*> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<FileIO*, sbyte*, sbyte*, File*>(
        FileOpenProc pfn
    ) => (delegate* unmanaged<FileIO*, sbyte*, sbyte*, File*>)pfn.Pointer;
}
