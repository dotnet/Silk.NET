// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiFile")]
public unsafe partial struct File
{
    [NativeName("ReadProc")]
    public FileReadProc ReadProc;

    [NativeName("WriteProc")]
    public FileWriteProc WriteProc;

    [NativeName("TellProc")]
    public FileTellProc TellProc;

    [NativeName("FileSizeProc")]
    public FileTellProc FileSizeProc;

    [NativeName("SeekProc")]
    public FileSeek SeekProc;

    [NativeName("FlushProc")]
    public FileFlushProc FlushProc;

    [NativeName("UserData")]
    public sbyte* UserData;
}
