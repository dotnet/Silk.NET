// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvCooperativeMatrixOperandsShift_")]
public enum CooperativeMatrixOperandsShift
{
    [NativeName("SpvCooperativeMatrixOperandsMatrixASignedComponentsKHRShift")]
    MatrixASignedComponentsKHR = 0,

    [NativeName("SpvCooperativeMatrixOperandsMatrixBSignedComponentsKHRShift")]
    MatrixBSignedComponentsKHR = 1,

    [NativeName("SpvCooperativeMatrixOperandsMatrixCSignedComponentsKHRShift")]
    MatrixCSignedComponentsKHR = 2,

    [NativeName("SpvCooperativeMatrixOperandsMatrixResultSignedComponentsKHRShift")]
    MatrixResultSignedComponentsKHR = 3,

    [NativeName("SpvCooperativeMatrixOperandsSaturatingAccumulationKHRShift")]
    SaturatingAccumulationKHR = 4,
}
