// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMatrixMultiplyAccumulateOperandsMask_")]
public enum VMatrixMultiplyAccumulateOperandsMask : uint
{
    [NativeName("SpvMatrixMultiplyAccumulateOperandsMaskNone")]
    MaskNone = 0,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixASignedComponentsINTELMask")]
    MatrixASignedComponentsIntelMask = 1,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBSignedComponentsINTELMask")]
    MatrixBSignedComponentsIntelMask = 2,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixCBFloat16INTELMask")]
    MatrixCBFloat16IntelMask = 4,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixResultBFloat16INTELMask")]
    MatrixResultBFloat16IntelMask = 8,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt8INTELMask")]
    MatrixAPackedInt8IntelMask = 16,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt8INTELMask")]
    MatrixBPackedInt8IntelMask = 32,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedInt4INTELMask")]
    MatrixAPackedInt4IntelMask = 64,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedInt4INTELMask")]
    MatrixBPackedInt4IntelMask = 128,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixATF32INTELMask")]
    MatrixAtf32IntelMask = 256,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBTF32INTELMask")]
    MatrixBtf32IntelMask = 512,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedFloat16INTELMask")]
    MatrixAPackedFloat16IntelMask = 1024,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedFloat16INTELMask")]
    MatrixBPackedFloat16IntelMask = 2048,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixAPackedBFloat16INTELMask")]
    MatrixAPackedBFloat16IntelMask = 4096,

    [NativeName("SpvMatrixMultiplyAccumulateOperandsMatrixBPackedBFloat16INTELMask")]
    MatrixBPackedBFloat16IntelMask = 8192,
}
