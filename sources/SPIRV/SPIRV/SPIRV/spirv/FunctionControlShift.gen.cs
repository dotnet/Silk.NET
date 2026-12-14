// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFunctionControlShift_")]
public enum FunctionControlShift
{
    [NativeName("SpvFunctionControlInlineShift")]
    Inline = 0,

    [NativeName("SpvFunctionControlDontInlineShift")]
    DontInline = 1,

    [NativeName("SpvFunctionControlPureShift")]
    Pure = 2,

    [NativeName("SpvFunctionControlConstShift")]
    Const = 3,

    [NativeName("SpvFunctionControlOptNoneEXTShift")]
    OptNoneEXT = 16,

    [NativeName("SpvFunctionControlOptNoneINTELShift")]
    OptNoneINTEL = 16,
}
