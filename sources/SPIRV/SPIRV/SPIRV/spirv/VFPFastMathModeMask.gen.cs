// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPFastMathModeMask_")]
public enum VFPFastMathModeMask : uint
{
    [NativeName("SpvFPFastMathModeMaskNone")]
    MaskNone = 0,

    [NativeName("SpvFPFastMathModeNotNaNMask")]
    NotNaNMask = 1,

    [NativeName("SpvFPFastMathModeNotInfMask")]
    NotInfMask = 2,

    [NativeName("SpvFPFastMathModeNSZMask")]
    NszMask = 4,

    [NativeName("SpvFPFastMathModeAllowRecipMask")]
    AllowRecipMask = 8,

    [NativeName("SpvFPFastMathModeFastMask")]
    FastMask = 16,

    [NativeName("SpvFPFastMathModeAllowContractMask")]
    AllowContractMask = 65536,

    [NativeName("SpvFPFastMathModeAllowContractFastINTELMask")]
    AllowContractFastIntelMask = 65536,

    [NativeName("SpvFPFastMathModeAllowReassocMask")]
    AllowReassocMask = 131072,

    [NativeName("SpvFPFastMathModeAllowReassocINTELMask")]
    AllowReassocIntelMask = 131072,

    [NativeName("SpvFPFastMathModeAllowTransformMask")]
    AllowTransformMask = 262144,
}
