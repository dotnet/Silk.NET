// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("Internal")]
public unsafe partial struct ReflectShaderModuleInternal
{
    [NativeName("module_flags")]
    public uint ModuleFlags;

    [NativeName("spirv_size")]
    public nuint SpirvSize;

    [NativeName("spirv_code")]
    public uint* SpirvCode;

    [NativeName("spirv_word_count")]
    public uint SpirvWordCount;

    [NativeName("type_description_count")]
    public nuint TypeDescriptionCount;

    [NativeName("type_descriptions")]
    public TypeDescription* TypeDescriptions;
}
