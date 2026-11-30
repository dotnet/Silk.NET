// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiPrimitiveType")]
public enum PrimitiveType : uint
{
    [NativeName("aiPrimitiveType_POINT")]
    Point = 1,

    [NativeName("aiPrimitiveType_LINE")]
    Line = 2,

    [NativeName("aiPrimitiveType_TRIANGLE")]
    Triangle = 4,

    [NativeName("aiPrimitiveType_POLYGON")]
    Polygon = 8,

    [NativeName("aiPrimitiveType_NGONEncodingFlag")]
    NgonEncodingFlag = 16,

    [NativeName("_aiPrimitiveType_Force32Bit")]
    IPrimitiveTypeForce32Bit = 2147483647,
}
