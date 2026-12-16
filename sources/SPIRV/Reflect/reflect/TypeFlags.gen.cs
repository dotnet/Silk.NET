// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectTypeFlagBits")]
[Flags]
public enum TypeFlags
{
    [NativeName("SPV_REFLECT_TYPE_FLAG_UNDEFINED")]
    Undefined = 0x0,

    [NativeName("SPV_REFLECT_TYPE_FLAG_VOID")]
    Void = 0x1,

    [NativeName("SPV_REFLECT_TYPE_FLAG_BOOL")]
    Bool = 0x2,

    [NativeName("SPV_REFLECT_TYPE_FLAG_INT")]
    Int = 0x4,

    [NativeName("SPV_REFLECT_TYPE_FLAG_FLOAT")]
    Float = 0x8,

    [NativeName("SPV_REFLECT_TYPE_FLAG_VECTOR")]
    Vector = 0x100,

    [NativeName("SPV_REFLECT_TYPE_FLAG_MATRIX")]
    Matrix = 0x200,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_IMAGE")]
    ExternalImage = 0x10000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_SAMPLER")]
    ExternalSampler = 0x20000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_SAMPLED_IMAGE")]
    ExternalSampledImage = 0x40000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_BLOCK")]
    ExternalBlock = 0x80000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_ACCELERATION_STRUCTURE")]
    ExternalAccelerationStructure = 0x100000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_TENSOR_ARM")]
    ExternalTensorARM = 0x200000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_MASK")]
    ExternalMask = 0xFF0000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_STRUCT")]
    Struct = 0x10000000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_ARRAY")]
    Array = 0x20000000,

    [NativeName("SPV_REFLECT_TYPE_FLAG_REF")]
    Ref = 0x40000000,
}
