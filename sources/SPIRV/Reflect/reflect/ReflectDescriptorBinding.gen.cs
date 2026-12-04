// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectDescriptorBinding")]
public unsafe partial struct ReflectDescriptorBinding
{
    [NativeName("spirv_id")]
    public uint SpirvId;

    [NativeName("name")]
    public sbyte* Name;

    [NativeName("binding")]
    public uint Binding;

    [NativeName("input_attachment_index")]
    public uint InputAttachmentIndex;

    [NativeName("set")]
    public uint Set;

    [NativeName("descriptor_type")]
    public ReflectDescriptorType DescriptorType;

    [NativeName("resource_type")]
    public ReflectResourceType ResourceType;

    [NativeName("image")]
    public ReflectImageTraits Image;

    [NativeName("block")]
    public ReflectBlockVariable Block;

    [NativeName("array")]
    public ReflectBindingArrayTraits Array;

    [NativeName("count")]
    public uint Count;

    [NativeName("accessed")]
    public uint Accessed;

    [NativeName("uav_counter_id")]
    public uint UavCounterId;

    [NativeName("uav_counter_binding")]
    public ReflectDescriptorBinding* UavCounterBinding;

    [NativeName("byte_address_buffer_offset_count")]
    public uint ByteAddressBufferOffsetCount;

    [NativeName("byte_address_buffer_offsets")]
    public uint* ByteAddressBufferOffsets;

    [NativeName("type_description")]
    public ReflectTypeDescription* TypeDescription;

    [NativeName("word_offset")]
    public ReflectDescriptorBindingWordOffset WordOffset;

    [NativeName("decoration_flags")]
    public uint DecorationFlags;

    [NativeName("user_type")]
    public ReflectUserType UserType;
}
