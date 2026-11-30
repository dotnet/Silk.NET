// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;
[NativeName("aiMetadata")]
public unsafe partial struct Metadata
{
    [NativeName("mNumProperties")]
    public uint MNumProperties;
    [NativeName("mKeys")]
    public String* MKeys;
    [NativeName("mValues")]
    public MetadataEntry* MValues;
    public Metadata()
    {
        MNumProperties = 0;
        MKeys = null;
        MValues = null;
    }

    public Metadata(Metadata* rhs)
    {
        this.MNumProperties = rhs->MNumProperties;
        MKeys = null;
        MValues = null;
        MKeys = cxx_new<String>(sizeof(String));
        = new String()for (nuint i = 0; i < unchecked((nuint)(MNumProperties)); ++i)
        {
            MKeys[i].OpAssign(&rhs->MKeys[i]);
        }

        MValues = cxx_new<MetadataEntry>(sizeof(MetadataEntry));
        = new MetadataEntry()for (nuint i = 0; i < unchecked((nuint)(MNumProperties)); ++i)
        {
            MValues[i].MType = rhs->MValues[i].MType;
            switch (rhs->MValues[i].MType)
            {
                case MetadataType.Bool:
                {
                    MValues[i].MData = cxx_new<bool>(sizeof(bool));
                }

                    NativeMemory.Copy(rhs->MValues[i].MData, MValues[i].MData, (uint)(sizeof(bool)));
                    break;
                case MetadataType.Int32:
                {
                    int v;
                    NativeMemory.Copy(rhs->MValues[i].MData, &v, (uint)(sizeof(int)));
                    MValues[i].MData = cxx_new<int>(sizeof(int));
                }

                    break;
                case MetadataType.Uint64:
                {
                    ulong v;
                    NativeMemory.Copy(rhs->MValues[i].MData, &v, (uint)(sizeof(ulong)));
                    MValues[i].MData = cxx_new<ulong>(sizeof(ulong));
                }

                    break;
                case MetadataType.Float:
                {
                    float v;
                    NativeMemory.Copy(rhs->MValues[i].MData, &v, (uint)(sizeof(float)));
                    MValues[i].MData = cxx_new<float>(sizeof(float));
                }

                    break;
                case MetadataType.Double:
                {
                    double v;
                    NativeMemory.Copy(rhs->MValues[i].MData, &v, (uint)(sizeof(double)));
                    MValues[i].MData = cxx_new<double>(sizeof(double));
                }

                    break;
                case MetadataType.Aistring:
                {
                    String v = new String();
                    _ = rhs->Get(unchecked((uint)(i)), &v);
                    MValues[i].MData = cxx_new<String>(sizeof(String));
                    = v
                }

                    break;
                case MetadataType.Aivector3D:
                {
                    aiVector3t<float> v = new aiVector3t();
                    _ = rhs->Get(unchecked((uint)(i)), &v);
                    MValues[i].MData = cxx_new<aiVector3t<float>>(sizeof(aiVector3t<float>));
                    = v
                }

                    break;
                case MetadataType.Aimetadata:
                {
                    Metadata v = new Metadata();
                    _ = rhs->Get(unchecked((uint)(i)), &v);
                    MValues[i].MData = cxx_new<Metadata>(sizeof(Metadata));
                    = v
                }

                    break;
                case MetadataType.Int64:
                {
                    long v;
                    NativeMemory.Copy(rhs->MValues[i].MData, &v, (uint)(sizeof(long)));
                    MValues[i].MData = cxx_new<long>(sizeof(long));
                }

                    break;
                case MetadataType.Uint32:
                {
                    uint v;
                    NativeMemory.Copy(rhs->MValues[i].MData, &v, (uint)(sizeof(uint)));
                    MValues[i].MData = cxx_new<uint>(sizeof(uint));
                }

                    break;
                case MetadataType.Force32Bit:
                default:
                {
                    break;
                }
            }
        }
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(MKeys);
        MKeys = null;
        if ((MValues) != null)
        {
            for (uint i = 0; i < MNumProperties; ++i)
            {
                void* data = MValues[i].MData;
                switch (MValues[i].MType)
                {
                    case MetadataType.Bool:
                    {
                        cxx_delete(unchecked((bool*)(data)));
                    }

                        break;
                    case MetadataType.Int32:
                    {
                        cxx_delete(unchecked((int*)(data)));
                    }

                        break;
                    case MetadataType.Uint64:
                    {
                        cxx_delete(unchecked((ulong*)(data)));
                    }

                        break;
                    case MetadataType.Float:
                    {
                        cxx_delete(unchecked((float*)(data)));
                    }

                        break;
                    case MetadataType.Double:
                    {
                        cxx_delete(unchecked((double*)(data)));
                    }

                        break;
                    case MetadataType.Aistring:
                    {
                        cxx_delete(unchecked((String*)(data)));
                    }

                        break;
                    case MetadataType.Aivector3D:
                    {
                        cxx_delete(unchecked((aiVector3t<float>*)(data)));
                    }

                        break;
                    case MetadataType.Aimetadata:
                    {
                        cxx_delete(unchecked((Metadata*)(data)));
                    }

                        break;
                    case MetadataType.Int64:
                    {
                        cxx_delete(unchecked((long*)(data)));
                    }

                        break;
                    case MetadataType.Uint32:
                    {
                        cxx_delete(unchecked((uint*)(data)));
                    }

                        break;
                    case MetadataType.Force32Bit:
                    default:
                    {
                        break;
                    }
                }
            }

            cxx_delete(MValues);
            MValues = null;
        }
    }

    [NativeName("op_Assign")]
    public Metadata* OpAssign(Metadata rhs)
    {
        ;
        valuevalueswap(&MNumProperties, &rhs.MNumProperties);
        valuevalueswap(MKeys, rhs.MKeys);
        valuevalueswap(MValues, rhs.MValues);
        return (Metadata*)Unsafe.AsPointer(ref this);
    }

    [NativeName("Alloc")]
    public static Metadata* Alloc(uint numProperties)
    {
        if (0 == numProperties)
        {
            return null;
        }

        Metadata* data = cxx_new<Metadata>(sizeof(Metadata));
        = new Metadata()data->MNumProperties = numProperties;
        data->MKeys = cxx_new<String>(sizeof(String));
        = new String()data->MValues = cxx_new<MetadataEntry>(sizeof(MetadataEntry));
        = new MetadataEntry()return data;
    }

    [NativeName("Dealloc")]
    public static void Dealloc(Metadata* metadata)
    {
        cxx_delete(metadata);
    }

    [NativeName("Get")]
    public readonly bool Get(nuint index, String** key, MetadataEntry** entry)
    {
        if (index >= MNumProperties)
        {
            return false;
        }

        key = &MKeys[index];
        entry = &MValues[index];
        return true;
    }

    [NativeName("HasKey")]
    public readonly bool HasKey(sbyte* key)
    {
        if (null == key)
        {
            return false;
        }

        for (uint i = 0; i < MNumProperties; ++i)
        {
            if (0 == strncmp(MKeys[i].CStr(), key, MKeys[i].Length))
            {
                return true;
            }
        }

        return false;
    }
}