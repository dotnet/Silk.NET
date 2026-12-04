// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_reflected_builtin_resource")]
public partial struct CReflectedBuiltinResource
{
    [NativeName("builtin")]
    public SpvBuiltIn_ Builtin;

    [NativeName("value_type_id")]
    public uint ValueTypeId;

    [NativeName("resource")]
    public CReflectedResource Resource;
}
