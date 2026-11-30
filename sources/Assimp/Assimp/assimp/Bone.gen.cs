// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;
[NativeName("aiBone")]
public unsafe partial struct Bone
{
    [NativeName("mName")]
    public String MName;
    [NativeName("mNumWeights")]
    public uint MNumWeights;
    [NativeName("mArmature")]
    public Node* MArmature;
    [NativeName("mNode")]
    public Node* MNode;
    [NativeName("mWeights")]
    public VertexWeight* MWeights;
    [NativeName("mOffsetMatrix")]
    public aiMatrix4x4t<float> MOffsetMatrix;
    public Bone()
    {
        MName = new String();
        MNumWeights = 0;
        MArmature = null;
        MNode = null;
        MWeights = null;
        MOffsetMatrix = new aiMatrix4x4t();
    }

    public Bone(Bone* other)
    {
        MName = other->MName;
        this.MNumWeights = other->MNumWeights;
        MArmature = null;
        MNode = null;
        MWeights = null;
        MOffsetMatrix = other->MOffsetMatrix;
        CopyVertexWeights(other);
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(MWeights);
    }

    [NativeName("copyVertexWeights")]
    public void CopyVertexWeights(Bone* other)
    {
        if (other->MWeights == null || other->MNumWeights == 0)
        {
            MWeights = null;
            MNumWeights = 0;
            return;
        }

        MNumWeights = other->MNumWeights;
        if ((MWeights) != null)
        {
            cxx_delete(MWeights);
        }

        MWeights = cxx_new<VertexWeight>(sizeof(VertexWeight));
        = new VertexWeight()NativeMemory.Copy(other->MWeights, MWeights, MNumWeights * (uint)(sizeof(VertexWeight)));
    }

    [NativeName("op_Assign")]
    public Bone* OpAssign(Bone* other)
    {
        if (this == other)
        {
            return (Bone*)Unsafe.AsPointer(ref this);
        }

        MName.OpAssign(&other->MName);
        MNumWeights = other->MNumWeights;
        MOffsetMatrix = other->MOffsetMatrix;
        CopyVertexWeights(other);
        return (Bone*)Unsafe.AsPointer(ref this);
    }

    [NativeName("Equals")]
    public readonly bool Equals(Bone* rhs)
    {
        if (MName.NotEquals(&rhs->MName) || MNumWeights != rhs->MNumWeights)
        {
            return false;
        }

        for (nuint i = 0; i < MNumWeights; ++i)
        {
            if (MWeights[i].NotEquals(&rhs->MWeights[i]))
            {
                return false;
            }
        }

        return true;
    }
}