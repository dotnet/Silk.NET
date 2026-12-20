// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMatrixMultiplyAccumulateOperandsMask_")]
[Flags]
public enum MatrixMultiplyAccumulateOperandsMask
{
    [NativeName("SpvMatrixMultiplyAccumulateOperandsMaskNone")]
    None = 0x0,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixASignedComponentsINTELMask")]
    MatrixASignedComponentsINTEL = 0x1,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBSignedComponentsINTELMask")]
    MatrixBSignedComponentsINTEL = 0x2,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixCBFloat16INTELMask")]
    MatrixCBFloat16INTEL = 0x4,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixResultBFloat16INTELMask")]
    MatrixResultBFloat16INTEL = 0x8,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt8INTELMask")]
    MatrixAPackedInt8INTEL = 0x10,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt8INTELMask")]
    MatrixBPackedInt8INTEL = 0x20,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt4INTELMask")]
    MatrixAPackedInt4INTEL = 0x40,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt4INTELMask")]
    MatrixBPackedInt4INTEL = 0x80,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixATF32INTELMask")]
    MatrixAtf32INTEL = 0x100,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBTF32INTELMask")]
    MatrixBtf32INTEL = 0x200,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedFloat16INTELMask")]
    MatrixAPackedFloat16INTEL = 0x400,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedFloat16INTELMask")]
    MatrixBPackedFloat16INTEL = 0x800,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedBFloat16INTELMask")]
    MatrixAPackedBFloat16INTEL = 0x1000,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedBFloat16INTELMask")]
    MatrixBPackedBFloat16INTEL = 0x2000,
}
