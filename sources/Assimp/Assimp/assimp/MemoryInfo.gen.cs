// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiMemoryInfo")]
public partial struct MemoryInfo
{
    [NativeName("textures")]
    public uint Textures;

    [NativeName("materials")]
    public uint Materials;

    [NativeName("meshes")]
    public uint Meshes;

    [NativeName("nodes")]
    public uint Nodes;

    [NativeName("animations")]
    public uint Animations;

    [NativeName("cameras")]
    public uint Cameras;

    [NativeName("lights")]
    public uint Lights;

    [NativeName("total")]
    public uint Total;

    public MemoryInfo()
    {
        Textures = 0;
        Materials = 0;
        Meshes = 0;
        Nodes = 0;
        Animations = 0;
        Cameras = 0;
        Lights = 0;
        Total = 0;
    }
}
