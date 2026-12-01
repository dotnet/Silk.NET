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
    public String MName;

    [NativeName("mVertices")]
    public aiVector3t<float>* MVertices;

    [NativeName("mNormals")]
    public aiVector3t<float>* MNormals;

    [NativeName("mTangents")]
    public aiVector3t<float>* MTangents;

    [NativeName("mBitangents")]
    public aiVector3t<float>* MBitangents;

    [NativeName("mColors")]
    public AnimMeshMColors MColors;

    [NativeName("mTextureCoords")]
    public AnimMeshMTextureCoords MTextureCoords;

    [NativeName("mNumVertices")]
    public uint MNumVertices;

    [NativeName("mWeight")]
    public float MWeight;
}
