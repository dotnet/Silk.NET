// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFunctionControlShift_")]
public enum VFunctionControlShift : uint
{
    [NativeName("SpvFunctionControlInlineShift")]
    InlineShift = 0,

    [NativeName("SpvFunctionControlDontInlineShift")]
    DontInlineShift = 1,

    [NativeName("SpvFunctionControlPureShift")]
    PureShift = 2,

    [NativeName("SpvFunctionControlConstShift")]
    ConstShift = 3,

    [NativeName("SpvFunctionControlOptNoneEXTShift")]
    OptNoneExtShift = 16,

    [NativeName("SpvFunctionControlOptNoneINTELShift")]
    OptNoneIntelShift = 16,

    [NativeName("SpvFunctionControlMax")]
    Max = 2147483647,
}
