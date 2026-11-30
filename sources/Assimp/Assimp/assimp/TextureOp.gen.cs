// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiTextureOp")]
public enum TextureOp : uint
{
    [NativeName("aiTextureOp_Multiply")]
    Multiply = 0,

    [NativeName("aiTextureOp_Add")]
    Add = 1,

    [NativeName("aiTextureOp_Subtract")]
    Subtract = 2,

    [NativeName("aiTextureOp_Divide")]
    Divide = 3,

    [NativeName("aiTextureOp_SmoothAdd")]
    SmoothAdd = 4,

    [NativeName("aiTextureOp_SignedAdd")]
    SignedAdd = 5,

    [NativeName("_aiTextureOp_Force32Bit")]
    ITextureOpForce32Bit = 2147483647,
}
