// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiMetadataType")]
public enum MetadataType : uint
{
    [NativeName("AI_BOOL")]
    Bool = 0,

    [NativeName("AI_INT32")]
    Int32 = 1,

    [NativeName("AI_UINT64")]
    Uint64 = 2,

    [NativeName("AI_FLOAT")]
    Float = 3,

    [NativeName("AI_DOUBLE")]
    Double = 4,

    [NativeName("AI_AISTRING")]
    Aistring = 5,

    [NativeName("AI_AIVECTOR3D")]
    Aivector3D = 6,

    [NativeName("AI_AIMETADATA")]
    Aimetadata = 7,

    [NativeName("AI_INT64")]
    Int64 = 8,

    [NativeName("AI_UINT32")]
    Uint32 = 9,

    [NativeName("AI_META_MAX")]
    MetaMax = 10,

    [NativeName("FORCE_32BIT")]
    Force32Bit = 2147483647,
}
