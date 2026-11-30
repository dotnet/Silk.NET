// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiSkeletonBone")]
public unsafe partial struct SkeletonBone
{
    [NativeName("mParent")]
    public int MParent;

    [NativeName("mArmature")]
    public Node* MArmature;

    [NativeName("mNode")]
    public Node* MNode;

    [NativeName("mNumnWeights")]
    public uint MNumnWeights;

    [NativeName("mMeshId")]
    public Mesh* MMeshId;

    [NativeName("mWeights")]
    public VertexWeight* MWeights;

    [NativeName("mOffsetMatrix")]
    public aiMatrix4x4t<float> MOffsetMatrix;

    [NativeName("mLocalMatrix")]
    public aiMatrix4x4t<float> MLocalMatrix;

    public SkeletonBone()
    {
        MParent = -1;
        MArmature = null;
        MNode = null;
        MNumnWeights = 0;
        MMeshId = null;
        MWeights = null;
        MOffsetMatrix = new aiMatrix4x4t();
        MLocalMatrix = new aiMatrix4x4t();
    }

    public SkeletonBone(uint parent)
    {
        MParent = parent;
        MArmature = null;
        MNode = null;
        MNumnWeights = 0;
        MMeshId = null;
        MWeights = null;
        MOffsetMatrix = new aiMatrix4x4t();
        MLocalMatrix = new aiMatrix4x4t();
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(MWeights);
        MWeights = null;
    }
}
