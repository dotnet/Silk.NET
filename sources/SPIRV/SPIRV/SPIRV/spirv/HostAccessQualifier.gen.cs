// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvHostAccessQualifier_")]
public enum HostAccessQualifier
{
    [NativeName("SpvHostAccessQualifierNoneINTEL")]
    NoneINTEL = 0,

    [NativeName("SpvHostAccessQualifierReadINTEL")]
    ReadINTEL = 1,

    [NativeName("SpvHostAccessQualifierWriteINTEL")]
    WriteINTEL = 2,

    [NativeName("SpvHostAccessQualifierReadWriteINTEL")]
    ReadWriteINTEL = 3,
}
