// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectDecorationFlagBits")]
public enum ReflectDecorationFlagBits : uint
{
    [NativeName("SPV_REFLECT_DECORATION_NONE")]
    None = 0,

    [NativeName("SPV_REFLECT_DECORATION_BLOCK")]
    Block = 1,

    [NativeName("SPV_REFLECT_DECORATION_BUFFER_BLOCK")]
    BufferBlock = 2,

    [NativeName("SPV_REFLECT_DECORATION_ROW_MAJOR")]
    RowMajor = 4,

    [NativeName("SPV_REFLECT_DECORATION_COLUMN_MAJOR")]
    ColumnMajor = 8,

    [NativeName("SPV_REFLECT_DECORATION_BUILT_IN")]
    BuiltIn = 16,

    [NativeName("SPV_REFLECT_DECORATION_NOPERSPECTIVE")]
    Noperspective = 32,

    [NativeName("SPV_REFLECT_DECORATION_FLAT")]
    Flat = 64,

    [NativeName("SPV_REFLECT_DECORATION_NON_WRITABLE")]
    NonWritable = 128,

    [NativeName("SPV_REFLECT_DECORATION_RELAXED_PRECISION")]
    RelaxedPrecision = 256,

    [NativeName("SPV_REFLECT_DECORATION_NON_READABLE")]
    NonReadable = 512,

    [NativeName("SPV_REFLECT_DECORATION_PATCH")]
    Patch = 1024,

    [NativeName("SPV_REFLECT_DECORATION_PER_VERTEX")]
    PerVertex = 2048,

    [NativeName("SPV_REFLECT_DECORATION_PER_TASK")]
    PerTask = 4096,

    [NativeName("SPV_REFLECT_DECORATION_WEIGHT_TEXTURE")]
    WeightTexture = 8192,

    [NativeName("SPV_REFLECT_DECORATION_BLOCK_MATCH_TEXTURE")]
    BlockMatchTexture = 16384,
}
