// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvRayQueryCommittedIntersectionType_")]
public enum RayQueryCommittedIntersectionType : uint
{
    [NativeName("SpvRayQueryCommittedIntersectionTypeRayQueryCommittedIntersectionNoneKHR")]
    NoneKhr = 0,

    [NativeName("SpvRayQueryCommittedIntersectionTypeRayQueryCommittedIntersectionTriangleKHR")]
    TriangleKhr = 1,

    [NativeName("SpvRayQueryCommittedIntersectionTypeRayQueryCommittedIntersectionGeneratedKHR")]
    GeneratedKhr = 2,
}
