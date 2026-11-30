// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiScene")]
public unsafe partial struct Scene
{
    [NativeName("mFlags")]
    public uint MFlags;

    [NativeName("mRootNode")]
    public Node* MRootNode;

    [NativeName("mNumMeshes")]
    public uint MNumMeshes;

    [NativeName("mMeshes")]
    public Mesh** MMeshes;

    [NativeName("mNumMaterials")]
    public uint MNumMaterials;

    [NativeName("mMaterials")]
    public Material** MMaterials;

    [NativeName("mNumAnimations")]
    public uint MNumAnimations;

    [NativeName("mAnimations")]
    public Animation** MAnimations;

    [NativeName("mNumTextures")]
    public uint MNumTextures;

    [NativeName("mTextures")]
    public Texture** MTextures;

    [NativeName("mNumLights")]
    public uint MNumLights;

    [NativeName("mLights")]
    public Light** MLights;

    [NativeName("mNumCameras")]
    public uint MNumCameras;

    [NativeName("mCameras")]
    public Camera** MCameras;

    [NativeName("mMetaData")]
    public Metadata* MMetaData;

    [NativeName("mName")]
    public String MName;

    [NativeName("mNumSkeletons")]
    public uint MNumSkeletons;

    [NativeName("mSkeletons")]
    public Skeleton** MSkeletons;

    [NativeName("mPrivate")]
    public void* MPrivate;

    [DllImport("assimp", EntryPoint = "??0aiScene@@QEAA@XZ", ExactSpelling = true)]
    public static extern aiScene(Scene* pThis);

    [NativeName("Dispose")]
    [DllImport("assimp", EntryPoint = "??_DaiScene@@QEAAXXZ", ExactSpelling = true)]
    public static extern void Dispose(Scene* pThis);

    [NativeName("HasMeshes")]
    public readonly bool HasMeshes()
    {
        return MMeshes != null && MNumMeshes > 0;
    }

    [NativeName("HasMaterials")]
    public readonly bool HasMaterials()
    {
        return MMaterials != null && MNumMaterials > 0;
    }

    [NativeName("HasLights")]
    public readonly bool HasLights()
    {
        return MLights != null && MNumLights > 0;
    }

    [NativeName("HasTextures")]
    public readonly bool HasTextures()
    {
        return MTextures != null && MNumTextures > 0;
    }

    [NativeName("HasCameras")]
    public readonly bool HasCameras()
    {
        return MCameras != null && MNumCameras > 0;
    }

    [NativeName("HasAnimations")]
    public readonly bool HasAnimations()
    {
        return MAnimations != null && MNumAnimations > 0;
    }

    [NativeName("HasSkeletons")]
    public readonly bool HasSkeletons()
    {
        return MSkeletons != null && MNumSkeletons > 0;
    }

    [NativeName("GetShortFilename")]
    public static sbyte* GetShortFilename(sbyte* filename)
    {
        sbyte* lastSlash = strrchr(filename, '/');
        sbyte* lastBackSlash = strrchr(filename, '\\');
        if (lastSlash < lastBackSlash)
        {
            lastSlash = lastBackSlash;
        }
        sbyte* shortFilename = lastSlash != null ? lastSlash + 1 : filename;
        return shortFilename;
    }

    [NativeName("GetEmbeddedTexture")]
    public readonly Texture* GetEmbeddedTexture(sbyte* filename)
    {
        return GetEmbeddedTextureAndIndex(filename).first;
    }

    [NativeName("GetEmbeddedTextureAndIndex")]
    public readonly @pair<IntPtr, int> GetEmbeddedTextureAndIndex(sbyte* filename)
    {
        if (null == filename)
        {
            return make_pair(&null, &-1);
        }
        if ((sbyte)('*') == *filename)
        {
            int index = atoi(filename + 1);
            if (0 > index || unchecked(MNumTextures <= (uint)(index)))
            {
                return make_pair(&null, &-1);
            }
            return make_pair(MTextures[index], &index);
        }
        sbyte* shortFilename = Scene.GetShortFilename(filename);
        if (null == shortFilename)
        {
            return make_pair(&null, &-1);
        }
        for (uint i = 0; i < MNumTextures; i++)
        {
            sbyte* shortTextureFilename = Scene.GetShortFilename(MTextures[i]->MFilename.CStr());
            if (strcmp(shortTextureFilename, shortFilename) == 0)
            {
                return make_pair(MTextures[i], &(int)(i));
            }
        }
        return make_pair(&null, &-1);
    }

    [NativeName("findBone")]
    public readonly Bone* FindBone(String* name)
    {
        for (nuint m = 0; m < MNumMeshes; m++)
        {
            Mesh* mesh = MMeshes[m];
            if (mesh == null)
            {
                continue;
            }
            for (nuint b = 0; b < mesh->MNumBones; b++)
            {
                Bone* bone = mesh->MBones[b];
                if (bone == null)
                {
                    continue;
                }
                if (name.Equals(&bone->MName))
                {
                    return bone;
                }
            }
        }
        return null;
    }
}
