// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvTensorClampMode_")]
public enum VTensorClampMode : uint
{
    [NativeName("SpvTensorClampModeUndefined")]
    Undefined = 0,

    [NativeName("SpvTensorClampModeConstant")]
    Constant = 1,

    [NativeName("SpvTensorClampModeClampToEdge")]
    ClampToEdge = 2,

    [NativeName("SpvTensorClampModeRepeat")]
    Repeat = 3,

    [NativeName("SpvTensorClampModeRepeatMirrored")]
    RepeatMirrored = 4,

    [NativeName("SpvTensorClampModeMax")]
    Max = 2147483647,
}
