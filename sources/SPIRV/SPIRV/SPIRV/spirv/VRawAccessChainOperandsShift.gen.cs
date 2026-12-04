// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvRawAccessChainOperandsShift_")]
public enum VRawAccessChainOperandsShift : uint
{
    [NativeName("SpvRawAccessChainOperandsRobustnessPerComponentNVShift")]
    RobustnessPerComponentNVShift = 0,

    [NativeName("SpvRawAccessChainOperandsRobustnessPerElementNVShift")]
    RobustnessPerElementNVShift = 1,

    [NativeName("SpvRawAccessChainOperandsMax")]
    Max = 2147483647,
}
