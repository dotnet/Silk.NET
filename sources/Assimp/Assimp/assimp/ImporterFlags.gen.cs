// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiImporterFlags")]
[Flags]
public enum ImporterFlags
{
    None = 0x0,

    [NativeName("aiImporterFlags_SupportTextFlavour")]
    SupportTextFlavour = 0x1,

    [NativeName("aiImporterFlags_SupportBinaryFlavour")]
    SupportBinaryFlavour = 0x2,

    [NativeName("aiImporterFlags_SupportCompressedFlavour")]
    SupportCompressedFlavour = 0x4,

    [NativeName("aiImporterFlags_LimitedSupport")]
    LimitedSupport = 0x8,

    [NativeName("aiImporterFlags_Experimental")]
    Experimental = 0x10,
}
