// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectTypeFlagBits")]
public enum ReflectTypeFlagBits : uint
{
    [NativeName("SPV_REFLECT_TYPE_FLAG_UNDEFINED")]
    Undefined = 0,

    [NativeName("SPV_REFLECT_TYPE_FLAG_VOID")]
    Void = 1,

    [NativeName("SPV_REFLECT_TYPE_FLAG_BOOL")]
    Bool = 2,

    [NativeName("SPV_REFLECT_TYPE_FLAG_INT")]
    Int = 4,

    [NativeName("SPV_REFLECT_TYPE_FLAG_FLOAT")]
    Float = 8,

    [NativeName("SPV_REFLECT_TYPE_FLAG_VECTOR")]
    Vector = 256,

    [NativeName("SPV_REFLECT_TYPE_FLAG_MATRIX")]
    Matrix = 512,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_IMAGE")]
    ExternalImage = 65536,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_SAMPLER")]
    ExternalSampler = 131072,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_SAMPLED_IMAGE")]
    ExternalSampledImage = 262144,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_BLOCK")]
    ExternalBlock = 524288,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_ACCELERATION_STRUCTURE")]
    ExternalAccelerationStructure = 1048576,

    [NativeName("SPV_REFLECT_TYPE_FLAG_EXTERNAL_MASK")]
    ExternalMask = 16711680,

    [NativeName("SPV_REFLECT_TYPE_FLAG_STRUCT")]
    Struct = 268435456,

    [NativeName("SPV_REFLECT_TYPE_FLAG_ARRAY")]
    Array = 536870912,

    [NativeName("SPV_REFLECT_TYPE_FLAG_REF")]
    Ref = 1073741824,
}
