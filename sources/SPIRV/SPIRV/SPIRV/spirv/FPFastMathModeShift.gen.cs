// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPFastMathModeShift_")]
[Flags]
public enum FPFastMathModeShift : uint
{
    [NativeName("SpvFPFastMathModeNotNaNShift")]
    NotNaNShift = 0x0,

    [NativeName("SpvFPFastMathModeNotInfShift")]
    NotInfShift = 0x1,

    [NativeName("SpvFPFastMathModeNSZShift")]
    NszShift = 0x2,

    [NativeName("SpvFPFastMathModeAllowRecipShift")]
    AllowRecipShift = 0x3,

    [NativeName("SpvFPFastMathModeFastShift")]
    FastShift = 0x4,

    [NativeName("SpvFPFastMathModeAllowContractShift")]
    AllowContractShift = 0x10,

    [NativeName("SpvFPFastMathModeAllowContractFastINTELShift")]
    AllowContractFastIntelShift = 0x10,

    [NativeName("SpvFPFastMathModeAllowReassocShift")]
    AllowReassocShift = 0x11,

    [NativeName("SpvFPFastMathModeAllowReassocINTELShift")]
    AllowReassocIntelShift = 0x11,

    [NativeName("SpvFPFastMathModeAllowTransformShift")]
    AllowTransformShift = 0x12,

    [NativeName("SpvFPFastMathModeMax")]
    Max = 0x7FFFFFFF,
}
