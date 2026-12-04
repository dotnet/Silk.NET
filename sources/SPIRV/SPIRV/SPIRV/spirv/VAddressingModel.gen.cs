// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvAddressingModel_")]
public enum VAddressingModel : uint
{
    [NativeName("SpvAddressingModelLogical")]
    Logical = 0,

    [NativeName("SpvAddressingModelPhysical32")]
    Physical32 = 1,

    [NativeName("SpvAddressingModelPhysical64")]
    Physical64 = 2,

    [NativeName("SpvAddressingModelPhysicalStorageBuffer64")]
    PhysicalStorageBuffer64 = 5348,

    [NativeName("SpvAddressingModelPhysicalStorageBuffer64EXT")]
    PhysicalStorageBuffer64Ext = 5348,

    [NativeName("SpvAddressingModelMax")]
    Max = 2147483647,
}
