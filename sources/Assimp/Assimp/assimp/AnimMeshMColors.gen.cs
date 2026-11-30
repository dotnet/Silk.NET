// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("_mColors_e__FixedBuffer")]
public unsafe partial struct AnimMeshMColors
{
    [NativeName("e0")]
    public aiColor4t<float>* E0;

    [NativeName("e1")]
    public aiColor4t<float>* E1;

    [NativeName("e2")]
    public aiColor4t<float>* E2;

    [NativeName("e3")]
    public aiColor4t<float>* E3;

    [NativeName("e4")]
    public aiColor4t<float>* E4;

    [NativeName("e5")]
    public aiColor4t<float>* E5;

    [NativeName("e6")]
    public aiColor4t<float>* E6;

    [NativeName("e7")]
    public aiColor4t<float>* E7;
    public ref aiColor4t<float>* this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            fixed (aiColor4t<float>** pThis = &E0)
            {
                return ref pThis[index];
            }
        }
    }
}
