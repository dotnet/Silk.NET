// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvTensorOperandsShift_")]
public enum TensorOperandsShift
{
    [NativeName("SpvTensorOperandsNontemporalARMShift")]
    NontemporalShiftARM = 0,

    [NativeName("SpvTensorOperandsOutOfBoundsValueARMShift")]
    OutOfBoundsValueShiftARM = 1,

    [NativeName("SpvTensorOperandsMakeElementAvailableARMShift")]
    MakeElementAvailableShiftARM = 2,

    [NativeName("SpvTensorOperandsMakeElementVisibleARMShift")]
    MakeElementVisibleShiftARM = 3,

    [NativeName("SpvTensorOperandsNonPrivateElementARMShift")]
    NonPrivateElementShiftARM = 4,
}
