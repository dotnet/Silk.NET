// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiAnimMesh")]
public unsafe partial struct AnimMesh
{
    [NativeName("mName")]
    public AssimpString MName;

    [NativeName("mVertices")]
    public System.Numerics.Vector3* MVertices;

    [NativeName("mNormals")]
    public System.Numerics.Vector3* MNormals;

    [NativeName("mTangents")]
    public System.Numerics.Vector3* MTangents;

    [NativeName("mBitangents")]
    public System.Numerics.Vector3* MBitangents;

    [NativeName("mColors")]
    public AnimMeshMColors MColors;

    [NativeName("mTextureCoords")]
    public AnimMeshMTextureCoords MTextureCoords;

    [NativeName("mNumVertices")]
    public uint MNumVertices;

    [NativeName("mWeight")]
    public float MWeight;
}
