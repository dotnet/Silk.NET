// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_source_language")]
public enum SourceLanguage : uint
{
    [NativeName("shaderc_source_language_glsl")]
    Glsl = 0,

    [NativeName("shaderc_source_language_hlsl")]
    Hlsl = 1,
}
