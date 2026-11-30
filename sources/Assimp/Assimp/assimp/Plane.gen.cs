// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiPlane")]
public unsafe partial struct Plane
{
    [NativeName("a")]
    public float A;

    [NativeName("b")]
    public float B;

    [NativeName("c")]
    public float C;

    [NativeName("d")]
    public float D;

    public Plane()
    {
        A = 0.0f;
        B = 0.0f;
        C = 0.0f;
        D = 0.0f;
    }

    public Plane(float _a, float _b, float _c, float _d)
    {
        A = _a;
        B = _b;
        C = _c;
        D = _d;
    }

    public Plane(Plane* o)
    {
        this.A = o->A;
        this.B = o->B;
        this.C = o->C;
        this.D = o->D;
    }
}
