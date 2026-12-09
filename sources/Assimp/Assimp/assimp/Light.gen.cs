// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiLight")]
public partial struct Light
{
    [NativeName("mName")]
    public AssimpString MName;

    [NativeName("mType")]
    public LightSourceType MType;

    [NativeName("mPosition")]
    public System.Numerics.Vector3 MPosition;

    [NativeName("mDirection")]
    public System.Numerics.Vector3 MDirection;

    [NativeName("mUp")]
    public System.Numerics.Vector3 MUp;

    [NativeName("mAttenuationConstant")]
    public float MAttenuationConstant;

    [NativeName("mAttenuationLinear")]
    public float MAttenuationLinear;

    [NativeName("mAttenuationQuadratic")]
    public float MAttenuationQuadratic;

    [NativeName("mColorDiffuse")]
    public System.Numerics.Vector3 MColorDiffuse;

    [NativeName("mColorSpecular")]
    public System.Numerics.Vector3 MColorSpecular;

    [NativeName("mColorAmbient")]
    public System.Numerics.Vector3 MColorAmbient;

    [NativeName("mAngleInnerCone")]
    public float MAngleInnerCone;

    [NativeName("mAngleOuterCone")]
    public float MAngleOuterCone;

    [NativeName("mSize")]
    public System.Numerics.Vector2 MSize;
}
