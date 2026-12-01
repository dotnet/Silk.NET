// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiTextureMapping")]
public enum TextureMapping : uint
{
    [NativeName("aiTextureMapping_UV")]
    Uv = 0,

    [NativeName("aiTextureMapping_SPHERE")]
    Sphere = 1,

    [NativeName("aiTextureMapping_CYLINDER")]
    Cylinder = 2,

    [NativeName("aiTextureMapping_BOX")]
    Box = 3,

    [NativeName("aiTextureMapping_PLANE")]
    Plane = 4,

    [NativeName("aiTextureMapping_OTHER")]
    Other = 5,

    [NativeName("_aiTextureMapping_Force32Bit")]
    TextureMappingForce32Bit = 2147483647,
}
