// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiImporterDesc")]
public unsafe partial struct ImporterDesc
{
    [NativeName("mName")]
    public sbyte* MName;

    [NativeName("mAuthor")]
    public sbyte* MAuthor;

    [NativeName("mMaintainer")]
    public sbyte* MMaintainer;

    [NativeName("mComments")]
    public sbyte* MComments;

    [NativeName("mFlags")]
    public uint MFlags;

    [NativeName("mMinMajor")]
    public uint MMinMajor;

    [NativeName("mMinMinor")]
    public uint MMinMinor;

    [NativeName("mMaxMajor")]
    public uint MMaxMajor;

    [NativeName("mMaxMinor")]
    public uint MMaxMinor;

    [NativeName("mFileExtensions")]
    public sbyte* MFileExtensions;
}
