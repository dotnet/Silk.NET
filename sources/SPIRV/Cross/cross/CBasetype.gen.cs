// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_basetype")]
public enum CBasetype : uint
{
    [NativeName("SPVC_BASETYPE_UNKNOWN")]
    Unknown = 0,

    [NativeName("SPVC_BASETYPE_VOID")]
    Void = 1,

    [NativeName("SPVC_BASETYPE_BOOLEAN")]
    Boolean = 2,

    [NativeName("SPVC_BASETYPE_INT8")]
    Int8 = 3,

    [NativeName("SPVC_BASETYPE_UINT8")]
    Uint8 = 4,

    [NativeName("SPVC_BASETYPE_INT16")]
    Int16 = 5,

    [NativeName("SPVC_BASETYPE_UINT16")]
    Uint16 = 6,

    [NativeName("SPVC_BASETYPE_INT32")]
    Int32 = 7,

    [NativeName("SPVC_BASETYPE_UINT32")]
    Uint32 = 8,

    [NativeName("SPVC_BASETYPE_INT64")]
    Int64 = 9,

    [NativeName("SPVC_BASETYPE_UINT64")]
    Uint64 = 10,

    [NativeName("SPVC_BASETYPE_ATOMIC_COUNTER")]
    AtomicCounter = 11,

    [NativeName("SPVC_BASETYPE_FP16")]
    Fp16 = 12,

    [NativeName("SPVC_BASETYPE_FP32")]
    Fp32 = 13,

    [NativeName("SPVC_BASETYPE_FP64")]
    Fp64 = 14,

    [NativeName("SPVC_BASETYPE_STRUCT")]
    Struct = 15,

    [NativeName("SPVC_BASETYPE_IMAGE")]
    Image = 16,

    [NativeName("SPVC_BASETYPE_SAMPLED_IMAGE")]
    SampledImage = 17,

    [NativeName("SPVC_BASETYPE_SAMPLER")]
    Sampler = 18,

    [NativeName("SPVC_BASETYPE_ACCELERATION_STRUCTURE")]
    AccelerationStructure = 19,

    [NativeName("SPVC_BASETYPE_INT_MAX")]
    IntMax = 2147483647,
}
