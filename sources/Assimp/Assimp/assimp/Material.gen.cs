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

    [DllImport("assimp", EntryPoint = "??0aiMaterial@@QEAA@XZ", ExactSpelling = true)]
    public static extern aiMaterial(Material* pThis);

    [NativeName("Dispose")]
    [DllImport("assimp", EntryPoint = "??_DaiMaterial@@QEAAXXZ", ExactSpelling = true)]
    public static extern void Dispose(Material* pThis);

    [NativeName("GetName")]
    [DllImport(
        "assimp",
        EntryPoint = "?GetName@aiMaterial@@QEBA?AUaiString@@XZ",
        ExactSpelling = true
    )]
    public static extern readonly String GetName(Material* pThis);

    [NativeName("Get")]
    public readonly Return Get(sbyte* pKey, uint type, uint idx, int* pOut, uint* pMax)
    {
        return aiGetMaterialIntegerArray(
            (Material*)Unsafe.AsPointer(in this),
            pKey,
            type,
            idx,
            pOut,
            pMax
        );
    }

    [NativeName("Get")]
    public readonly Return Get(sbyte* pKey, uint type, uint idx, float* pOut, uint* pMax)
    {
        return aiGetMaterialFloatArray(
            (Material*)Unsafe.AsPointer(in this),
            pKey,
            type,
            idx,
            pOut,
            pMax
        );
    }

    [NativeName("Get")]
    public readonly Return Get(sbyte* pKey, uint type, uint idx, int* pOut)
    {
        return aiGetMaterialInteger((Material*)Unsafe.AsPointer(in this), pKey, type, idx, pOut);
    }

    [NativeName("Get")]
    public readonly Return Get(sbyte* pKey, uint type, uint idx, float* pOut)
    {
        return aiGetMaterialFloat((Material*)Unsafe.AsPointer(in this), pKey, type, idx, pOut);
    }

    [NativeName("Get")]
    public readonly Return Get(sbyte* pKey, uint type, uint idx, String* pOut)
    {
        return aiGetMaterialString((Material*)Unsafe.AsPointer(in this), pKey, type, idx, pOut);
    }

    [NativeName("Get")]
    public readonly Return Get(sbyte* pKey, uint type, uint idx, Color3D* pOut)
    {
        aiColor4t<float> c = new aiColor4t();
        Return ret = aiGetMaterialColor((Material*)Unsafe.AsPointer(in this), pKey, type, idx, &c);
        if (ret == Return.ReturnSuccess)
        {
            pOut.op_Assign(&new Color3D(c.r, c.g, c.b));
        }
        return ret;
    }

    [NativeName("Get")]
    public readonly Return Get(sbyte* pKey, uint type, uint idx, aiColor4t<float>* pOut)
    {
        return aiGetMaterialColor((Material*)Unsafe.AsPointer(in this), pKey, type, idx, pOut);
    }

    [NativeName("Get")]
    public readonly Return Get(sbyte* pKey, uint type, uint idx, UVTransform* pOut)
    {
        return aiGetMaterialUVTransform(
            (Material*)Unsafe.AsPointer(in this),
            pKey,
            type,
            idx,
            pOut
        );
    }

    [NativeName("GetTextureCount")]
    public readonly uint GetTextureCount(TextureType type)
    {
        return aiGetMaterialTextureCount((Material*)Unsafe.AsPointer(in this), type);
    }

    [NativeName("GetTexture")]
    public readonly Return GetTexture(
        TextureType type,
        uint index,
        String* path,
        TextureMapping* mapping = null,
        uint* uvindex = null,
        float* blend = null,
        TextureOp* op = null,
        TextureMapMode* mapmode = null
    )
    {
        return aiGetMaterialTexture(
            (Material*)Unsafe.AsPointer(in this),
            type,
            index,
            path,
            mapping,
            uvindex,
            blend,
            op,
            mapmode
        );
    }

    [NativeName("AddBinaryProperty")]
    [DllImport(
        "assimp",
        EntryPoint = "?AddBinaryProperty@aiMaterial@@QEAA?AW4aiReturn@@PEBXIPEBDIIW4aiPropertyTypeInfo@@@Z",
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
        EntryPoint = "?AddProperty@aiMaterial@@QEAA?AW4aiReturn@@PEBUaiString@@PEBDII@Z",
        ExactSpelling = true
    )]
    public static extern Return AddProperty(
        Material* pThis,
        String* pInput,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    );

    [NativeName("AddProperty")]
    public Return AddProperty(
        aiVector3t<float>* pInput,
        uint pNumValues,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    )
    {
        return AddBinaryProperty(
            unchecked((void*)(pInput)),
            pNumValues * unchecked((uint)(sizeof(aiVector3t<float>))),
            pKey,
            type,
            index,
            ai_real_to_property_type_info(pInput->x)
        );
    }

    [NativeName("AddProperty")]
    public Return AddProperty(
        Color3D* pInput,
        uint pNumValues,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    )
    {
        return AddBinaryProperty(
            unchecked((void*)(pInput)),
            pNumValues * unchecked((uint)(sizeof(Color3D))),
            pKey,
            type,
            index,
            ai_real_to_property_type_info(pInput->B)
        );
    }

    [NativeName("AddProperty")]
    public Return AddProperty(
        aiColor4t<float>* pInput,
        uint pNumValues,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    )
    {
        return AddBinaryProperty(
            unchecked((void*)(pInput)),
            pNumValues * unchecked((uint)(sizeof(aiColor4t<float>))),
            pKey,
            type,
            index,
            ai_real_to_property_type_info(pInput->a)
        );
    }

    [NativeName("AddProperty")]
    public Return AddProperty(
        int* pInput,
        uint pNumValues,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    )
    {
        return AddBinaryProperty(
            unchecked((void*)(pInput)),
            pNumValues * unchecked((uint)(sizeof(int))),
            pKey,
            type,
            index,
            PropertyTypeInfo.Integer
        );
    }

    [NativeName("AddProperty")]
    public Return AddProperty(
        float* pInput,
        uint pNumValues,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    )
    {
        return AddBinaryProperty(
            unchecked((void*)(pInput)),
            pNumValues * unchecked((uint)(sizeof(float))),
            pKey,
            type,
            index,
            PropertyTypeInfo.Float
        );
    }

    [NativeName("AddProperty")]
    public Return AddProperty(
        double* pInput,
        uint pNumValues,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    )
    {
        return AddBinaryProperty(
            unchecked((void*)(pInput)),
            pNumValues * unchecked((uint)(sizeof(double))),
            pKey,
            type,
            index,
            PropertyTypeInfo.Double
        );
    }

    [NativeName("AddProperty")]
    public Return AddProperty(
        UVTransform* pInput,
        uint pNumValues,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    )
    {
        return AddBinaryProperty(
            unchecked((void*)(pInput)),
            pNumValues * unchecked((uint)(sizeof(UVTransform))),
            pKey,
            type,
            index,
            ai_real_to_property_type_info(pInput->MRotation)
        );
    }

    [NativeName("RemoveProperty")]
    [DllImport(
        "assimp",
        EntryPoint = "?RemoveProperty@aiMaterial@@QEAA?AW4aiReturn@@PEBDII@Z",
        ExactSpelling = true
    )]
    public static extern Return RemoveProperty(
        Material* pThis,
        sbyte* pKey,
        uint type = 0,
        uint index = 0
    );

    [NativeName("Clear")]
    [DllImport("assimp", EntryPoint = "?Clear@aiMaterial@@QEAAXXZ", ExactSpelling = true)]
    public static extern void Clear(Material* pThis);

    [NativeName("CopyPropertyList")]
    [DllImport(
        "assimp",
        EntryPoint = "?CopyPropertyList@aiMaterial@@SAXPEAU1@PEBU1@@Z",
        ExactSpelling = true
    )]
    public static extern void CopyPropertyList(Material* pcDest, Material* pcSrc);
}
