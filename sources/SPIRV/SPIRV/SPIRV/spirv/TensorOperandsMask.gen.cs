// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvTensorOperandsMask_")]
[Flags]
public enum TensorOperandsMask : uint
{
    [NativeName("SpvTensorOperandsMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvTensorOperandsNontemporalARMMask")]
    NontemporalArmMask = 0x1,

    [NativeName("SpvTensorOperandsOutOfBoundsValueARMMask")]
    OutOfBoundsValueArmMask = 0x2,

    [NativeName("SpvTensorOperandsMakeElementAvailableARMMask")]
    MakeElementAvailableArmMask = 0x4,

    [NativeName("SpvTensorOperandsMakeElementVisibleARMMask")]
    MakeElementVisibleArmMask = 0x8,

    [NativeName("SpvTensorOperandsNonPrivateElementARMMask")]
    NonPrivateElementArmMask = 0x10,
}
