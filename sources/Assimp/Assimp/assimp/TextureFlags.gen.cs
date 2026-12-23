// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiTextureFlags")]
[Flags]
public enum TextureFlags
{
    None = 0x0,

    [NativeName("aiTextureFlags_Invert")]
    Invert = 0x1,

    [NativeName("aiTextureFlags_UseAlpha")]
    UseAlpha = 0x2,

    [NativeName("aiTextureFlags_IgnoreAlpha")]
    IgnoreAlpha = 0x4,
}
