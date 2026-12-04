// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiFileSeek")]
public readonly unsafe struct FileSeek : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<File*, nuint, Origin, Return> Handle =>
        ref *(delegate* unmanaged<File*, nuint, Origin, Return>*)Pointer;

    public FileSeek(delegate* unmanaged<File*, nuint, Origin, Return> ptr) => Pointer = ptr;

    public FileSeek(FileSeekDelegate proc) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator FileSeek(
        delegate* unmanaged<File*, nuint, Origin, Return> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<File*, nuint, Origin, Return>(
        FileSeek pfn
    ) => (delegate* unmanaged<File*, nuint, Origin, Return>)pfn.Pointer;
}
