// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvImageOperandsShift_")]
public enum ImageOperandsShift
{
    [NativeName("SpvImageOperandsBiasShift")]
    Bias = 0,

    [NativeName("SpvImageOperandsLodShift")]
    Lod = 1,

    [NativeName("SpvImageOperandsGradShift")]
    Grad = 2,

    [NativeName("SpvImageOperandsConstOffsetShift")]
    ConstOffset = 3,

    [NativeName("SpvImageOperandsOffsetShift")]
    Offset = 4,

    [NativeName("SpvImageOperandsConstOffsetsShift")]
    ConstOffsets = 5,

    [NativeName("SpvImageOperandsSampleShift")]
    Sample = 6,

    [NativeName("SpvImageOperandsMinLodShift")]
    MinLod = 7,

    [NativeName("SpvImageOperandsMakeTexelAvailableShift")]
    MakeTexelAvailable = 8,

    [NativeName("SpvImageOperandsMakeTexelAvailableKHRShift")]
    MakeTexelAvailableKHR = 8,

    [NativeName("SpvImageOperandsMakeTexelVisibleShift")]
    MakeTexelVisible = 9,

    [NativeName("SpvImageOperandsMakeTexelVisibleKHRShift")]
    MakeTexelVisibleKHR = 9,

    [NativeName("SpvImageOperandsNonPrivateTexelShift")]
    NonPrivateTexel = 10,

    [NativeName("SpvImageOperandsNonPrivateTexelKHRShift")]
    NonPrivateTexelKHR = 10,

    [NativeName("SpvImageOperandsVolatileTexelShift")]
    VolatileTexel = 11,

    [NativeName("SpvImageOperandsVolatileTexelKHRShift")]
    VolatileTexelKHR = 11,

    [NativeName("SpvImageOperandsSignExtendShift")]
    SignExtend = 12,

    [NativeName("SpvImageOperandsZeroExtendShift")]
    ZeroExtend = 13,

    [NativeName("SpvImageOperandsNontemporalShift")]
    Nontemporal = 14,

    [NativeName("SpvImageOperandsOffsetsShift")]
    Offsets = 16,
}
