// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_optimization_level")]
public enum OptimizationLevel : uint
{
    [NativeName("shaderc_optimization_level_zero")]
    Zero = 0,

    [NativeName("shaderc_optimization_level_size")]
    Size = 1,

    [NativeName("shaderc_optimization_level_performance")]
    Performance = 2,
}
