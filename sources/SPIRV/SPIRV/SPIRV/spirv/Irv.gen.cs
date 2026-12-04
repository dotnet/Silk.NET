// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

public static partial class Irv
{
    [NativeName("SpvMagicNumber")]
    public const uint MagicNumber = 0x07230203;

    [NativeName("SpvVersion")]
    public const uint Version = 0x00010600;

    [NativeName("SpvRevision")]
    public const uint Revision = 1;

    [NativeName("SpvOpCodeMask")]
    public const uint OpCodeMask = 0xffff;

    [NativeName("SpvWordCountShift")]
    public const uint WordCountShift = 16;

    [NativeName("SPV_VERSION")]
    public const int Version = 0x10600;

    [NativeName("SPV_REVISION")]
    public const int Revision = 1;
}
