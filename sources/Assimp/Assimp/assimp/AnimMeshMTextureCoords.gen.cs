// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("_mTextureCoords_e__FixedBuffer")]
public unsafe partial struct AnimMeshMTextureCoords
{
    [NativeName("e0")]
    public aiVector3t<float>* E0;

    [NativeName("e1")]
    public aiVector3t<float>* E1;

    [NativeName("e2")]
    public aiVector3t<float>* E2;

    [NativeName("e3")]
    public aiVector3t<float>* E3;

    [NativeName("e4")]
    public aiVector3t<float>* E4;

    [NativeName("e5")]
    public aiVector3t<float>* E5;

    [NativeName("e6")]
    public aiVector3t<float>* E6;

    [NativeName("e7")]
    public aiVector3t<float>* E7;
    public ref aiVector3t<float>* this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            fixed (aiVector3t<float>** pThis = &E0)
            {
                return ref pThis[index];
            }
        }
    }
}
