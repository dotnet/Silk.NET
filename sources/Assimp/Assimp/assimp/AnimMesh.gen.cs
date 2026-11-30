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

    public AnimMesh()
    {
        MVertices = null;
        MNormals = null;
        MTangents = null;
        MBitangents = null;
        MColors = new aiColor4t<float>*[8]
        {
            null,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
        };
        MTextureCoords = new aiVector3t<float>*[8]
        {
            null,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
        };
        MNumVertices = 0;
        MWeight = 0.0f;
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(MVertices);
        cxx_delete(MNormals);
        cxx_delete(MTangents);
        cxx_delete(MBitangents);
        for (uint a = 0; a < 0x8; a++)
        {
            cxx_delete(&MTextureCoords[a]);
        }
        for (uint a = 0; a < 0x8; a++)
        {
            cxx_delete(&MColors[a]);
        }
    }

    [NativeName("HasPositions")]
    public readonly bool HasPositions()
    {
        return MVertices != null;
    }

    [NativeName("HasNormals")]
    public readonly bool HasNormals()
    {
        return MNormals != null;
    }

    [NativeName("HasTangentsAndBitangents")]
    public readonly bool HasTangentsAndBitangents()
    {
        return MTangents != null;
    }

    [NativeName("HasVertexColors")]
    public readonly bool HasVertexColors(uint pIndex)
    {
        return pIndex >= 0x8 ? false : &MColors[pIndex] != null;
    }

    [NativeName("HasTextureCoords")]
    public readonly bool HasTextureCoords(uint pIndex)
    {
        return pIndex >= 0x8 ? false : &MTextureCoords[pIndex] != null;
    }
}
