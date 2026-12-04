// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectUserType")]
public enum ReflectUserType : uint
{
    [NativeName("SPV_REFLECT_USER_TYPE_INVALID")]
    Invalid = 0,

    [NativeName("SPV_REFLECT_USER_TYPE_CBUFFER")]
    Cbuffer = 1,

    [NativeName("SPV_REFLECT_USER_TYPE_TBUFFER")]
    Tbuffer = 2,

    [NativeName("SPV_REFLECT_USER_TYPE_APPEND_STRUCTURED_BUFFER")]
    AppendStructuredBuffer = 3,

    [NativeName("SPV_REFLECT_USER_TYPE_BUFFER")]
    Buffer = 4,

    [NativeName("SPV_REFLECT_USER_TYPE_BYTE_ADDRESS_BUFFER")]
    ByteAddressBuffer = 5,

    [NativeName("SPV_REFLECT_USER_TYPE_CONSTANT_BUFFER")]
    ConstantBuffer = 6,

    [NativeName("SPV_REFLECT_USER_TYPE_CONSUME_STRUCTURED_BUFFER")]
    ConsumeStructuredBuffer = 7,

    [NativeName("SPV_REFLECT_USER_TYPE_INPUT_PATCH")]
    InputPatch = 8,

    [NativeName("SPV_REFLECT_USER_TYPE_OUTPUT_PATCH")]
    OutputPatch = 9,

    [NativeName("SPV_REFLECT_USER_TYPE_RASTERIZER_ORDERED_BUFFER")]
    RasterizerOrderedBuffer = 10,

    [NativeName("SPV_REFLECT_USER_TYPE_RASTERIZER_ORDERED_BYTE_ADDRESS_BUFFER")]
    RasterizerOrderedByteAddressBuffer = 11,

    [NativeName("SPV_REFLECT_USER_TYPE_RASTERIZER_ORDERED_STRUCTURED_BUFFER")]
    RasterizerOrderedStructuredBuffer = 12,

    [NativeName("SPV_REFLECT_USER_TYPE_RASTERIZER_ORDERED_TEXTURE_1D")]
    RasterizerOrderedTexture1D = 13,

    [NativeName("SPV_REFLECT_USER_TYPE_RASTERIZER_ORDERED_TEXTURE_1D_ARRAY")]
    RasterizerOrderedTexture1DArray = 14,

    [NativeName("SPV_REFLECT_USER_TYPE_RASTERIZER_ORDERED_TEXTURE_2D")]
    RasterizerOrderedTexture2D = 15,

    [NativeName("SPV_REFLECT_USER_TYPE_RASTERIZER_ORDERED_TEXTURE_2D_ARRAY")]
    RasterizerOrderedTexture2DArray = 16,

    [NativeName("SPV_REFLECT_USER_TYPE_RASTERIZER_ORDERED_TEXTURE_3D")]
    RasterizerOrderedTexture3D = 17,

    [NativeName("SPV_REFLECT_USER_TYPE_RAYTRACING_ACCELERATION_STRUCTURE")]
    RaytracingAccelerationStructure = 18,

    [NativeName("SPV_REFLECT_USER_TYPE_RW_BUFFER")]
    RwBuffer = 19,

    [NativeName("SPV_REFLECT_USER_TYPE_RW_BYTE_ADDRESS_BUFFER")]
    RwByteAddressBuffer = 20,

    [NativeName("SPV_REFLECT_USER_TYPE_RW_STRUCTURED_BUFFER")]
    RwStructuredBuffer = 21,

    [NativeName("SPV_REFLECT_USER_TYPE_RW_TEXTURE_1D")]
    RwTexture1D = 22,

    [NativeName("SPV_REFLECT_USER_TYPE_RW_TEXTURE_1D_ARRAY")]
    RwTexture1DArray = 23,

    [NativeName("SPV_REFLECT_USER_TYPE_RW_TEXTURE_2D")]
    RwTexture2D = 24,

    [NativeName("SPV_REFLECT_USER_TYPE_RW_TEXTURE_2D_ARRAY")]
    RwTexture2DArray = 25,

    [NativeName("SPV_REFLECT_USER_TYPE_RW_TEXTURE_3D")]
    RwTexture3D = 26,

    [NativeName("SPV_REFLECT_USER_TYPE_STRUCTURED_BUFFER")]
    StructuredBuffer = 27,

    [NativeName("SPV_REFLECT_USER_TYPE_SUBPASS_INPUT")]
    SubpassInput = 28,

    [NativeName("SPV_REFLECT_USER_TYPE_SUBPASS_INPUT_MS")]
    SubpassInputMs = 29,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_1D")]
    Texture1D = 30,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_1D_ARRAY")]
    Texture1DArray = 31,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_2D")]
    Texture2D = 32,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_2D_ARRAY")]
    Texture2DArray = 33,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_2DMS")]
    Texture2Dms = 34,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_2DMS_ARRAY")]
    Texture2DmsArray = 35,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_3D")]
    Texture3D = 36,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_BUFFER")]
    TextureBuffer = 37,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_CUBE")]
    TextureCube = 38,

    [NativeName("SPV_REFLECT_USER_TYPE_TEXTURE_CUBE_ARRAY")]
    TextureCubeArray = 39,
}
