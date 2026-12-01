// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiAnimInterpolation")]
public enum AnimInterpolation : uint
{
    [NativeName("aiAnimInterpolation_Step")]
    Step = 0,

    [NativeName("aiAnimInterpolation_Linear")]
    Linear = 1,

    [NativeName("aiAnimInterpolation_Spherical_Linear")]
    SphericalLinear = 2,

    [NativeName("aiAnimInterpolation_Cubic_Spline")]
    CubicSpline = 3,

    [NativeName("_aiAnimInterpolation_Force32Bit")]
    MInterpolationForce32Bit = 2147483647,
}
