// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiUVTransform")]
public partial struct UVTransform
{
    [NativeName("mTranslation")]
    public aiVector2t<float> MTranslation;

    [NativeName("mScaling")]
    public aiVector2t<float> MScaling;

    [NativeName("mRotation")]
    public float MRotation;

    public UVTransform()
    {
        MTranslation = new aiVector2t(0.0, 0.0);
        MScaling = new aiVector2t(1.0, 1.0);
        MRotation = 0.0;
    }
}
