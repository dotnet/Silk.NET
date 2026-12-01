// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiTextureType")]
public enum TextureType : uint
{
    [NativeName("aiTextureType_NONE")]
    None = 0,

    [NativeName("aiTextureType_DIFFUSE")]
    Diffuse = 1,

    [NativeName("aiTextureType_SPECULAR")]
    Specular = 2,

    [NativeName("aiTextureType_AMBIENT")]
    Ambient = 3,

    [NativeName("aiTextureType_EMISSIVE")]
    Emissive = 4,

    [NativeName("aiTextureType_HEIGHT")]
    Height = 5,

    [NativeName("aiTextureType_NORMALS")]
    Normals = 6,

    [NativeName("aiTextureType_SHININESS")]
    Shininess = 7,

    [NativeName("aiTextureType_OPACITY")]
    Opacity = 8,

    [NativeName("aiTextureType_DISPLACEMENT")]
    Displacement = 9,

    [NativeName("aiTextureType_LIGHTMAP")]
    Lightmap = 10,

    [NativeName("aiTextureType_REFLECTION")]
    Reflection = 11,

    [NativeName("aiTextureType_BASE_COLOR")]
    BaseColor = 12,

    [NativeName("aiTextureType_NORMAL_CAMERA")]
    NormalCamera = 13,

    [NativeName("aiTextureType_EMISSION_COLOR")]
    EmissionColor = 14,

    [NativeName("aiTextureType_METALNESS")]
    Metalness = 15,

    [NativeName("aiTextureType_DIFFUSE_ROUGHNESS")]
    DiffuseRoughness = 16,

    [NativeName("aiTextureType_AMBIENT_OCCLUSION")]
    AmbientOcclusion = 17,

    [NativeName("aiTextureType_UNKNOWN")]
    Unknown = 18,

    [NativeName("aiTextureType_SHEEN")]
    Sheen = 19,

    [NativeName("aiTextureType_CLEARCOAT")]
    Clearcoat = 20,

    [NativeName("aiTextureType_TRANSMISSION")]
    Transmission = 21,

    [NativeName("aiTextureType_MAYA_BASE")]
    MayaBase = 22,

    [NativeName("aiTextureType_MAYA_SPECULAR")]
    MayaSpecular = 23,

    [NativeName("aiTextureType_MAYA_SPECULAR_COLOR")]
    MayaSpecularColor = 24,

    [NativeName("aiTextureType_MAYA_SPECULAR_ROUGHNESS")]
    MayaSpecularRoughness = 25,

    [NativeName("aiTextureType_ANISOTROPY")]
    Anisotropy = 26,

    [NativeName("aiTextureType_GLTF_METALLIC_ROUGHNESS")]
    GltfMetallicRoughness = 27,

    [NativeName("_aiTextureType_Force32Bit")]
    ITextureTypeForce32Bit = 2147483647,
}
