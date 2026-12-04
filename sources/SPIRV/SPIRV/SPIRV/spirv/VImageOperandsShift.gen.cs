// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvImageOperandsShift_")]
public enum VImageOperandsShift : uint
{
    [NativeName("SpvImageOperandsBiasShift")]
    BiasShift = 0,

    [NativeName("SpvImageOperandsLodShift")]
    LodShift = 1,

    [NativeName("SpvImageOperandsGradShift")]
    GradShift = 2,

    [NativeName("SpvImageOperandsConstOffsetShift")]
    ConstOffsetShift = 3,

    [NativeName("SpvImageOperandsOffsetShift")]
    OffsetShift = 4,

    [NativeName("SpvImageOperandsConstOffsetsShift")]
    ConstOffsetsShift = 5,

    [NativeName("SpvImageOperandsSampleShift")]
    SampleShift = 6,

    [NativeName("SpvImageOperandsMinLodShift")]
    MinLodShift = 7,

    [NativeName("SpvImageOperandsMakeTexelAvailableShift")]
    MakeTexelAvailableShift = 8,

    [NativeName("SpvImageOperandsMakeTexelAvailableKHRShift")]
    MakeTexelAvailableKhrShift = 8,

    [NativeName("SpvImageOperandsMakeTexelVisibleShift")]
    MakeTexelVisibleShift = 9,

    [NativeName("SpvImageOperandsMakeTexelVisibleKHRShift")]
    MakeTexelVisibleKhrShift = 9,

    [NativeName("SpvImageOperandsNonPrivateTexelShift")]
    NonPrivateTexelShift = 10,

    [NativeName("SpvImageOperandsNonPrivateTexelKHRShift")]
    NonPrivateTexelKhrShift = 10,

    [NativeName("SpvImageOperandsVolatileTexelShift")]
    VolatileTexelShift = 11,

    [NativeName("SpvImageOperandsVolatileTexelKHRShift")]
    VolatileTexelKhrShift = 11,

    [NativeName("SpvImageOperandsSignExtendShift")]
    SignExtendShift = 12,

    [NativeName("SpvImageOperandsZeroExtendShift")]
    ZeroExtendShift = 13,

    [NativeName("SpvImageOperandsNontemporalShift")]
    NontemporalShift = 14,

    [NativeName("SpvImageOperandsOffsetsShift")]
    OffsetsShift = 16,

    [NativeName("SpvImageOperandsMax")]
    Max = 2147483647,
}
