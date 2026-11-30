// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;
[NativeName("aiMesh")]
public unsafe partial struct Mesh
{
    [NativeName("mPrimitiveTypes")]
    public uint MPrimitiveTypes;
    [NativeName("mNumVertices")]
    public uint MNumVertices;
    [NativeName("mNumFaces")]
    public uint MNumFaces;
    [NativeName("mVertices")]
    public aiVector3t<float>* MVertices;
    [NativeName("mNormals")]
    public aiVector3t<float>* MNormals;
    [NativeName("mTangents")]
    public aiVector3t<float>* MTangents;
    [NativeName("mBitangents")]
    public aiVector3t<float>* MBitangents;
    [NativeName("mColors")]
    public MeshMColors MColors;
    [NativeName("mTextureCoords")]
    public MeshMTextureCoords MTextureCoords;
    [NativeName("mNumUVComponents")]
    public MeshMNumUVComponents MNumUVComponents;
    [NativeName("mFaces")]
    public Face* MFaces;
    [NativeName("mNumBones")]
    public uint MNumBones;
    [NativeName("mBones")]
    public Bone** MBones;
    [NativeName("mMaterialIndex")]
    public uint MMaterialIndex;
    [NativeName("mName")]
    public String MName;
    [NativeName("mNumAnimMeshes")]
    public uint MNumAnimMeshes;
    [NativeName("mAnimMeshes")]
    public AnimMesh** MAnimMeshes;
    [NativeName("mMethod")]
    public MorphingMethod MMethod;
    [NativeName("mAABB")]
    public aiAABB MAabb;
    [NativeName("mTextureCoordsNames")]
    public String** MTextureCoordsNames;
    public Mesh()
    {
        MPrimitiveTypes = 0;
        MNumVertices = 0;
        MNumFaces = 0;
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
        MNumUVComponents = new uint[8]
        {
            0,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
        };
        MFaces = null;
        MNumBones = 0;
        MBones = null;
        MMaterialIndex = 0;
        MNumAnimMeshes = 0;
        MAnimMeshes = null;
        MMethod = MorphingMethod.Unknown;
        MAabb = new aiAABB();
        MTextureCoordsNames = null;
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

        if ((MTextureCoordsNames) != null)
        {
            for (uint a = 0; a < 0x8; a++)
            {
                cxx_delete(MTextureCoordsNames[a]);
            }

            cxx_delete(MTextureCoordsNames);
        }

        for (uint a = 0; a < 0x8; a++)
        {
            cxx_delete(&MColors[a]);
        }

        if ((MNumBones) != 0 && (MBones) != null)
        {
            unordered_set<IntPtr> bones = new unordered_set();
            for (uint a = 0; a < MNumBones; a++)
            {
                if ((MBones[a]) != null)
                {
                    _ = _Multiis_same_v_Is_simple_alloc_vbones.insert(MBones[a]);
                }
            };
            cxx_delete(MBones);
        }

        if ((MNumAnimMeshes) != 0 && (MAnimMeshes) != null)
        {
            for (uint a = 0; a < MNumAnimMeshes; a++)
            {
                cxx_delete(MAnimMeshes[a]);
            }

            cxx_delete(MAnimMeshes);
        }

        cxx_delete(MFaces);
    }

    [NativeName("HasPositions")]
    public readonly bool HasPositions()
    {
        return MVertices != null && MNumVertices > 0;
    }

    [NativeName("HasFaces")]
    public readonly bool HasFaces()
    {
        return MFaces != null && MNumFaces > 0;
    }

    [NativeName("HasNormals")]
    public readonly bool HasNormals()
    {
        return MNormals != null && MNumVertices > 0;
    }

    [NativeName("HasTangentsAndBitangents")]
    public readonly bool HasTangentsAndBitangents()
    {
        return MTangents != null && MBitangents != null && MNumVertices > 0;
    }

    [NativeName("HasVertexColors")]
    public readonly bool HasVertexColors(uint index)
    {
        if (index >= 0x8)
        {
            return false;
        }

        return &MColors[index] != null && MNumVertices > 0;
    }

    [NativeName("HasTextureCoords")]
    public readonly bool HasTextureCoords(uint index)
    {
        if (index >= 0x8)
        {
            return false;
        }

        return (&MTextureCoords[index] != null && MNumVertices > 0);
    }

    [NativeName("GetNumUVChannels")]
    public readonly uint GetNumUVChannels()
    {
        uint n = 0;
        for (uint i = 0; i < 0x8; i++)
        {
            if ((MTextureCoords[i]) != null)
            {
                ++n;
            }
        }

        return n;
    }

    [NativeName("GetNumColorChannels")]
    public readonly uint GetNumColorChannels()
    {
        uint n = 0;
        while (n < 0x8 && (MColors[n]) != null)
        {
            ++n;
        }

        return n;
    }

    [NativeName("HasBones")]
    public readonly bool HasBones()
    {
        return MBones != null && MNumBones > 0;
    }

    [NativeName("HasTextureCoordsName")]
    public readonly bool HasTextureCoordsName(uint pIndex)
    {
        if (MTextureCoordsNames == null || pIndex >= 0x8)
        {
            return false;
        }

        return MTextureCoordsNames[pIndex] != null;
    }

    [NativeName("SetTextureCoordsName")]
    public void SetTextureCoordsName(uint pIndex, String* texCoordsName)
    {
        if (pIndex >= 0x8)
        {
            return;
        }

        if (MTextureCoordsNames == null)
        {
            MTextureCoordsNames = cxx_new<String*>(sizeof(String*));
            for (nuint i = 0; i < 0x8; ++i)
            {
                MTextureCoordsNames[i] = null;
            }
        }

        if (texCoordsName->Length == 0)
        {
            cxx_delete(MTextureCoordsNames[pIndex]);
            MTextureCoordsNames[pIndex] = null;
            return;
        }

        if (MTextureCoordsNames[pIndex] == null)
        {
            MTextureCoordsNames[pIndex] = cxx_new<String>(sizeof(String));
            = texCoordsName return;
        }

        *MTextureCoordsNames[pIndex].op_Assign(texCoordsName);
    }

    [NativeName("GetTextureCoordsName")]
    public readonly String* GetTextureCoordsName(uint index)
    {
        if (MTextureCoordsNames == null || index >= 0x8)
        {
            return null;
        }

        return MTextureCoordsNames[index];
    }
}