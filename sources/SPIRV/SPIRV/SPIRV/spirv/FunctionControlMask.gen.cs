// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFunctionControlMask_")]
[Flags]
public enum FunctionControlMask
{
    [NativeName("SpvFunctionControlMaskNone")]
    None = 0x0,

    [NativeName("SpvFunctionControlInlineMask")]
    Inline = 0x1,

    [NativeName("SpvFunctionControlDontInlineMask")]
    DontInline = 0x2,

    [NativeName("SpvFunctionControlPureMask")]
    Pure = 0x4,

    [NativeName("SpvFunctionControlConstMask")]
    Const = 0x8,

    [NativeName("SpvFunctionControlOptNoneEXTMask")]
    OptNoneEXT = 0x10000,

    [NativeName("SpvFunctionControlOptNoneINTELMask")]
    OptNoneINTEL = 0x10000,
}
