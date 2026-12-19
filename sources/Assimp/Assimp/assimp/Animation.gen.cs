// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiAnimation")]
public unsafe partial struct Animation
{
    [NativeName("mName")]
    public AssimpString MName;

    [NativeName("mDuration")]
    public double MDuration;

    [NativeName("mTicksPerSecond")]
    public double MTicksPerSecond;

    [NativeName("mNumChannels")]
    public uint MNumChannels;

    [NativeName("mChannels")]
    public NodeAnim** MChannels;

    [NativeName("mNumMeshChannels")]
    public uint MNumMeshChannels;

    [NativeName("mMeshChannels")]
    public MeshAnim** MMeshChannels;

    [NativeName("mNumMorphMeshChannels")]
    public uint MNumMorphMeshChannels;

    [NativeName("mMorphMeshChannels")]
    public MeshMorphAnim** MMorphMeshChannels;
}
