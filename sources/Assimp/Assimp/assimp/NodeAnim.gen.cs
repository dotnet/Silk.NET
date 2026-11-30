// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiNodeAnim")]
public unsafe partial struct NodeAnim
{
    [NativeName("mNodeName")]
    public String MNodeName;

    [NativeName("mNumPositionKeys")]
    public uint MNumPositionKeys;

    [NativeName("mPositionKeys")]
    public VectorKey* MPositionKeys;

    [NativeName("mNumRotationKeys")]
    public uint MNumRotationKeys;

    [NativeName("mRotationKeys")]
    public QuatKey* MRotationKeys;

    [NativeName("mNumScalingKeys")]
    public uint MNumScalingKeys;

    [NativeName("mScalingKeys")]
    public VectorKey* MScalingKeys;

    [NativeName("mPreState")]
    public AnimBehaviour MPreState;

    [NativeName("mPostState")]
    public AnimBehaviour MPostState;

    public NodeAnim()
    {
        MNumPositionKeys = 0;
        MPositionKeys = null;
        MNumRotationKeys = 0;
        MRotationKeys = null;
        MNumScalingKeys = 0;
        MScalingKeys = null;
        MPreState = AnimBehaviour.Default;
        MPostState = AnimBehaviour.Default;
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(MPositionKeys);
        cxx_delete(MRotationKeys);
        cxx_delete(MScalingKeys);
    }
}
