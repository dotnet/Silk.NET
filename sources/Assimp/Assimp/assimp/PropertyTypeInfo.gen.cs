// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiPropertyTypeInfo")]
public enum PropertyTypeInfo : uint
{
    [NativeName("aiPTI_Float")]
    Float = 1,

    [NativeName("aiPTI_Double")]
    Double = 2,

    [NativeName("aiPTI_String")]
    String = 3,

    [NativeName("aiPTI_Integer")]
    Integer = 4,

    [NativeName("aiPTI_Buffer")]
    Buffer = 5,

    [NativeName("_aiPTI_Force32Bit")]
    AiPtiForce32Bit = 2147483647,
}
