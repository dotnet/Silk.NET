// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPFastMathModeMask_")]
[Flags]
public enum FPFastMathModeMask : uint
{
    [NativeName("SpvFPFastMathModeMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvFPFastMathModeNotNaNMask")]
    NotNaNMask = 0x1,

    [NativeName("SpvFPFastMathModeNotInfMask")]
    NotInfMask = 0x2,

    [NativeName("SpvFPFastMathModeNSZMask")]
    NszMask = 0x4,

    [NativeName("SpvFPFastMathModeAllowRecipMask")]
    AllowRecipMask = 0x8,

    [NativeName("SpvFPFastMathModeFastMask")]
    FastMask = 0x10,

    [NativeName("SpvFPFastMathModeAllowContractMask")]
    AllowContractMask = 0x10000,

    [NativeName("SpvFPFastMathModeAllowContractFastINTELMask")]
    AllowContractFastIntelMask = 0x10000,

    [NativeName("SpvFPFastMathModeAllowReassocMask")]
    AllowReassocMask = 0x20000,

    [NativeName("SpvFPFastMathModeAllowReassocINTELMask")]
    AllowReassocIntelMask = 0x20000,

    [NativeName("SpvFPFastMathModeAllowTransformMask")]
    AllowTransformMask = 0x40000,
}
