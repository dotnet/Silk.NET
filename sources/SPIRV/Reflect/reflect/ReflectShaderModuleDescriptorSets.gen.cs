// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("_descriptor_sets_e__FixedBuffer")]
[InlineArray(64)]
public partial struct ReflectShaderModuleDescriptorSets
{
    [NativeName("e0")]
    public ReflectDescriptorSet E0;
}
