// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvSamplerAddressingMode_")]
public enum VSamplerAddressingMode : uint
{
    [NativeName("SpvSamplerAddressingModeNone")]
    None = 0,

    [NativeName("SpvSamplerAddressingModeClampToEdge")]
    ClampToEdge = 1,

    [NativeName("SpvSamplerAddressingModeClamp")]
    Clamp = 2,

    [NativeName("SpvSamplerAddressingModeRepeat")]
    Repeat = 3,

    [NativeName("SpvSamplerAddressingModeRepeatMirrored")]
    RepeatMirrored = 4,

    [NativeName("SpvSamplerAddressingModeMax")]
    Max = 2147483647,
}
