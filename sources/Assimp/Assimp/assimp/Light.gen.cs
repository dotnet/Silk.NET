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
    public String MName;

    [NativeName("mType")]
    public LightSourceType MType;

    [NativeName("mPosition")]
    public aiVector3t<float> MPosition;

    [NativeName("mDirection")]
    public aiVector3t<float> MDirection;

    [NativeName("mUp")]
    public aiVector3t<float> MUp;

    [NativeName("mAttenuationConstant")]
    public float MAttenuationConstant;

    [NativeName("mAttenuationLinear")]
    public float MAttenuationLinear;

    [NativeName("mAttenuationQuadratic")]
    public float MAttenuationQuadratic;

    [NativeName("mColorDiffuse")]
    public Color3D MColorDiffuse;

    [NativeName("mColorSpecular")]
    public Color3D MColorSpecular;

    [NativeName("mColorAmbient")]
    public Color3D MColorAmbient;

    [NativeName("mAngleInnerCone")]
    public float MAngleInnerCone;

    [NativeName("mAngleOuterCone")]
    public float MAngleOuterCone;

    [NativeName("mSize")]
    public aiVector2t<float> MSize;

    public Light()
    {
        MType = LightSourceType.Undefined;
        MAttenuationConstant = 0.0f;
        MAttenuationLinear = 1.0f;
        MAttenuationQuadratic = 0.0f;
        MAngleInnerCone = (float)((3.141592653589793238462643383279) * 2.0);
        MAngleOuterCone = (float)((3.141592653589793238462643383279) * 2.0);
        MSize = new aiVector2t(0.0f, 0.0f);
    }
}
