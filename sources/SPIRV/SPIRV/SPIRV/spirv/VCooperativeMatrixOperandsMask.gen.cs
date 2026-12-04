// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvCooperativeMatrixOperandsMask_")]
public enum VCooperativeMatrixOperandsMask : uint
{
    [NativeName("SpvCooperativeMatrixOperandsMaskNone")]
    MaskNone = 0,

    [NativeName("SpvCooperativeMatrixOperandsMatrixASignedComponentsKHRMask")]
    MatrixASignedComponentsKhrMask = 1,

    [NativeName("SpvCooperativeMatrixOperandsMatrixBSignedComponentsKHRMask")]
    MatrixBSignedComponentsKhrMask = 2,

    [NativeName("SpvCooperativeMatrixOperandsMatrixCSignedComponentsKHRMask")]
    MatrixCSignedComponentsKhrMask = 4,

    [NativeName("SpvCooperativeMatrixOperandsMatrixResultSignedComponentsKHRMask")]
    MatrixResultSignedComponentsKhrMask = 8,

    [NativeName("SpvCooperativeMatrixOperandsSaturatingAccumulationKHRMask")]
    SaturatingAccumulationKhrMask = 16,
}
