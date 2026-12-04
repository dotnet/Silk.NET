// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvImageOperandsMask_")]
public enum VImageOperandsMask : uint
{
    [NativeName("SpvImageOperandsMaskNone")]
    MaskNone = 0,

    [NativeName("SpvImageOperandsBiasMask")]
    BiasMask = 1,

    [NativeName("SpvImageOperandsLodMask")]
    LodMask = 2,

    [NativeName("SpvImageOperandsGradMask")]
    GradMask = 4,

    [NativeName("SpvImageOperandsConstOffsetMask")]
    ConstOffsetMask = 8,

    [NativeName("SpvImageOperandsOffsetMask")]
    OffsetMask = 16,

    [NativeName("SpvImageOperandsConstOffsetsMask")]
    ConstOffsetsMask = 32,

    [NativeName("SpvImageOperandsSampleMask")]
    SampleMask = 64,

    [NativeName("SpvImageOperandsMinLodMask")]
    MinLodMask = 128,

    [NativeName("SpvImageOperandsMakeTexelAvailableMask")]
    MakeTexelAvailableMask = 256,

    [NativeName("SpvImageOperandsMakeTexelAvailableKHRMask")]
    MakeTexelAvailableKhrMask = 256,

    [NativeName("SpvImageOperandsMakeTexelVisibleMask")]
    MakeTexelVisibleMask = 512,

    [NativeName("SpvImageOperandsMakeTexelVisibleKHRMask")]
    MakeTexelVisibleKhrMask = 512,

    [NativeName("SpvImageOperandsNonPrivateTexelMask")]
    NonPrivateTexelMask = 1024,

    [NativeName("SpvImageOperandsNonPrivateTexelKHRMask")]
    NonPrivateTexelKhrMask = 1024,

    [NativeName("SpvImageOperandsVolatileTexelMask")]
    VolatileTexelMask = 2048,

    [NativeName("SpvImageOperandsVolatileTexelKHRMask")]
    VolatileTexelKhrMask = 2048,

    [NativeName("SpvImageOperandsSignExtendMask")]
    SignExtendMask = 4096,

    [NativeName("SpvImageOperandsZeroExtendMask")]
    ZeroExtendMask = 8192,

    [NativeName("SpvImageOperandsNontemporalMask")]
    NontemporalMask = 16384,

    [NativeName("SpvImageOperandsOffsetsMask")]
    OffsetsMask = 65536,
}
