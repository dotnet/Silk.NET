// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiVectorKey")]
public unsafe partial struct VectorKey
{
    [NativeName("mTime")]
    public double MTime;

    [NativeName("mValue")]
    public aiVector3t<float> MValue;

    [NativeName("mInterpolation")]
    public AnimInterpolation MInterpolation;

    public VectorKey()
    {
        MTime = 0.0;
        MValue = new aiVector3t();
        MInterpolation = AnimInterpolation.Linear;
    }

    public VectorKey(double time, aiVector3t<float>* value)
    {
        MTime = time;
        MValue = value;
        MInterpolation = AnimInterpolation.Linear;
    }

    [NativeName("Equals")]
    public readonly bool Equals(VectorKey* rhs)
    {
        return rhs->MValue.Equals(&this.MValue);
    }

    [NativeName("NotEquals")]
    public readonly bool NotEquals(VectorKey* rhs)
    {
        return rhs->MValue.NotEquals(&this.MValue);
    }

    [NativeName("LessThan")]
    public readonly bool LessThan(VectorKey* rhs)
    {
        return MTime < rhs->MTime;
    }

    [NativeName("GreaterThan")]
    public readonly bool GreaterThan(VectorKey* rhs)
    {
        return MTime > rhs->MTime;
    }
}
