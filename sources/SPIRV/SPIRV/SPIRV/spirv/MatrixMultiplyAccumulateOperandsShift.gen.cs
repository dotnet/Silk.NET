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
    ASignedComponentsINTEL = 0,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBSignedComponentsINTELShift")]
    BSignedComponentsINTEL = 1,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixCBFloat16INTELShift")]
    CBFloat16INTEL = 2,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixResultBFloat16INTELShift")]
    ResultBFloat16INTEL = 3,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt8INTELShift")]
    APackedInt8INTEL = 4,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt8INTELShift")]
    BPackedInt8INTEL = 5,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt4INTELShift")]
    APackedInt4INTEL = 6,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt4INTELShift")]
    BPackedInt4INTEL = 7,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixATF32INTELShift")]
    Atf32INTEL = 8,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBTF32INTELShift")]
    Btf32INTEL = 9,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedFloat16INTELShift")]
    APackedFloat16INTEL = 10,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedFloat16INTELShift")]
    BPackedFloat16INTEL = 11,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedBFloat16INTELShift")]
    APackedBFloat16INTEL = 12,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedBFloat16INTELShift")]
    BPackedBFloat16INTEL = 13,
}
