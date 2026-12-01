// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiOrigin")]
public enum Origin : uint
{
    [NativeName("aiOrigin_SET")]
    Set = 0,

    [NativeName("aiOrigin_CUR")]
    Cur = 1,

    [NativeName("aiOrigin_END")]
    End = 2,

    [NativeName("_AI_ORIGIN_ENFORCE_ENUM_SIZE")]
    AiOriginEnforceEnumSize = 2147483647,
}
