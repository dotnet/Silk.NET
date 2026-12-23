// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_profile")]
public enum Profile : uint
{
    [NativeName("shaderc_profile_none")]
    None = 0,

    [NativeName("shaderc_profile_core")]
    Core = 1,

    [NativeName("shaderc_profile_compatibility")]
    Compatibility = 2,

    [NativeName("shaderc_profile_es")]
    Es = 3,
}
