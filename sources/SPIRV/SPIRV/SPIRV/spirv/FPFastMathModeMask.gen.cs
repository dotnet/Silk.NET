// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPFastMathModeMask_")]
[Flags]
public enum FPFastMathModeMask
{
    [NativeName("SpvFPFastMathModeMaskNone")]
    None = 0x0,

    [NativeName("SpvFPFastMathModeNotNaNMask")]
    NotNaN = 0x1,

    [NativeName("SpvFPFastMathModeNotInfMask")]
    NotInf = 0x2,

    [NativeName("SpvFPFastMathModeNSZMask")]
    Nsz = 0x4,

    [NativeName("SpvFPFastMathModeAllowRecipMask")]
    AllowRecip = 0x8,

    [NativeName("SpvFPFastMathModeFastMask")]
    Fast = 0x10,

    [NativeName("SpvFPFastMathModeAllowContractMask")]
    AllowContract = 0x10000,

    [NativeName("SpvFPFastMathModeAllowContractFastINTELMask")]
    AllowContractFastINTEL = 0x10000,

    [NativeName("SpvFPFastMathModeAllowReassocMask")]
    AllowReassoc = 0x20000,

    [NativeName("SpvFPFastMathModeAllowReassocINTELMask")]
    AllowReassocINTEL = 0x20000,

    [NativeName("SpvFPFastMathModeAllowTransformMask")]
    AllowTransform = 0x40000,
}
