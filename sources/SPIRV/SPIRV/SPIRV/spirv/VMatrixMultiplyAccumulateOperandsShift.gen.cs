// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMatrixMultiplyAccumulateOperandsShift_")]
public enum VMatrixMultiplyAccumulateOperandsShift : uint
{
    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixASignedComponentsINTELShift")]
    MatrixASignedComponentsIntelShift = 0,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBSignedComponentsINTELShift")]
    MatrixBSignedComponentsIntelShift = 1,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixCBFloat16INTELShift")]
    MatrixCBFloat16IntelShift = 2,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixResultBFloat16INTELShift")]
    MatrixResultBFloat16IntelShift = 3,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt8INTELShift")]
    MatrixAPackedInt8IntelShift = 4,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt8INTELShift")]
    MatrixBPackedInt8IntelShift = 5,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt4INTELShift")]
    MatrixAPackedInt4IntelShift = 6,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt4INTELShift")]
    MatrixBPackedInt4IntelShift = 7,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixATF32INTELShift")]
    MatrixAtf32IntelShift = 8,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBTF32INTELShift")]
    MatrixBtf32IntelShift = 9,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedFloat16INTELShift")]
    MatrixAPackedFloat16IntelShift = 10,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedFloat16INTELShift")]
    MatrixBPackedFloat16IntelShift = 11,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedBFloat16INTELShift")]
    MatrixAPackedBFloat16IntelShift = 12,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedBFloat16INTELShift")]
    MatrixBPackedBFloat16IntelShift = 13,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMax")]
    Max = 2147483647,
}
