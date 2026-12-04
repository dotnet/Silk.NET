// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvScope_")]
public enum VScope : uint
{
    [NativeName("SpvScopeCrossDevice")]
    CrossDevice = 0,

    [NativeName("SpvScopeDevice")]
    Device = 1,

    [NativeName("SpvScopeWorkgroup")]
    Workgroup = 2,

    [NativeName("SpvScopeSubgroup")]
    Subgroup = 3,

    [NativeName("SpvScopeInvocation")]
    Invocation = 4,

    [NativeName("SpvScopeQueueFamily")]
    QueueFamily = 5,

    [NativeName("SpvScopeQueueFamilyKHR")]
    QueueFamilyKhr = 5,

    [NativeName("SpvScopeShaderCallKHR")]
    ShaderCallKhr = 6,

    [NativeName("SpvScopeMax")]
    Max = 2147483647,
}
