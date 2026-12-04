// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvImageChannelDataType_")]
public enum VImageChannelDataType : uint
{
    [NativeName("SpvImageChannelDataTypeSnormInt8")]
    SnormInt8 = 0,

    [NativeName("SpvImageChannelDataTypeSnormInt16")]
    SnormInt16 = 1,

    [NativeName("SpvImageChannelDataTypeUnormInt8")]
    UnormInt8 = 2,

    [NativeName("SpvImageChannelDataTypeUnormInt16")]
    UnormInt16 = 3,

    [NativeName("SpvImageChannelDataTypeUnormShort565")]
    UnormShort565 = 4,

    [NativeName("SpvImageChannelDataTypeUnormShort555")]
    UnormShort555 = 5,

    [NativeName("SpvImageChannelDataTypeUnormInt101010")]
    UnormInt101010 = 6,

    [NativeName("SpvImageChannelDataTypeSignedInt8")]
    SignedInt8 = 7,

    [NativeName("SpvImageChannelDataTypeSignedInt16")]
    SignedInt16 = 8,

    [NativeName("SpvImageChannelDataTypeSignedInt32")]
    SignedInt32 = 9,

    [NativeName("SpvImageChannelDataTypeUnsignedInt8")]
    UnsignedInt8 = 10,

    [NativeName("SpvImageChannelDataTypeUnsignedInt16")]
    UnsignedInt16 = 11,

    [NativeName("SpvImageChannelDataTypeUnsignedInt32")]
    UnsignedInt32 = 12,

    [NativeName("SpvImageChannelDataTypeHalfFloat")]
    HalfFloat = 13,

    [NativeName("SpvImageChannelDataTypeFloat")]
    Float = 14,

    [NativeName("SpvImageChannelDataTypeUnormInt24")]
    UnormInt24 = 15,

    [NativeName("SpvImageChannelDataTypeUnormInt101010_2")]
    UnormInt101010x2 = 16,

    [NativeName("SpvImageChannelDataTypeUnormInt10X6EXT")]
    UnormInt10x6Ext = 17,

    [NativeName("SpvImageChannelDataTypeUnsignedIntRaw10EXT")]
    UnsignedIntRaw10Ext = 19,

    [NativeName("SpvImageChannelDataTypeUnsignedIntRaw12EXT")]
    UnsignedIntRaw12Ext = 20,

    [NativeName("SpvImageChannelDataTypeUnormInt2_101010EXT")]
    UnormInt2x101010Ext = 21,

    [NativeName("SpvImageChannelDataTypeUnsignedInt10X6EXT")]
    UnsignedInt10x6Ext = 22,

    [NativeName("SpvImageChannelDataTypeUnsignedInt12X4EXT")]
    UnsignedInt12x4Ext = 23,

    [NativeName("SpvImageChannelDataTypeUnsignedInt14X2EXT")]
    UnsignedInt14x2Ext = 24,

    [NativeName("SpvImageChannelDataTypeUnormInt12X4EXT")]
    UnormInt12x4Ext = 25,

    [NativeName("SpvImageChannelDataTypeUnormInt14X2EXT")]
    UnormInt14x2Ext = 26,

    [NativeName("SpvImageChannelDataTypeMax")]
    Max = 2147483647,
}
