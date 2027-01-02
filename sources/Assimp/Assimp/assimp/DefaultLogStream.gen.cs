// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiDefaultLogStream")]
[Flags]
public enum DefaultLogStream
{
    None = 0x0,

    [NativeName("aiDefaultLogStream_FILE")]
    File = 0x1,

    [NativeName("aiDefaultLogStream_STDOUT")]
    Stdout = 0x2,

    [NativeName("aiDefaultLogStream_STDERR")]
    Stderr = 0x4,

    [NativeName("aiDefaultLogStream_DEBUGGER")]
    Debugger = 0x8,
}
