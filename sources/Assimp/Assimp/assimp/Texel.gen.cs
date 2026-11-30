// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiTexel")]
public unsafe partial struct Texel
{
    [NativeName("b")]
    public byte B;

    [NativeName("g")]
    public byte G;

    [NativeName("r")]
    public byte R;

    [NativeName("a")]
    public byte A;

    [NativeName("Equals")]
    public readonly bool Equals(Texel* other)
    {
        return B == other->B && R == other->R && G == other->G && A == other->A;
    }

    [NativeName("NotEquals")]
    public readonly bool NotEquals(Texel* other)
    {
        return B != other->B || R != other->R || G != other->G || A != other->A;
    }

    [NativeName("ToaiColor4t")]
    public readonly aiColor4t<float> ToaiColor4T<Single>()
    {
        return new aiColor4t(R / 255.0f, G / 255.0f, B / 255.0f, A / 255.0f);
    }
}
