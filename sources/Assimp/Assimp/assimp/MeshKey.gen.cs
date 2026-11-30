// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiMeshKey")]
public unsafe partial struct MeshKey
{
    [NativeName("mTime")]
    public double MTime;

    [NativeName("mValue")]
    public uint MValue;

    public MeshKey()
    {
        MTime = 0.0;
        MValue = 0;
    }

    public MeshKey(double time, uint value)
    {
        MTime = time;
        MValue = value;
    }

    [NativeName("Equals")]
    public readonly bool Equals(MeshKey* o)
    {
        return o->MValue == this.MValue;
    }

    [NativeName("NotEquals")]
    public readonly bool NotEquals(MeshKey* o)
    {
        return o->MValue != this.MValue;
    }

    [NativeName("LessThan")]
    public readonly bool LessThan(MeshKey* o)
    {
        return MTime < o->MTime;
    }

    [NativeName("GreaterThan")]
    public readonly bool GreaterThan(MeshKey* o)
    {
        return MTime > o->MTime;
    }
}
