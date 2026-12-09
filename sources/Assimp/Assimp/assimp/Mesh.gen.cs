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
    public System.Numerics.Vector3* MVertices;

    [NativeName("mNormals")]
    public System.Numerics.Vector3* MNormals;

    [NativeName("mTangents")]
    public System.Numerics.Vector3* MTangents;

    [NativeName("mBitangents")]
    public System.Numerics.Vector3* MBitangents;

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
    public AssimpString MName;

    [NativeName("mNumAnimMeshes")]
    public uint MNumAnimMeshes;

    [NativeName("mAnimMeshes")]
    public AnimMesh** MAnimMeshes;

    [NativeName("mMethod")]
    public MorphingMethod MMethod;

    [NativeName("mAABB")]
    public Silk.NET.Maths.Box3D<float> MAabb;

    [NativeName("mTextureCoordsNames")]
    public AssimpString** MTextureCoordsNames;
}
