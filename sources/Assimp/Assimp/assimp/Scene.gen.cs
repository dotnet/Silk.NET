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
}
