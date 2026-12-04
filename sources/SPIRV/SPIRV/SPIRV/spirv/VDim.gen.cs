// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvDim_")]
public enum VDim : uint
{
    [NativeName("SpvDim1D")]
    Dim1D = 0,

    [NativeName("SpvDim2D")]
    Dim2D = 1,

    [NativeName("SpvDim3D")]
    Dim3D = 2,

    [NativeName("SpvDimCube")]
    DimCube = 3,

    [NativeName("SpvDimRect")]
    DimRect = 4,

    [NativeName("SpvDimBuffer")]
    DimBuffer = 5,

    [NativeName("SpvDimSubpassData")]
    DimSubpassData = 6,

    [NativeName("SpvDimTileImageDataEXT")]
    DimTileImageDataExt = 4173,

    [NativeName("SpvDimMax")]
    DimMax = 2147483647,
}
