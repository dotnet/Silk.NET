// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvImageOperandsMask_")]
[Flags]
public enum ImageOperandsMask : uint
{
    [NativeName("SpvImageOperandsMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvImageOperandsBiasMask")]
    BiasMask = 0x1,

    [NativeName("SpvImageOperandsLodMask")]
    LodMask = 0x2,

    [NativeName("SpvImageOperandsGradMask")]
    GradMask = 0x4,

    [NativeName("SpvImageOperandsConstOffsetMask")]
    ConstOffsetMask = 0x8,

    [NativeName("SpvImageOperandsOffsetMask")]
    OffsetMask = 0x10,

    [NativeName("SpvImageOperandsConstOffsetsMask")]
    ConstOffsetsMask = 0x20,

    [NativeName("SpvImageOperandsSampleMask")]
    SampleMask = 0x40,

    [NativeName("SpvImageOperandsMinLodMask")]
    MinLodMask = 0x80,

    [NativeName("SpvImageOperandsMakeTexelAvailableMask")]
    MakeTexelAvailableMask = 0x100,

    [NativeName("SpvImageOperandsMakeTexelAvailableKHRMask")]
    MakeTexelAvailableKhrMask = 0x100,

    [NativeName("SpvImageOperandsMakeTexelVisibleMask")]
    MakeTexelVisibleMask = 0x200,

    [NativeName("SpvImageOperandsMakeTexelVisibleKHRMask")]
    MakeTexelVisibleKhrMask = 0x200,

    [NativeName("SpvImageOperandsNonPrivateTexelMask")]
    NonPrivateTexelMask = 0x400,

    [NativeName("SpvImageOperandsNonPrivateTexelKHRMask")]
    NonPrivateTexelKhrMask = 0x400,

    [NativeName("SpvImageOperandsVolatileTexelMask")]
    VolatileTexelMask = 0x800,

    [NativeName("SpvImageOperandsVolatileTexelKHRMask")]
    VolatileTexelKhrMask = 0x800,

    [NativeName("SpvImageOperandsSignExtendMask")]
    SignExtendMask = 0x1000,

    [NativeName("SpvImageOperandsZeroExtendMask")]
    ZeroExtendMask = 0x2000,

    [NativeName("SpvImageOperandsNontemporalMask")]
    NontemporalMask = 0x4000,

    [NativeName("SpvImageOperandsOffsetsMask")]
    OffsetsMask = 0x10000,
}
