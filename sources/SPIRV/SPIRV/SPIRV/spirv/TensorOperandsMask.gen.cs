// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvTensorOperandsMask_")]
[Flags]
public enum TensorOperandsMask
{
    [NativeName("SpvTensorOperandsMaskNone")]
    None = 0x0,

    [NativeName("SpvTensorOperandsNontemporalARMMask")]
    NontemporalARM = 0x1,

    [NativeName("SpvTensorOperandsOutOfBoundsValueARMMask")]
    OutOfBoundsValueARM = 0x2,

    [NativeName("SpvTensorOperandsMakeElementAvailableARMMask")]
    MakeElementAvailableARM = 0x4,

    [NativeName("SpvTensorOperandsMakeElementVisibleARMMask")]
    MakeElementVisibleARM = 0x8,

    [NativeName("SpvTensorOperandsNonPrivateElementARMMask")]
    NonPrivateElementARM = 0x10,
}
