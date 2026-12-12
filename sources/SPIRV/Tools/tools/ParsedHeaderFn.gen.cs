// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_parsed_header_fn_t")]
public readonly unsafe struct ParsedHeaderFn : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        void*,
        Endianness,
        uint,
        uint,
        uint,
        uint,
        uint,
        Result> Handle =>
        ref *(delegate* unmanaged<void*, Endianness, uint, uint, uint, uint, uint, Result>*)Pointer;

    public ParsedHeaderFn(
        delegate* unmanaged<void*, Endianness, uint, uint, uint, uint, uint, Result> ptr
    ) => Pointer = ptr;

    public ParsedHeaderFn(ParsedHeaderFnDelegate proc) => Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator ParsedHeaderFn(
        delegate* unmanaged<void*, Endianness, uint, uint, uint, uint, uint, Result> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        void*,
        Endianness,
        uint,
        uint,
        uint,
        uint,
        uint,
        Result>(ParsedHeaderFn pfn) =>
        (delegate* unmanaged<void*, Endianness, uint, uint, uint, uint, uint, Result>)pfn.Pointer;
}
