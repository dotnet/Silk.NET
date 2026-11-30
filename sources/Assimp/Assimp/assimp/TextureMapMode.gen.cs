// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiTextureMapMode")]
public enum TextureMapMode : uint
{
    [NativeName("aiTextureMapMode_Wrap")]
    Wrap = 0,

    [NativeName("aiTextureMapMode_Clamp")]
    Clamp = 1,

    [NativeName("aiTextureMapMode_Mirror")]
    Mirror = 2,

    [NativeName("aiTextureMapMode_Decal")]
    Decal = 3,

    [NativeName("_aiTextureMapMode_Force32Bit")]
    TextureMapModeForce32Bit = 2147483647,
}
