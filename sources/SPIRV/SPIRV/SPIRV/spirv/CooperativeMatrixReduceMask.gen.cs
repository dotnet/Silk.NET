// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvCooperativeMatrixReduceMask_")]
[Flags]
public enum CooperativeMatrixReduceMask : uint
{
    [NativeName("SpvCooperativeMatrixReduceMaskNone")]
    ReduceMaskNone = 0x0,

    [NativeName("SpvCooperativeMatrixReduceRowMask")]
    ReduceRowMask = 0x1,

    [NativeName("SpvCooperativeMatrixReduceColumnMask")]
    ReduceColumnMask = 0x2,

    [NativeName("SpvCooperativeMatrixReduce2x2Mask")]
    Reduce2x2Mask = 0x4,
}
