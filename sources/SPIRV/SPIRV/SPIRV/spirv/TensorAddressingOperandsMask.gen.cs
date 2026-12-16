// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvTensorAddressingOperandsMask_")]
[Flags]
public enum TensorAddressingOperandsMask
{
    [NativeName("SpvTensorAddressingOperandsMaskNone")]
    None = 0x0,

    [NativeName("SpvTensorAddressingOperandsTensorViewMask")]
    TensorView = 0x1,

    [NativeName("SpvTensorAddressingOperandsDecodeFuncMask")]
    DecodeFunc = 0x2,

    [NativeName("SpvTensorAddressingOperandsDecodeVectorFuncMask")]
    DecodeVectorFunc = 0x4,
}
