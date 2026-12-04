// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_parsed_header_fn_t")]
public readonly unsafe struct ParsedHeaderFnT : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<
        void*,
        EndiannessT,
        uint,
        uint,
        uint,
        uint,
        uint,
        ResultT> Handle =>
        ref *(delegate* unmanaged<
            void*,
            EndiannessT,
            uint,
            uint,
            uint,
            uint,
            uint,
            ResultT>*)Pointer;

    public ParsedHeaderFnT(
        delegate* unmanaged<void*, EndiannessT, uint, uint, uint, uint, uint, ResultT> ptr
    ) => Pointer = ptr;

    public ParsedHeaderFnT(ParsedHeaderFnTDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator ParsedHeaderFnT(
        delegate* unmanaged<void*, EndiannessT, uint, uint, uint, uint, uint, ResultT> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        void*,
        EndiannessT,
        uint,
        uint,
        uint,
        uint,
        uint,
        ResultT>(ParsedHeaderFnT pfn) =>
        (delegate* unmanaged<void*, EndiannessT, uint, uint, uint, uint, uint, ResultT>)pfn.Pointer;
}
