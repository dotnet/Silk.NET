// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiVertexWeight")]
public unsafe partial struct VertexWeight
{
    [NativeName("mVertexId")]
    public uint MVertexId;

    [NativeName("mWeight")]
    public float MWeight;

    public VertexWeight()
    {
        MVertexId = 0;
        MWeight = 0.0f;
    }

    public VertexWeight(uint pID, float pWeight)
    {
        MVertexId = pID;
        MWeight = pWeight;
    }

    [NativeName("Equals")]
    public readonly bool Equals(VertexWeight* rhs)
    {
        return (MVertexId == rhs->MVertexId && MWeight == rhs->MWeight);
    }

    [NativeName("NotEquals")]
    public readonly bool NotEquals(VertexWeight* rhs)
    {
        return (*this.Equals(rhs));
    }
}
