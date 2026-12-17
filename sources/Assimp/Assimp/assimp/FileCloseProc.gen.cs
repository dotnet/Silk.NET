// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiFileCloseProc")]
public readonly unsafe struct FileCloseProc : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<FileIO*, File*, void> Handle =>
        ref *(delegate* unmanaged<FileIO*, File*, void>*)Pointer;

    public FileCloseProc(delegate* unmanaged<FileIO*, File*, void> ptr) => Pointer = ptr;

    public FileCloseProc(FileCloseProcDelegate proc) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator FileCloseProc(delegate* unmanaged<FileIO*, File*, void> pfn) =>
        new(pfn);

    public static implicit operator delegate* unmanaged<FileIO*, File*, void>(FileCloseProc pfn) =>
        (delegate* unmanaged<FileIO*, File*, void>)pfn.Pointer;
}
