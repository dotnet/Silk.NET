// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_include_result")]
public unsafe partial struct IncludeResult
{
    [NativeName("source_name")]
    public sbyte* SourceName;

    [NativeName("source_name_length")]
    public nuint SourceNameLength;

    [NativeName("content")]
    public sbyte* Content;

    [NativeName("content_length")]
    public nuint ContentLength;

    [NativeName("user_data")]
    public void* UserData;
}
