// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiCamera")]
public partial struct Camera
{
    [NativeName("mName")]
    public AssimpString MName;

    [NativeName("mPosition")]
    public System.Numerics.Vector3 MPosition;

    [NativeName("mUp")]
    public System.Numerics.Vector3 MUp;

    [NativeName("mLookAt")]
    public System.Numerics.Vector3 MLookAt;

    [NativeName("mHorizontalFOV")]
    public float MHorizontalFov;

    [NativeName("mClipPlaneNear")]
    public float MClipPlaneNear;

    [NativeName("mClipPlaneFar")]
    public float MClipPlaneFar;

    [NativeName("mAspect")]
    public float MAspect;

    [NativeName("mOrthographicWidth")]
    public float MOrthographicWidth;
}
