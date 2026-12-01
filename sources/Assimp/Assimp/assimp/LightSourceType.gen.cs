// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiLightSourceType")]
public enum LightSourceType : uint
{
    [NativeName("aiLightSource_UNDEFINED")]
    Undefined = 0,

    [NativeName("aiLightSource_DIRECTIONAL")]
    Directional = 1,

    [NativeName("aiLightSource_POINT")]
    Point = 2,

    [NativeName("aiLightSource_SPOT")]
    Spot = 3,

    [NativeName("aiLightSource_AMBIENT")]
    Ambient = 4,

    [NativeName("aiLightSource_AREA")]
    Area = 5,

    [NativeName("_aiLightSource_Force32Bit")]
    ILightSourceForce32Bit = 2147483647,
}
