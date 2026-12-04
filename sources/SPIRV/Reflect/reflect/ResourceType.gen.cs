// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectResourceType")]
[Flags]
public enum ResourceType : uint
{
    [NativeName("SPV_REFLECT_RESOURCE_FLAG_UNDEFINED")]
    Undefined = 0x0,

    [NativeName("SPV_REFLECT_RESOURCE_FLAG_SAMPLER")]
    Sampler = 0x1,

    [NativeName("SPV_REFLECT_RESOURCE_FLAG_CBV")]
    Cbv = 0x2,

    [NativeName("SPV_REFLECT_RESOURCE_FLAG_SRV")]
    Srv = 0x4,

    [NativeName("SPV_REFLECT_RESOURCE_FLAG_UAV")]
    Uav = 0x8,
}
