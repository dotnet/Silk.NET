// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectTypeDescription")]
public unsafe partial struct ReflectTypeDescription
{
    [NativeName("id")]
    public uint Id;

    [NativeName("op")]
    public SpvOp_ Op;

    [NativeName("type_name")]
    public sbyte* TypeName;

    [NativeName("struct_member_name")]
    public sbyte* StructMemberName;

    [NativeName("storage_class")]
    public int StorageClass;

    [NativeName("type_flags")]
    public uint TypeFlags;

    [NativeName("decoration_flags")]
    public uint DecorationFlags;

    [NativeName("traits")]
    public Traits Traits;

    [NativeName("struct_type_description")]
    public ReflectTypeDescription* StructTypeDescription;

    [NativeName("copied")]
    public uint Copied;

    [NativeName("member_count")]
    public uint MemberCount;

    [NativeName("members")]
    public ReflectTypeDescription* Members;

    [NativeName("Traits")]
    public partial struct Traits
    {
        [NativeName("numeric")]
        public ReflectNumericTraits Numeric;

        [NativeName("image")]
        public ReflectImageTraits Image;

        [NativeName("array")]
        public ReflectArrayTraits Array;
    }
}
