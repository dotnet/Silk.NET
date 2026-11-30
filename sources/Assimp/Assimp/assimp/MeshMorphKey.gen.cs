// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiMeshMorphKey")]
public unsafe partial struct MeshMorphKey
{
    [NativeName("mTime")]
    public double MTime;

    [NativeName("mValues")]
    public uint* MValues;

    [NativeName("mWeights")]
    public double* MWeights;

    [NativeName("mNumValuesAndWeights")]
    public uint MNumValuesAndWeights;

    public MeshMorphKey()
    {
        MTime = 0.0;
        MValues = null;
        MWeights = null;
        MNumValuesAndWeights = 0;
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        if ((MNumValuesAndWeights) != 0 && (MValues) != null && (MWeights) != null)
        {
            cxx_delete(MValues);
            cxx_delete(MWeights);
        }
    }
}
