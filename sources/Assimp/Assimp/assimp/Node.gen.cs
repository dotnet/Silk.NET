// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiNode")]
public unsafe partial struct Node
{
    [NativeName("mName")]
    public String MName;

    [NativeName("mTransformation")]
    public aiMatrix4x4t<float> MTransformation;

    [NativeName("mParent")]
    public Node* MParent;

    [NativeName("mNumChildren")]
    public uint MNumChildren;

    [NativeName("mChildren")]
    public Node** MChildren;

    [NativeName("mNumMeshes")]
    public uint MNumMeshes;

    [NativeName("mMeshes")]
    public uint* MMeshes;

    [NativeName("mMetaData")]
    public Metadata* MMetaData;

    [DllImport("assimp", EntryPoint = "_ZN6aiNodeC1Ev", ExactSpelling = true)]
    public static extern aiNode(Node* pThis);

    [DllImport(
        "assimp",
        EntryPoint = "_ZN6aiNodeC1ERKNSt7__cxx1112basic_stringIcSt11char_traitsIcESaIcEEE",
        ExactSpelling = true
    )]
    public static extern aiNode(Node* pThis, basic_string<sbyte>* name);

    [NativeName("Dispose")]
    [DllImport("assimp", EntryPoint = "_ZN6aiNodeD1Ev", ExactSpelling = true)]
    public static extern void Dispose(Node* pThis);

    [NativeName("FindNode")]
    public readonly Node* FindNode(String* name)
    {
        return FindNode(&name->Data);
    }

    [NativeName("FindNode")]
    [DllImport("assimp", EntryPoint = "_ZNK6aiNode8FindNodeEPKc", ExactSpelling = true)]
    public static extern readonly Node* FindNode(Node* pThis, sbyte* name);

    [NativeName("findBoneNode")]
    public readonly Node* FindBoneNode(Bone* bone)
    {
        if (bone == null)
        {
            return null;
        }
        if (MName.Equals(&bone->MName))
        {
            return this;
        }
        for (uint i = 0; i < MNumChildren; ++i)
        {
            Node* aChild = MChildren[i];
            if (aChild == null)
            {
                continue;
            }
            Node* foundFromChild = null;
            foundFromChild = aChild->FindBoneNode(bone);
            if ((foundFromChild) != null)
            {
                return foundFromChild;
            }
        }
        return null;
    }

    [NativeName("addChildren")]
    [DllImport("assimp", EntryPoint = "_ZN6aiNode11addChildrenEjPPS_", ExactSpelling = true)]
    public static extern void AddChildren(Node* pThis, uint numChildren, Node** children);
}
