// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_include_type")]
public enum IncludeType : uint
{
    [NativeName("shaderc_include_type_relative")]
    Relative = 0,

    [NativeName("shaderc_include_type_standard")]
    Standard = 1,
}
