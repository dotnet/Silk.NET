// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiTexture")]
public unsafe partial struct Texture
{
    [NativeName("mWidth")]
    public uint MWidth;

    [NativeName("mHeight")]
    public uint MHeight;

    [NativeName("achFormatHint")]
    public TextureAchFormatHint AchFormatHint;

    [NativeName("pcData")]
    public Texel* PcData;

    [NativeName("mFilename")]
    public String MFilename;

    public Texture()
    {
        MWidth = 0;
        MHeight = 0;
        PcData = null;
        MFilename = new String();
        AchFormatHint = default;
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(PcData);
    }

    [NativeName("CheckFormat")]
    public readonly bool CheckFormat(sbyte* s)
    {
        if (null == s)
        {
            return false;
        }
        return (0 == strncmp(&AchFormatHint, s, (uint)(sizeof(sbyte))));
    }
}
