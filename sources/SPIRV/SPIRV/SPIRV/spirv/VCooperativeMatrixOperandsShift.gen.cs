// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvCooperativeMatrixOperandsShift_")]
public enum VCooperativeMatrixOperandsShift : uint
{
    [NativeName("SpvCooperativeMatrixOperandsMatrixASignedComponentsKHRShift")]
    MatrixASignedComponentsKhrShift = 0,

    [NativeName("SpvCooperativeMatrixOperandsMatrixBSignedComponentsKHRShift")]
    MatrixBSignedComponentsKhrShift = 1,

    [NativeName("SpvCooperativeMatrixOperandsMatrixCSignedComponentsKHRShift")]
    MatrixCSignedComponentsKhrShift = 2,

    [NativeName("SpvCooperativeMatrixOperandsMatrixResultSignedComponentsKHRShift")]
    MatrixResultSignedComponentsKhrShift = 3,

    [NativeName("SpvCooperativeMatrixOperandsSaturatingAccumulationKHRShift")]
    SaturatingAccumulationKhrShift = 4,

    [NativeName("SpvCooperativeMatrixOperandsMax")]
    Max = 2147483647,
}
