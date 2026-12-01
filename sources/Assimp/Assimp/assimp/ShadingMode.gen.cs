// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiShadingMode")]
public enum ShadingMode : uint
{
    [NativeName("aiShadingMode_Flat")]
    Flat = 1,

    [NativeName("aiShadingMode_Gouraud")]
    Gouraud = 2,

    [NativeName("aiShadingMode_Phong")]
    Phong = 3,

    [NativeName("aiShadingMode_Blinn")]
    Blinn = 4,

    [NativeName("aiShadingMode_Toon")]
    Toon = 5,

    [NativeName("aiShadingMode_OrenNayar")]
    OrenNayar = 6,

    [NativeName("aiShadingMode_Minnaert")]
    Minnaert = 7,

    [NativeName("aiShadingMode_CookTorrance")]
    CookTorrance = 8,

    [NativeName("aiShadingMode_NoShading")]
    NoShading = 9,

    [NativeName("aiShadingMode_Unlit")]
    Unlit = NoShading,

    [NativeName("aiShadingMode_Fresnel")]
    Fresnel = 10,

    [NativeName("aiShadingMode_PBR_BRDF")]
    PbrBrdf = 11,

    [NativeName("_aiShadingMode_Force32Bit")]
    HadingModeForce32Bit = 2147483647,
}
