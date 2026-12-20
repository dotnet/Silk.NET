// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectEntryPointResourceHeapAccess")]
public unsafe partial struct EntryPointResourceHeapAccess
{
    [NativeName("heap_name")]
    public sbyte* HeapName;

    [NativeName("runtime_array_type_id")]
    public uint RuntimeArrayTypeId;

    [NativeName("stride")]
    public uint Stride;

    [NativeName("descriptor_type")]
    public DescriptorType DescriptorType;

    [NativeName("type_description")]
    public TypeDescription* TypeDescription;
}
