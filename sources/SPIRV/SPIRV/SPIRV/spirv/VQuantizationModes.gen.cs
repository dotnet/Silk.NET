// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvQuantizationModes_")]
public enum VQuantizationModes : uint
{
    [NativeName("SpvQuantizationModesTRN")]
    Trn = 0,

    [NativeName("SpvQuantizationModesTRN_ZERO")]
    TrnZero = 1,

    [NativeName("SpvQuantizationModesRND")]
    Rnd = 2,

    [NativeName("SpvQuantizationModesRND_ZERO")]
    RndZero = 3,

    [NativeName("SpvQuantizationModesRND_INF")]
    RndInf = 4,

    [NativeName("SpvQuantizationModesRND_MIN_INF")]
    RndMinInf = 5,

    [NativeName("SpvQuantizationModesRND_CONV")]
    RndConv = 6,

    [NativeName("SpvQuantizationModesRND_CONV_ODD")]
    RndConvOdd = 7,

    [NativeName("SpvQuantizationModesMax")]
    Max = 2147483647,
}
