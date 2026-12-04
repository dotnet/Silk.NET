// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_parsed_header_t")]
public partial struct ParsedHeaderT
{
    [NativeName("magic")]
    public uint Magic;

    [NativeName("version")]
    public uint Version;

    [NativeName("generator")]
    public uint Generator;

    [NativeName("bound")]
    public uint Bound;

    [NativeName("reserved")]
    public uint Reserved;
}
