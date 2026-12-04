// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectDecorationFlagBits")]
[Flags]
public enum DecorationFlagBits : uint
{
    [NativeName("SPV_REFLECT_DECORATION_NONE")]
    None = 0x0,

    [NativeName("SPV_REFLECT_DECORATION_BLOCK")]
    Block = 0x1,

    [NativeName("SPV_REFLECT_DECORATION_BUFFER_BLOCK")]
    BufferBlock = 0x2,

    [NativeName("SPV_REFLECT_DECORATION_ROW_MAJOR")]
    RowMajor = 0x4,

    [NativeName("SPV_REFLECT_DECORATION_COLUMN_MAJOR")]
    ColumnMajor = 0x8,

    [NativeName("SPV_REFLECT_DECORATION_BUILT_IN")]
    BuiltIn = 0x10,

    [NativeName("SPV_REFLECT_DECORATION_NOPERSPECTIVE")]
    Noperspective = 0x20,

    [NativeName("SPV_REFLECT_DECORATION_FLAT")]
    Flat = 0x40,

    [NativeName("SPV_REFLECT_DECORATION_NON_WRITABLE")]
    NonWritable = 0x80,

    [NativeName("SPV_REFLECT_DECORATION_RELAXED_PRECISION")]
    RelaxedPrecision = 0x100,

    [NativeName("SPV_REFLECT_DECORATION_NON_READABLE")]
    NonReadable = 0x200,

    [NativeName("SPV_REFLECT_DECORATION_PATCH")]
    Patch = 0x400,

    [NativeName("SPV_REFLECT_DECORATION_PER_VERTEX")]
    PerVertex = 0x800,

    [NativeName("SPV_REFLECT_DECORATION_PER_TASK")]
    PerTask = 0x1000,

    [NativeName("SPV_REFLECT_DECORATION_WEIGHT_TEXTURE")]
    WeightTexture = 0x2000,

    [NativeName("SPV_REFLECT_DECORATION_BLOCK_MATCH_TEXTURE")]
    BlockMatchTexture = 0x4000,
}
