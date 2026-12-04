// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPFastMathModeShift_")]
public enum VFPFastMathModeShift : uint
{
    [NativeName("SpvFPFastMathModeNotNaNShift")]
    NotNaNShift = 0,

    [NativeName("SpvFPFastMathModeNotInfShift")]
    NotInfShift = 1,

    [NativeName("SpvFPFastMathModeNSZShift")]
    NszShift = 2,

    [NativeName("SpvFPFastMathModeAllowRecipShift")]
    AllowRecipShift = 3,

    [NativeName("SpvFPFastMathModeFastShift")]
    FastShift = 4,

    [NativeName("SpvFPFastMathModeAllowContractShift")]
    AllowContractShift = 16,

    [NativeName("SpvFPFastMathModeAllowContractFastINTELShift")]
    AllowContractFastIntelShift = 16,

    [NativeName("SpvFPFastMathModeAllowReassocShift")]
    AllowReassocShift = 17,

    [NativeName("SpvFPFastMathModeAllowReassocINTELShift")]
    AllowReassocIntelShift = 17,

    [NativeName("SpvFPFastMathModeAllowTransformShift")]
    AllowTransformShift = 18,

    [NativeName("SpvFPFastMathModeMax")]
    Max = 2147483647,
}
