// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFunctionParameterAttribute_")]
public enum VFunctionParameterAttribute : uint
{
    [NativeName("SpvFunctionParameterAttributeZext")]
    Zext = 0,

    [NativeName("SpvFunctionParameterAttributeSext")]
    Sext = 1,

    [NativeName("SpvFunctionParameterAttributeByVal")]
    ByVal = 2,

    [NativeName("SpvFunctionParameterAttributeSret")]
    Sret = 3,

    [NativeName("SpvFunctionParameterAttributeNoAlias")]
    NoAlias = 4,

    [NativeName("SpvFunctionParameterAttributeNoCapture")]
    NoCapture = 5,

    [NativeName("SpvFunctionParameterAttributeNoWrite")]
    NoWrite = 6,

    [NativeName("SpvFunctionParameterAttributeNoReadWrite")]
    NoReadWrite = 7,

    [NativeName("SpvFunctionParameterAttributeRuntimeAlignedALTERA")]
    RuntimeAlignedAltera = 5940,

    [NativeName("SpvFunctionParameterAttributeRuntimeAlignedINTEL")]
    RuntimeAlignedIntel = 5940,

    [NativeName("SpvFunctionParameterAttributeMax")]
    Max = 2147483647,
}
