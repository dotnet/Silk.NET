// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectInterfaceVariable")]
public unsafe partial struct InterfaceVariable
{
    [NativeName("spirv_id")]
    public uint SpirvId;

    [NativeName("name")]
    public sbyte* Name;

    [NativeName("location")]
    public uint Location;

    [NativeName("component")]
    public uint Component;

    [NativeName("storage_class")]
    public Silk.NET.SPIRV.StorageClass StorageClass;

    [NativeName("semantic")]
    public sbyte* Semantic;

    [NativeName("decoration_flags")]
    public uint DecorationFlags;

    [NativeName("built_in")]
    public int BuiltIn;

    [NativeName("numeric")]
    public NumericTraits Numeric;

    [NativeName("array")]
    public ArrayTraits Array;

    [NativeName("member_count")]
    public uint MemberCount;

    [NativeName("members")]
    public InterfaceVariable* Members;

    [NativeName("format")]
    public Format Format;

    [NativeName("type_description")]
    public TypeDescription* TypeDescription;

    [NativeName("word_offset")]
    public InterfaceVariableWordOffset WordOffset;
}
