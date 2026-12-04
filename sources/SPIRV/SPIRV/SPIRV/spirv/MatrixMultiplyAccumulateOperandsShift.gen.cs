// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMatrixMultiplyAccumulateOperandsShift_")]
public enum MatrixMultiplyAccumulateOperandsShift : uint
{
    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixASignedComponentsINTELShift")]
    ASignedComponentsIntelShift = 0,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBSignedComponentsINTELShift")]
    BSignedComponentsIntelShift = 1,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixCBFloat16INTELShift")]
    CBFloat16IntelShift = 2,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixResultBFloat16INTELShift")]
    ResultBFloat16IntelShift = 3,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt8INTELShift")]
    APackedInt8IntelShift = 4,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt8INTELShift")]
    BPackedInt8IntelShift = 5,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt4INTELShift")]
    APackedInt4IntelShift = 6,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt4INTELShift")]
    BPackedInt4IntelShift = 7,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixATF32INTELShift")]
    Atf32IntelShift = 8,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBTF32INTELShift")]
    Btf32IntelShift = 9,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedFloat16INTELShift")]
    APackedFloat16IntelShift = 10,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedFloat16INTELShift")]
    BPackedFloat16IntelShift = 11,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedBFloat16INTELShift")]
    APackedBFloat16IntelShift = 12,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedBFloat16INTELShift")]
    BPackedBFloat16IntelShift = 13,
}
