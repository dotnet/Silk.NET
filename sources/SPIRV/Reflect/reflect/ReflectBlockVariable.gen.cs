// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectBlockVariable")]
public unsafe partial struct ReflectBlockVariable
{
    [NativeName("spirv_id")]
    public uint SpirvId;

    [NativeName("name")]
    public sbyte* Name;

    [NativeName("offset")]
    public uint Offset;

    [NativeName("absolute_offset")]
    public uint AbsoluteOffset;

    [NativeName("size")]
    public uint Size;

    [NativeName("padded_size")]
    public uint PaddedSize;

    [NativeName("decoration_flags")]
    public uint DecorationFlags;

    [NativeName("numeric")]
    public ReflectNumericTraits Numeric;

    [NativeName("array")]
    public ReflectArrayTraits Array;

    [NativeName("flags")]
    public uint Flags;

    [NativeName("member_count")]
    public uint MemberCount;

    [NativeName("members")]
    public ReflectBlockVariable* Members;

    [NativeName("type_description")]
    public ReflectTypeDescription* TypeDescription;

    [NativeName("word_offset")]
    public ReflectBlockVariableWordOffset WordOffset;
}
