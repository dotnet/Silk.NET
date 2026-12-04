// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvCooperativeVectorMatrixLayout_")]
public enum VCooperativeVectorMatrixLayout : uint
{
    [NativeName("SpvCooperativeVectorMatrixLayoutRowMajorNV")]
    RowMajorNV = 0,

    [NativeName("SpvCooperativeVectorMatrixLayoutColumnMajorNV")]
    ColumnMajorNV = 1,

    [NativeName("SpvCooperativeVectorMatrixLayoutInferencingOptimalNV")]
    InferencingOptimalNV = 2,

    [NativeName("SpvCooperativeVectorMatrixLayoutTrainingOptimalNV")]
    TrainingOptimalNV = 3,

    [NativeName("SpvCooperativeVectorMatrixLayoutMax")]
    Max = 2147483647,
}
