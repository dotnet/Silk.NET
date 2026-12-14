// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMatrixMultiplyAccumulateOperandsShift_")]
public enum MatrixMultiplyAccumulateOperandsShift
{
    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixASignedComponentsINTELShift")]
    ASignedComponentsShiftINTEL = 0,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBSignedComponentsINTELShift")]
    BSignedComponentsShiftINTEL = 1,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixCBFloat16INTELShift")]
    CBFloat16ShiftINTEL = 2,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixResultBFloat16INTELShift")]
    ResultBFloat16ShiftINTEL = 3,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt8INTELShift")]
    APackedInt8ShiftINTEL = 4,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt8INTELShift")]
    BPackedInt8ShiftINTEL = 5,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt4INTELShift")]
    APackedInt4ShiftINTEL = 6,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt4INTELShift")]
    BPackedInt4ShiftINTEL = 7,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixATF32INTELShift")]
    Atf32ShiftINTEL = 8,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBTF32INTELShift")]
    Btf32ShiftINTEL = 9,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedFloat16INTELShift")]
    APackedFloat16ShiftINTEL = 10,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedFloat16INTELShift")]
    BPackedFloat16ShiftINTEL = 11,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedBFloat16INTELShift")]
    APackedBFloat16ShiftINTEL = 12,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedBFloat16INTELShift")]
    BPackedBFloat16ShiftINTEL = 13,
}
