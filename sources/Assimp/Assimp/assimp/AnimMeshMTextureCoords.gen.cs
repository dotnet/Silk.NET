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
    public System.Numerics.Vector3* E0;

    [NativeName("e1")]
    public System.Numerics.Vector3* E1;

    [NativeName("e2")]
    public System.Numerics.Vector3* E2;

    [NativeName("e3")]
    public System.Numerics.Vector3* E3;

    [NativeName("e4")]
    public System.Numerics.Vector3* E4;

    [NativeName("e5")]
    public System.Numerics.Vector3* E5;

    [NativeName("e6")]
    public System.Numerics.Vector3* E6;

    [NativeName("e7")]
    public System.Numerics.Vector3* E7;
    public ref System.Numerics.Vector3* this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            fixed (System.Numerics.Vector3** pThis = &E0)
            {
                return ref pThis[index];
            }
        }
    }
}
