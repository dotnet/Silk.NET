// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiMorphingMethod")]
public enum MorphingMethod : uint
{
    [NativeName("aiMorphingMethod_UNKNOWN")]
    Unknown = 0,

    [NativeName("aiMorphingMethod_VERTEX_BLEND")]
    VertexBlend = 1,

    [NativeName("aiMorphingMethod_MORPH_NORMALIZED")]
    MorphNormalized = 2,

    [NativeName("aiMorphingMethod_MORPH_RELATIVE")]
    MorphRelative = 3,

    [NativeName("_aiMorphingMethod_Force32Bit")]
    IMorphingMethodForce32Bit = 2147483647,
}
