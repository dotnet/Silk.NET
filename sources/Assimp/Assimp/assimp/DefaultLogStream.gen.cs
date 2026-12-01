// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiDefaultLogStream")]
public enum DefaultLogStream : uint
{
    [NativeName("aiDefaultLogStream_FILE")]
    DefaultLogStreamFile = 1,

    [NativeName("aiDefaultLogStream_STDOUT")]
    DefaultLogStreamStdout = 2,

    [NativeName("aiDefaultLogStream_STDERR")]
    DefaultLogStreamStderr = 4,

    [NativeName("aiDefaultLogStream_DEBUGGER")]
    DefaultLogStreamDebugger = 8,

    [NativeName("_AI_DLS_ENFORCE_ENUM_SIZE")]
    AiDlsEnforceEnumSize = 2147483647,
}
