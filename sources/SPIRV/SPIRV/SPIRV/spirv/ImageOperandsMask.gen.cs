// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvImageOperandsMask_")]
[Flags]
public enum ImageOperandsMask
{
    [NativeName("SpvImageOperandsMaskNone")]
    None = 0x0,

    [NativeName("SpvImageOperandsBiasMask")]
    Bias = 0x1,

    [NativeName("SpvImageOperandsLodMask")]
    Lod = 0x2,

    [NativeName("SpvImageOperandsGradMask")]
    Grad = 0x4,

    [NativeName("SpvImageOperandsConstOffsetMask")]
    ConstOffset = 0x8,

    [NativeName("SpvImageOperandsOffsetMask")]
    Offset = 0x10,

    [NativeName("SpvImageOperandsConstOffsetsMask")]
    ConstOffsets = 0x20,

    [NativeName("SpvImageOperandsSampleMask")]
    Sample = 0x40,

    [NativeName("SpvImageOperandsMinLodMask")]
    MinLod = 0x80,

    [NativeName("SpvImageOperandsMakeTexelAvailableMask")]
    MakeTexelAvailable = 0x100,

    [NativeName("SpvImageOperandsMakeTexelAvailableKHRMask")]
    MakeTexelAvailableKHR = 0x100,

    [NativeName("SpvImageOperandsMakeTexelVisibleMask")]
    MakeTexelVisible = 0x200,

    [NativeName("SpvImageOperandsMakeTexelVisibleKHRMask")]
    MakeTexelVisibleKHR = 0x200,

    [NativeName("SpvImageOperandsNonPrivateTexelMask")]
    NonPrivateTexel = 0x400,

    [NativeName("SpvImageOperandsNonPrivateTexelKHRMask")]
    NonPrivateTexelKHR = 0x400,

    [NativeName("SpvImageOperandsVolatileTexelMask")]
    VolatileTexel = 0x800,

    [NativeName("SpvImageOperandsVolatileTexelKHRMask")]
    VolatileTexelKHR = 0x800,

    [NativeName("SpvImageOperandsSignExtendMask")]
    SignExtend = 0x1000,

    [NativeName("SpvImageOperandsZeroExtendMask")]
    ZeroExtend = 0x2000,

    [NativeName("SpvImageOperandsNontemporalMask")]
    Nontemporal = 0x4000,

    [NativeName("SpvImageOperandsOffsetsMask")]
    Offsets = 0x10000,
}
