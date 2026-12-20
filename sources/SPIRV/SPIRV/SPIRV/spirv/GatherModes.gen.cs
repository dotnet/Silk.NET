// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvGatherModes_")]
public enum GatherModes
{
    [NativeName("SpvGatherModesGather4x1QCOM")]
    Gather4x1QCOM = 0,

    [NativeName("SpvGatherModesGatherDQCOM")]
    GatherDQCOM = 1,

    [NativeName("SpvGatherModesGatherH2QCOM")]
    GatherH2QCOM = 2,

    [NativeName("SpvGatherModesGatherV2QCOM")]
    GatherV2QCOM = 3,
}
