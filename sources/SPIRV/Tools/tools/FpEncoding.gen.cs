// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_fp_encoding_t")]
public enum FpEncoding
{
    [NativeName("SPV_FP_ENCODING_UNKNOWN")]
    Unknown = 0,

    [NativeName("SPV_FP_ENCODING_IEEE754_BINARY16")]
    Ieee754Binary16 = 1,

    [NativeName("SPV_FP_ENCODING_IEEE754_BINARY32")]
    Ieee754Binary32 = 2,

    [NativeName("SPV_FP_ENCODING_IEEE754_BINARY64")]
    Ieee754Binary64 = 3,

    [NativeName("SPV_FP_ENCODING_BFLOAT16")]
    Bfloat16 = 4,

    [NativeName("SPV_FP_ENCODING_FLOAT8_E4M3")]
    Float8E4M3 = 5,

    [NativeName("SPV_FP_ENCODING_FLOAT8_E5M2")]
    Float8E5M2 = 6,

    [NativeName("SPV_FP_ENCODING_FLOAT6_E2M3")]
    Float6E2M3 = 7,

    [NativeName("SPV_FP_ENCODING_FLOAT6_E3M2")]
    Float6E3M2 = 8,

    [NativeName("SPV_FP_ENCODING_FLOAT4_E2M1")]
    Float4E2M1 = 9,

    [NativeName("SPV_FP_ENCODING_FLOAT8_UNSIGNED_E8M0")]
    Float8UnsignedE8M0 = 10,

    [NativeName("SPV_FP_ENCODING_MXINT8")]
    Mxint8 = 11,
}
