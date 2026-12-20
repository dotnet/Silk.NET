// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPFastMathModeShift_")]
[Flags]
public enum FPFastMathModeShift
{
    [NativeName("SpvFPFastMathModeNotNaNShift")]
    NotNaN = 0x0,

    [NativeName("SpvFPFastMathModeNotInfShift")]
    NotInf = 0x1,

    [NativeName("SpvFPFastMathModeNSZShift")]
    Nsz = 0x2,

    [NativeName("SpvFPFastMathModeAllowRecipShift")]
    AllowRecip = 0x3,

    [NativeName("SpvFPFastMathModeFastShift")]
    Fast = 0x4,

    [NativeName("SpvFPFastMathModeAllowContractShift")]
    AllowContract = 0x10,

    [NativeName("SpvFPFastMathModeAllowContractFastINTELShift")]
    AllowContractFastINTEL = 0x10,

    [NativeName("SpvFPFastMathModeAllowReassocShift")]
    AllowReassoc = 0x11,

    [NativeName("SpvFPFastMathModeAllowReassocINTELShift")]
    AllowReassocINTEL = 0x11,

    [NativeName("SpvFPFastMathModeAllowTransformShift")]
    AllowTransform = 0x12,
}
