// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiCamera")]
public unsafe partial struct Camera
{
    [NativeName("mName")]
    public String MName;

    [NativeName("mPosition")]
    public aiVector3t<float> MPosition;

    [NativeName("mUp")]
    public aiVector3t<float> MUp;

    [NativeName("mLookAt")]
    public aiVector3t<float> MLookAt;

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

    public Camera()
    {
        MUp = new aiVector3t(0.0f, 1.0f, 0.0f);
        MLookAt = new aiVector3t(0.0f, 0.0f, 1.0f);
        MHorizontalFov = 0.25f * (float)(3.141592653589793238462643383279);
        MClipPlaneNear = 0.1f;
        MClipPlaneFar = 1000.0f;
        MAspect = 0.0f;
        MOrthographicWidth = 0.0f;
    }

    [NativeName("GetCameraMatrix")]
    public readonly void GetCameraMatrix(aiMatrix4x4t<float>* @out)
    {
        aiVector3t<float> zaxis = MLookAt;
        _ = zaxis.Normalize();
        aiVector3t<float> yaxis = MUp;
        _ = yaxis.Normalize();
        aiVector3t<float> xaxis = Xor(&MUp, &MLookAt);
        _ = xaxis.Normalize();
        @out->a4 = -(Multiply(&xaxis, &MPosition));
        @out->b4 = -(Multiply(&yaxis, &MPosition));
        @out->c4 = -(Multiply(&zaxis, &MPosition));
        @out->a1 = xaxis.x;
        @out->a2 = xaxis.y;
        @out->a3 = xaxis.z;
        @out->b1 = yaxis.x;
        @out->b2 = yaxis.y;
        @out->b3 = yaxis.z;
        @out->c1 = zaxis.x;
        @out->c2 = zaxis.y;
        @out->c3 = zaxis.z;
        @out->d1 = @out->d2 = @out->d3 = 0.0f;
        @out->d4 = 1.0f;
    }
}
