// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiMaterial")]
public unsafe partial struct Material
{
    [NativeName("mProperties")]
    public MaterialProperty** MProperties;

    [NativeName("mNumProperties")]
    public uint MNumProperties;

    [NativeName("mNumAllocated")]
    public uint MNumAllocated;

    [DllImport("assimp", EntryPoint = "_ZN10aiMaterialC1Ev", ExactSpelling = true)]
    public static extern aiMaterial(Material* pThis);

    [NativeName("Dispose")]
    [DllImport("assimp", EntryPoint = "_ZN10aiMaterialD1Ev", ExactSpelling = true)]
    public static extern void Dispose(Material* pThis);

    [NativeName("GetName")]
    [DllImport("assimp", EntryPoint = "_ZNK10aiMaterial7GetNameEv", ExactSpelling = true)]
    public static extern readonly String GetName(Material* pThis);

    [NativeName("AddBinaryProperty")]
    [DllImport(
        "assimp",
        EntryPoint = "_ZN10aiMaterial17AddBinaryPropertyEPKvjPKcjj18aiPropertyTypeInfo",
        ExactSpelling = true
    )]
    public static extern Return AddBinaryProperty(
        Material* pThis,
        void* pInput,
        uint pSizeInBytes,
        sbyte* pKey,
        uint type,
        uint index,
        PropertyTypeInfo pType
    );

    [NativeName("AddProperty")]
    [DllImport(
        "assimp",
        EntryPoint = "_ZN10aiMaterial11AddPropertyEPK8aiStringPKcjj",
        ExactSpelling = true
    )]
    public static extern Return AddProperty(
        Material* pThis,
        String* pInput,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    );

    [NativeName("RemoveProperty")]
    [DllImport(
        "assimp",
        EntryPoint = "_ZN10aiMaterial14RemovePropertyEPKcjj",
        ExactSpelling = true
    )]
    public static extern Return RemoveProperty(
        Material* pThis,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    );

    [NativeName("Clear")]
    [DllImport("assimp", EntryPoint = "_ZN10aiMaterial5ClearEv", ExactSpelling = true)]
    public static extern void Clear(Material* pThis);

    [NativeName("CopyPropertyList")]
    [DllImport(
        "assimp",
        EntryPoint = "_ZN10aiMaterial16CopyPropertyListEPS_PKS_",
        ExactSpelling = true
    )]
    public static extern void CopyPropertyList(Material* pcDest, Material* pcSrc);
}
