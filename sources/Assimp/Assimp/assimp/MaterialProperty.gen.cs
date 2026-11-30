// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiMaterialProperty")]
public unsafe partial struct MaterialProperty
{
    [NativeName("mKey")]
    public String MKey;

    [NativeName("mSemantic")]
    public uint MSemantic;

    [NativeName("mIndex")]
    public uint MIndex;

    [NativeName("mDataLength")]
    public uint MDataLength;

    [NativeName("mType")]
    public PropertyTypeInfo MType;

    [NativeName("mData")]
    public sbyte* MData;

    public MaterialProperty()
    {
        MSemantic = 0;
        MIndex = 0;
        MDataLength = 0;
        MType = PropertyTypeInfo.Float;
        MData = null;
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(MData);
        MData = null;
    }
}
