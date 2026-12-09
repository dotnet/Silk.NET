// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiReturn")]
public enum Return
{
    [NativeName("aiReturn_OUTOFMEMORY")]
    OutOfMemory = -3,

    [NativeName("aiReturn_FAILURE")]
    Failure = -1,

    [NativeName("aiReturn_SUCCESS")]
    Success = 0,
}
