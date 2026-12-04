// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPRoundingMode_")]
public enum VFPRoundingMode : uint
{
    [NativeName("SpvFPRoundingModeRTE")]
    Rte = 0,

    [NativeName("SpvFPRoundingModeRTZ")]
    Rtz = 1,

    [NativeName("SpvFPRoundingModeRTP")]
    Rtp = 2,

    [NativeName("SpvFPRoundingModeRTN")]
    Rtn = 3,

    [NativeName("SpvFPRoundingModeMax")]
    Max = 2147483647,
}
