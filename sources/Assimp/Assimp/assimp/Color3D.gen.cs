// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;
[NativeName("aiColor3D")]
public unsafe partial struct Color3D
{
    [NativeName("r")]
    public float R;
    [NativeName("g")]
    public float G;
    [NativeName("b")]
    public float B;
    public Color3D()
    {
        R = 0.0f;
        G = 0.0f;
        B = 0.0f;
    }

    public Color3D(float _r, float _g, float _b)
    {
        R = _r;
        G = _g;
        B = _b;
    }

    public Color3D(float _r)
    {
        R = _r;
        G = _r;
        B = _r;
    }

    public Color3D(Color3D* o)
    {
        this.R = o->R;
        this.G = o->G;
        this.B = o->B;
    }

    [NativeName("op_Assign")]
    public Color3D* OpAssign(Color3D* o)
    {
        R = o->R;
        G = o->G;
        B = o->B;
        return (Color3D*)Unsafe.AsPointer(ref this);
    }

    [NativeName("Equals")]
    public readonly bool Equals(Color3D* other)
    {
        return R == other->R && G == other->G && B == other->B;
    }

    [NativeName("NotEquals")]
    public readonly bool NotEquals(Color3D* other)
    {
        return R != other->R || G != other->G || B != other->B;
    }

    [NativeName("LessThan")]
    public readonly bool LessThan(Color3D* other)
    {
        return R < other->R || (R == other->R && (G < other->G || (G == other->G && B < other->B)));
    }

    [NativeName("Add")]
    public readonly Color3D Add(Color3D* c)
    {
        return new Color3D(R + c->R, G + c->G, B + c->B);
    }

    [NativeName("Subtract")]
    public readonly Color3D Subtract(Color3D* c)
    {
        return new Color3D(R - c->R, G - c->G, B - c->B);
    }

    [NativeName("Multiply")]
    public readonly Color3D Multiply(Color3D* c)
    {
        return new Color3D(R * c->R, G * c->G, B * c->B);
    }

    [NativeName("Multiply")]
    public readonly Color3D Multiply(float f)
    {
        return new Color3D(R * f, G * f, B * f);
    }

    public readonly float operator [ ]
    ([NativeTypeName("unsigned int")]
    [NativeName("i")]
    uint I ) { return  *( &r +i ) ; [NativeName("IsBlack")]
    }public readonly bool IsBlack()
    {
        float epsilon = (float)(10e-3);
        return fabs(R) < epsilon && fabs(G) < epsilon && fabs(B) < epsilon;
    }
}