// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.Assimp;

public unsafe partial class Assimp : IAssimp, IAssimp.Static
{
    public partial class DllImport : IAssimp.Static
    {
        [NativeName("aiApplyPostProcessing")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiApplyPostProcessing")]
        public static extern Scene* ApplyPostProcessing(Scene* pScene, uint pFlags);

        [NativeName("aiApplyPostProcessing")]
        [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ApplyPostProcessing(Ref<Scene> pScene, uint pFlags)
        {
            fixed (Scene* __dsl_pScene = pScene)
            {
                return (Scene*)ApplyPostProcessing(__dsl_pScene, pFlags);
            }
        }

        [NativeName("aiAttachLogStream")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiAttachLogStream")]
        public static extern void AttachLogStream(LogStream* stream);

        [NativeName("aiAttachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void AttachLogStream(Ref<LogStream> stream)
        {
            fixed (LogStream* __dsl_stream = stream)
            {
                AttachLogStream(__dsl_stream);
            }
        }

        [NativeName("aiCopyScene")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiCopyScene")]
        public static extern void CopyScene(Scene* pIn, Scene** pOut);

        [NativeName("aiCopyScene")]
        [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CopyScene(Ref<Scene> pIn, Ref2D<Scene> pOut)
        {
            fixed (Scene** __dsl_pOut = pOut)
            fixed (Scene* __dsl_pIn = pIn)
            {
                CopyScene(__dsl_pIn, __dsl_pOut);
            }
        }

        [NativeName("aiCreatePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<PropertyStore> CreatePropertyStore() =>
            (PropertyStore*)CreatePropertyStoreRaw();

        [NativeName("aiCreatePropertyStore")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiCreatePropertyStore")]
        public static extern PropertyStore* CreatePropertyStoreRaw();

        [NativeName("aiCreateQuaternionFromMatrix")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiCreateQuaternionFromMatrix")]
        public static extern void CreateQuaternionFromMatrix(
            AssimpQuaternion* quat,
            Silk.NET.Maths.Matrix3X3<float>* mat
        );

        [NativeName("aiCreateQuaternionFromMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CreateQuaternionFromMatrix(
            Ref<AssimpQuaternion> quat,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            fixed (AssimpQuaternion* __dsl_quat = quat)
            {
                CreateQuaternionFromMatrix(__dsl_quat, __dsl_mat);
            }
        }

        [NativeName("aiDecomposeMatrix")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiDecomposeMatrix")]
        public static extern void DecomposeMatrix(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        );

        [NativeName("aiDecomposeMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DecomposeMatrix(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (AssimpQuaternion* __dsl_rotation = rotation)
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                DecomposeMatrix(__dsl_mat, __dsl_scaling, __dsl_rotation, __dsl_position);
            }
        }

        [NativeName("aiDetachAllLogStreams")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiDetachAllLogStreams")]
        public static extern void DetachAllLogStreams();

        [NativeName("aiDetachLogStream")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiDetachLogStream")]
        public static extern Return DetachLogStream(LogStream* stream);

        [NativeName("aiDetachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return DetachLogStream(Ref<LogStream> stream)
        {
            fixed (LogStream* __dsl_stream = stream)
            {
                return (Return)DetachLogStream(__dsl_stream);
            }
        }

        [NativeName("aiEnableVerboseLogging")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiEnableVerboseLogging")]
        public static extern void EnableVerboseLogging(int d);

        [NativeName("aiExportScene")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiExportScene")]
        public static extern Return ExportScene(
            Scene* pScene,
            sbyte* pFormatId,
            sbyte* pFileName,
            uint pPreprocessing
        );

        [NativeName("aiExportScene")]
        [NativeFunction("assimp", EntryPoint = "aiExportScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return ExportScene(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            Ref<sbyte> pFileName,
            uint pPreprocessing
        )
        {
            fixed (sbyte* __dsl_pFileName = pFileName)
            fixed (sbyte* __dsl_pFormatId = pFormatId)
            fixed (Scene* __dsl_pScene = pScene)
            {
                return (Return)ExportScene(
                    __dsl_pScene,
                    __dsl_pFormatId,
                    __dsl_pFileName,
                    pPreprocessing
                );
            }
        }

        [NativeName("aiExportSceneEx")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiExportSceneEx")]
        public static extern Return ExportSceneEx(
            Scene* pScene,
            sbyte* pFormatId,
            sbyte* pFileName,
            FileIO* pIO,
            uint pPreprocessing
        );

        [NativeName("aiExportSceneEx")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return ExportSceneEx(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            Ref<sbyte> pFileName,
            Ref<FileIO> pIO,
            uint pPreprocessing
        )
        {
            fixed (FileIO* __dsl_pIO = pIO)
            fixed (sbyte* __dsl_pFileName = pFileName)
            fixed (sbyte* __dsl_pFormatId = pFormatId)
            fixed (Scene* __dsl_pScene = pScene)
            {
                return (Return)ExportSceneEx(
                    __dsl_pScene,
                    __dsl_pFormatId,
                    __dsl_pFileName,
                    __dsl_pIO,
                    pPreprocessing
                );
            }
        }

        [NativeName("aiExportSceneToBlob")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiExportSceneToBlob")]
        public static extern ExportDataBlob* ExportSceneToBlob(
            Scene* pScene,
            sbyte* pFormatId,
            uint pPreprocessing
        );

        [NativeName("aiExportSceneToBlob")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ExportDataBlob> ExportSceneToBlob(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            uint pPreprocessing
        )
        {
            fixed (sbyte* __dsl_pFormatId = pFormatId)
            fixed (Scene* __dsl_pScene = pScene)
            {
                return (ExportDataBlob*)ExportSceneToBlob(
                    __dsl_pScene,
                    __dsl_pFormatId,
                    pPreprocessing
                );
            }
        }

        [NativeName("aiFreeScene")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiFreeScene")]
        public static extern void FreeScene(Scene* pIn);

        [NativeName("aiFreeScene")]
        [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeScene(Ref<Scene> pIn)
        {
            fixed (Scene* __dsl_pIn = pIn)
            {
                FreeScene(__dsl_pIn);
            }
        }

        [NativeName("aiGetBranchName")]
        [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> GetBranchName() => (sbyte*)GetBranchNameRaw();

        [NativeName("aiGetBranchName")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetBranchName")]
        public static extern sbyte* GetBranchNameRaw();

        [NativeName("aiGetCompileFlags")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetCompileFlags")]
        public static extern uint GetCompileFlags();

        [NativeName("aiGetEmbeddedTexture")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetEmbeddedTexture")]
        public static extern Texture* GetEmbeddedTexture(Scene* pIn, sbyte* filename);

        [NativeName("aiGetEmbeddedTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Texture> GetEmbeddedTexture(Ref<Scene> pIn, Ref<sbyte> filename)
        {
            fixed (sbyte* __dsl_filename = filename)
            fixed (Scene* __dsl_pIn = pIn)
            {
                return (Texture*)GetEmbeddedTexture(__dsl_pIn, __dsl_filename);
            }
        }

        [NativeName("aiGetErrorString")]
        [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> GetErrorString() => (sbyte*)GetErrorStringRaw();

        [NativeName("aiGetErrorString")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetErrorString")]
        public static extern sbyte* GetErrorStringRaw();

        [NativeName("aiGetExportFormatCount")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetExportFormatCount")]
        public static extern nuint GetExportFormatCount();

        [NativeName("aiGetExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ExportFormatDesc> GetExportFormatDescription(nuint pIndex) =>
            (ExportFormatDesc*)GetExportFormatDescriptionRaw(pIndex);

        [NativeName("aiGetExportFormatDescription")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetExportFormatDescription")]
        public static extern ExportFormatDesc* GetExportFormatDescriptionRaw(nuint pIndex);

        [NativeName("aiGetExtensionList")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetExtensionList")]
        public static extern void GetExtensionList(String* szOut);

        [NativeName("aiGetExtensionList")]
        [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetExtensionList(Ref<String> szOut)
        {
            fixed (String* __dsl_szOut = szOut)
            {
                GetExtensionList(__dsl_szOut);
            }
        }

        [NativeName("aiGetImporterDesc")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetImporterDesc")]
        public static extern ImporterDesc* GetImporterDesc(sbyte* extension);

        [NativeName("aiGetImporterDesc")]
        [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ImporterDesc> GetImporterDesc(Ref<sbyte> extension)
        {
            fixed (sbyte* __dsl_extension = extension)
            {
                return (ImporterDesc*)GetImporterDesc(__dsl_extension);
            }
        }

        [NativeName("aiGetImportFormatCount")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetImportFormatCount")]
        public static extern nuint GetImportFormatCount();

        [NativeName("aiGetImportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ImporterDesc> GetImportFormatDescription(nuint pIndex) =>
            (ImporterDesc*)GetImportFormatDescriptionRaw(pIndex);

        [NativeName("aiGetImportFormatDescription")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetImportFormatDescription")]
        public static extern ImporterDesc* GetImportFormatDescriptionRaw(nuint pIndex);

        [NativeName("aiGetLegalString")]
        [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> GetLegalString() => (sbyte*)GetLegalStringRaw();

        [NativeName("aiGetLegalString")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetLegalString")]
        public static extern sbyte* GetLegalStringRaw();

        [NativeName("aiGetMaterialColor")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMaterialColor")]
        public static extern Return GetMaterialColor(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            System.Numerics.Vector4* pOut
        );

        [NativeName("aiGetMaterialColor")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialColor(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<System.Numerics.Vector4> pOut
        )
        {
            fixed (System.Numerics.Vector4* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialColor(__dsl_pMat, __dsl_pKey, type, index, __dsl_pOut);
            }
        }

        [NativeName("aiGetMaterialFloatArray")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMaterialFloatArray")]
        public static extern Return GetMaterialFloatArray(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            float* pOut,
            uint* pMax
        );

        [NativeName("aiGetMaterialFloatArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialFloatArray(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<float> pOut,
            Ref<uint> pMax
        )
        {
            fixed (uint* __dsl_pMax = pMax)
            fixed (float* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialFloatArray(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut,
                    __dsl_pMax
                );
            }
        }

        [NativeName("aiGetMaterialIntegerArray")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMaterialIntegerArray")]
        public static extern Return GetMaterialIntegerArray(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            int* pOut,
            uint* pMax
        );

        [NativeName("aiGetMaterialIntegerArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialIntegerArray(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<int> pOut,
            Ref<uint> pMax
        )
        {
            fixed (uint* __dsl_pMax = pMax)
            fixed (int* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialIntegerArray(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut,
                    __dsl_pMax
                );
            }
        }

        [NativeName("aiGetMaterialProperty")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMaterialProperty")]
        public static extern Return GetMaterialProperty(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            MaterialProperty** pPropOut
        );

        [NativeName("aiGetMaterialProperty")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialProperty(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref2D<MaterialProperty> pPropOut
        )
        {
            fixed (MaterialProperty** __dsl_pPropOut = pPropOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialProperty(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pPropOut
                );
            }
        }

        [NativeName("aiGetMaterialString")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMaterialString")]
        public static extern Return GetMaterialString(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            String* pOut
        );

        [NativeName("aiGetMaterialString")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialString(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<String> pOut
        )
        {
            fixed (String* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialString(__dsl_pMat, __dsl_pKey, type, index, __dsl_pOut);
            }
        }

        [NativeName("aiGetMaterialTexture")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMaterialTexture")]
        public static extern Return GetMaterialTexture(
            Material* mat,
            TextureType type,
            uint index,
            String* path,
            TextureMapping* mapping = null,
            uint* uvindex = null,
            float* blend = null,
            TextureOp* op = null,
            TextureMapMode* mapmode = null,
            uint* flags = null
        );

        [NativeName("aiGetMaterialTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialTexture(
            Ref<Material> mat,
            TextureType type,
            uint index,
            Ref<String> path,
            Ref<TextureMapping> mapping = null,
            Ref<uint> uvindex = null,
            Ref<float> blend = null,
            Ref<TextureOp> op = null,
            Ref<TextureMapMode> mapmode = null,
            Ref<uint> flags = null
        )
        {
            fixed (uint* __dsl_flags = flags)
            fixed (TextureMapMode* __dsl_mapmode = mapmode)
            fixed (TextureOp* __dsl_op = op)
            fixed (float* __dsl_blend = blend)
            fixed (uint* __dsl_uvindex = uvindex)
            fixed (TextureMapping* __dsl_mapping = mapping)
            fixed (String* __dsl_path = path)
            fixed (Material* __dsl_mat = mat)
            {
                return (Return)GetMaterialTexture(
                    __dsl_mat,
                    type,
                    index,
                    __dsl_path,
                    __dsl_mapping,
                    __dsl_uvindex,
                    __dsl_blend,
                    __dsl_op,
                    __dsl_mapmode,
                    __dsl_flags
                );
            }
        }

        [NativeName("aiGetMaterialTextureCount")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMaterialTextureCount")]
        public static extern uint GetMaterialTextureCount(Material* pMat, TextureType type);

        [NativeName("aiGetMaterialTextureCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetMaterialTextureCount(Ref<Material> pMat, TextureType type)
        {
            fixed (Material* __dsl_pMat = pMat)
            {
                return (uint)GetMaterialTextureCount(__dsl_pMat, type);
            }
        }

        [NativeName("aiGetMaterialUVTransform")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMaterialUVTransform")]
        public static extern Return GetMaterialUVTransform(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            UVTransform* pOut
        );

        [NativeName("aiGetMaterialUVTransform")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialUVTransform(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<UVTransform> pOut
        )
        {
            fixed (UVTransform* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialUVTransform(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut
                );
            }
        }

        [NativeName("aiGetMemoryRequirements")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetMemoryRequirements")]
        public static extern void GetMemoryRequirements(Scene* pIn, MemoryInfo* @in);

        [NativeName("aiGetMemoryRequirements")]
        [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryRequirements(Ref<Scene> pIn, Ref<MemoryInfo> @in)
        {
            fixed (MemoryInfo* __dsl_in = @in)
            fixed (Scene* __dsl_pIn = pIn)
            {
                GetMemoryRequirements(__dsl_pIn, __dsl_in);
            }
        }

        [NativeName("aiGetPredefinedLogStream")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetPredefinedLogStream")]
        public static extern LogStream GetPredefinedLogStream(
            DefaultLogStream pStreams,
            sbyte* file
        );

        [NativeName("aiGetPredefinedLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static LogStream GetPredefinedLogStream(DefaultLogStream pStreams, Ref<sbyte> file)
        {
            fixed (sbyte* __dsl_file = file)
            {
                return (LogStream)GetPredefinedLogStream(pStreams, __dsl_file);
            }
        }

        [NativeName("aiGetVersionMajor")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetVersionMajor")]
        public static extern uint GetVersionMajor();

        [NativeName("aiGetVersionMinor")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetVersionMinor")]
        public static extern uint GetVersionMinor();

        [NativeName("aiGetVersionPatch")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetVersionPatch")]
        public static extern uint GetVersionPatch();

        [NativeName("aiGetVersionRevision")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiGetVersionRevision")]
        public static extern uint GetVersionRevision();

        [NativeName("aiIdentityMatrix3")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiIdentityMatrix3")]
        public static extern void IdentityMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat);

        [NativeName("aiIdentityMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void IdentityMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                IdentityMatrix3(__dsl_mat);
            }
        }

        [NativeName("aiIdentityMatrix4")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiIdentityMatrix4")]
        public static extern void IdentityMatrix4(System.Numerics.Matrix4x4* mat);

        [NativeName("aiIdentityMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void IdentityMatrix4(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                IdentityMatrix4(__dsl_mat);
            }
        }

        [NativeName("aiImportFile")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiImportFile")]
        public static extern Scene* ImportFile(sbyte* pFile, uint pFlags);

        [NativeName("aiImportFile")]
        [NativeFunction("assimp", EntryPoint = "aiImportFile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFile(Ref<sbyte> pFile, uint pFlags)
        {
            fixed (sbyte* __dsl_pFile = pFile)
            {
                return (Scene*)ImportFile(__dsl_pFile, pFlags);
            }
        }

        [NativeName("aiImportFileEx")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiImportFileEx")]
        public static extern Scene* ImportFileEx(sbyte* pFile, uint pFlags, FileIO* pFS);

        [NativeName("aiImportFileEx")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFileEx(Ref<sbyte> pFile, uint pFlags, Ref<FileIO> pFS)
        {
            fixed (FileIO* __dsl_pFS = pFS)
            fixed (sbyte* __dsl_pFile = pFile)
            {
                return (Scene*)ImportFileEx(__dsl_pFile, pFlags, __dsl_pFS);
            }
        }

        [NativeName("aiImportFileExWithProperties")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiImportFileExWithProperties")]
        public static extern Scene* ImportFileExWithProperties(
            sbyte* pFile,
            uint pFlags,
            FileIO* pFS,
            PropertyStore* pProps
        );

        [NativeName("aiImportFileExWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFileExWithProperties(
            Ref<sbyte> pFile,
            uint pFlags,
            Ref<FileIO> pFS,
            Ref<PropertyStore> pProps
        )
        {
            fixed (PropertyStore* __dsl_pProps = pProps)
            fixed (FileIO* __dsl_pFS = pFS)
            fixed (sbyte* __dsl_pFile = pFile)
            {
                return (Scene*)ImportFileExWithProperties(
                    __dsl_pFile,
                    pFlags,
                    __dsl_pFS,
                    __dsl_pProps
                );
            }
        }

        [NativeName("aiImportFileFromMemory")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiImportFileFromMemory")]
        public static extern Scene* ImportFileFromMemory(
            sbyte* pBuffer,
            uint pLength,
            uint pFlags,
            sbyte* pHint
        );

        [NativeName("aiImportFileFromMemory")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFileFromMemory(
            Ref<sbyte> pBuffer,
            uint pLength,
            uint pFlags,
            Ref<sbyte> pHint
        )
        {
            fixed (sbyte* __dsl_pHint = pHint)
            fixed (sbyte* __dsl_pBuffer = pBuffer)
            {
                return (Scene*)ImportFileFromMemory(__dsl_pBuffer, pLength, pFlags, __dsl_pHint);
            }
        }

        [NativeName("aiImportFileFromMemoryWithProperties")]
        [DllImport(
            "assimp",
            ExactSpelling = true,
            EntryPoint = "aiImportFileFromMemoryWithProperties"
        )]
        public static extern Scene* ImportFileFromMemoryWithProperties(
            sbyte* pBuffer,
            uint pLength,
            uint pFlags,
            sbyte* pHint,
            PropertyStore* pProps
        );

        [NativeName("aiImportFileFromMemoryWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFileFromMemoryWithProperties(
            Ref<sbyte> pBuffer,
            uint pLength,
            uint pFlags,
            Ref<sbyte> pHint,
            Ref<PropertyStore> pProps
        )
        {
            fixed (PropertyStore* __dsl_pProps = pProps)
            fixed (sbyte* __dsl_pHint = pHint)
            fixed (sbyte* __dsl_pBuffer = pBuffer)
            {
                return (Scene*)ImportFileFromMemoryWithProperties(
                    __dsl_pBuffer,
                    pLength,
                    pFlags,
                    __dsl_pHint,
                    __dsl_pProps
                );
            }
        }

        [NativeName("aiIsExtensionSupported")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiIsExtensionSupported")]
        public static extern int IsExtensionSupported(sbyte* szExtension);

        [NativeName("aiIsExtensionSupported")]
        [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int IsExtensionSupported(Ref<sbyte> szExtension)
        {
            fixed (sbyte* __dsl_szExtension = szExtension)
            {
                return (int)IsExtensionSupported(__dsl_szExtension);
            }
        }

        [NativeName("aiMatrix3AreEqual")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3AreEqual")]
        public static extern int Matrix3AreEqual(
            Silk.NET.Maths.Matrix3X3<float>* a,
            Silk.NET.Maths.Matrix3X3<float>* b
        );

        [NativeName("aiMatrix3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix3AreEqual(
            Ref<Silk.NET.Maths.Matrix3X3<float>> a,
            Ref<Silk.NET.Maths.Matrix3X3<float>> b
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_b = b)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_a = a)
            {
                return (int)Matrix3AreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiMatrix3AreEqualEpsilon")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3AreEqualEpsilon")]
        public static extern int Matrix3AreEqualEpsilon(
            Silk.NET.Maths.Matrix3X3<float>* a,
            Silk.NET.Maths.Matrix3X3<float>* b,
            float epsilon
        );

        [NativeName("aiMatrix3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix3AreEqualEpsilon(
            Ref<Silk.NET.Maths.Matrix3X3<float>> a,
            Ref<Silk.NET.Maths.Matrix3X3<float>> b,
            float epsilon
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_b = b)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_a = a)
            {
                return (int)Matrix3AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiMatrix3Determinant")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3Determinant")]
        public static extern float Matrix3Determinant(Silk.NET.Maths.Matrix3X3<float>* mat);

        [NativeName("aiMatrix3Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Matrix3Determinant(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                return (float)Matrix3Determinant(__dsl_mat);
            }
        }

        [NativeName("aiMatrix3FromMatrix4")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3FromMatrix4")]
        public static extern void Matrix3FromMatrix4(
            Silk.NET.Maths.Matrix3X3<float>* dst,
            System.Numerics.Matrix4x4* mat
        );

        [NativeName("aiMatrix3FromMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromMatrix4(
            Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
            Ref<System.Numerics.Matrix4x4> mat
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_dst = dst)
            {
                Matrix3FromMatrix4(__dsl_dst, __dsl_mat);
            }
        }

        [NativeName("aiMatrix3FromQuaternion")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3FromQuaternion")]
        public static extern void Matrix3FromQuaternion(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            AssimpQuaternion* q
        );

        [NativeName("aiMatrix3FromQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromQuaternion(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<AssimpQuaternion> q
        )
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3FromQuaternion(__dsl_mat, __dsl_q);
            }
        }

        [NativeName("aiMatrix3FromRotationAroundAxis")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3FromRotationAroundAxis")]
        public static extern void Matrix3FromRotationAroundAxis(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector3* axis,
            float angle
        );

        [NativeName("aiMatrix3FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromRotationAroundAxis(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector3> axis,
            float angle
        )
        {
            fixed (System.Numerics.Vector3* __dsl_axis = axis)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3FromRotationAroundAxis(__dsl_mat, __dsl_axis, angle);
            }
        }

        [NativeName("aiMatrix3FromTo")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3FromTo")]
        public static extern void Matrix3FromTo(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector3* from,
            System.Numerics.Vector3* to
        );

        [NativeName("aiMatrix3FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromTo(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector3> from,
            Ref<System.Numerics.Vector3> to
        )
        {
            fixed (System.Numerics.Vector3* __dsl_to = to)
            fixed (System.Numerics.Vector3* __dsl_from = from)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3FromTo(__dsl_mat, __dsl_from, __dsl_to);
            }
        }

        [NativeName("aiMatrix3Inverse")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3Inverse")]
        public static extern void Matrix3Inverse(Silk.NET.Maths.Matrix3X3<float>* mat);

        [NativeName("aiMatrix3Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3Inverse(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3Inverse(__dsl_mat);
            }
        }

        [NativeName("aiMatrix3RotationZ")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3RotationZ")]
        public static extern void Matrix3RotationZ(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            float angle
        );

        [NativeName("aiMatrix3RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3RotationZ(Ref<Silk.NET.Maths.Matrix3X3<float>> mat, float angle)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3RotationZ(__dsl_mat, angle);
            }
        }

        [NativeName("aiMatrix3Translation")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix3Translation")]
        public static extern void Matrix3Translation(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector2* translation
        );

        [NativeName("aiMatrix3Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3Translation(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector2> translation
        )
        {
            fixed (System.Numerics.Vector2* __dsl_translation = translation)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3Translation(__dsl_mat, __dsl_translation);
            }
        }

        [NativeName("aiMatrix4Add")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4Add")]
        public static extern void Matrix4Add(
            System.Numerics.Matrix4x4* dst,
            System.Numerics.Matrix4x4* src
        );

        [NativeName("aiMatrix4Add")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Add(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<System.Numerics.Matrix4x4> src
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_src = src)
            fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
            {
                Matrix4Add(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiMatrix4AreEqual")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4AreEqual")]
        public static extern int Matrix4AreEqual(
            System.Numerics.Matrix4x4* a,
            System.Numerics.Matrix4x4* b
        );

        [NativeName("aiMatrix4AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4AreEqual(
            Ref<System.Numerics.Matrix4x4> a,
            Ref<System.Numerics.Matrix4x4> b
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_b = b)
            fixed (System.Numerics.Matrix4x4* __dsl_a = a)
            {
                return (int)Matrix4AreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiMatrix4AreEqualEpsilon")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4AreEqualEpsilon")]
        public static extern int Matrix4AreEqualEpsilon(
            System.Numerics.Matrix4x4* a,
            System.Numerics.Matrix4x4* b,
            float epsilon
        );

        [NativeName("aiMatrix4AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4AreEqualEpsilon(
            Ref<System.Numerics.Matrix4x4> a,
            Ref<System.Numerics.Matrix4x4> b,
            float epsilon
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_b = b)
            fixed (System.Numerics.Matrix4x4* __dsl_a = a)
            {
                return (int)Matrix4AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [DllImport(
            "assimp",
            ExactSpelling = true,
            EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition"
        )]
        public static extern void Matrix4DecomposeIntoScalingAxisAnglePosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            System.Numerics.Vector3* axis,
            float* angle,
            System.Numerics.Vector3* position
        );

        [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeIntoScalingAxisAnglePosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<System.Numerics.Vector3> axis,
            Ref<float> angle,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (float* __dsl_angle = angle)
            fixed (System.Numerics.Vector3* __dsl_axis = axis)
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4DecomposeIntoScalingAxisAnglePosition(
                    __dsl_mat,
                    __dsl_scaling,
                    __dsl_axis,
                    __dsl_angle,
                    __dsl_position
                );
            }
        }

        [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [DllImport(
            "assimp",
            ExactSpelling = true,
            EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition"
        )]
        public static extern void Matrix4DecomposeIntoScalingEulerAnglesPosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            System.Numerics.Vector3* rotation,
            System.Numerics.Vector3* position
        );

        [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeIntoScalingEulerAnglesPosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<System.Numerics.Vector3> rotation,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (System.Numerics.Vector3* __dsl_rotation = rotation)
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4DecomposeIntoScalingEulerAnglesPosition(
                    __dsl_mat,
                    __dsl_scaling,
                    __dsl_rotation,
                    __dsl_position
                );
            }
        }

        [NativeName("aiMatrix4DecomposeNoScaling")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4DecomposeNoScaling")]
        public static extern void Matrix4DecomposeNoScaling(
            System.Numerics.Matrix4x4* mat,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        );

        [NativeName("aiMatrix4DecomposeNoScaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeNoScaling(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (AssimpQuaternion* __dsl_rotation = rotation)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4DecomposeNoScaling(__dsl_mat, __dsl_rotation, __dsl_position);
            }
        }

        [NativeName("aiMatrix4Determinant")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4Determinant")]
        public static extern float Matrix4Determinant(System.Numerics.Matrix4x4* mat);

        [NativeName("aiMatrix4Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Matrix4Determinant(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                return (float)Matrix4Determinant(__dsl_mat);
            }
        }

        [NativeName("aiMatrix4FromEulerAngles")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4FromEulerAngles")]
        public static extern void Matrix4FromEulerAngles(
            System.Numerics.Matrix4x4* mat,
            float x,
            float y,
            float z
        );

        [NativeName("aiMatrix4FromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromEulerAngles(
            Ref<System.Numerics.Matrix4x4> mat,
            float x,
            float y,
            float z
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4FromEulerAngles(__dsl_mat, x, y, z);
            }
        }

        [NativeName("aiMatrix4FromMatrix3")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4FromMatrix3")]
        public static extern void Matrix4FromMatrix3(
            System.Numerics.Matrix4x4* dst,
            Silk.NET.Maths.Matrix3X3<float>* mat
        );

        [NativeName("aiMatrix4FromMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromMatrix3(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
            {
                Matrix4FromMatrix3(__dsl_dst, __dsl_mat);
            }
        }

        [NativeName("aiMatrix4FromRotationAroundAxis")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4FromRotationAroundAxis")]
        public static extern void Matrix4FromRotationAroundAxis(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* axis,
            float angle
        );

        [NativeName("aiMatrix4FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromRotationAroundAxis(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> axis,
            float angle
        )
        {
            fixed (System.Numerics.Vector3* __dsl_axis = axis)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4FromRotationAroundAxis(__dsl_mat, __dsl_axis, angle);
            }
        }

        [NativeName("aiMatrix4FromScalingQuaternionPosition")]
        [DllImport(
            "assimp",
            ExactSpelling = true,
            EntryPoint = "aiMatrix4FromScalingQuaternionPosition"
        )]
        public static extern void Matrix4FromScalingQuaternionPosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        );

        [NativeName("aiMatrix4FromScalingQuaternionPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromScalingQuaternionPosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (AssimpQuaternion* __dsl_rotation = rotation)
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4FromScalingQuaternionPosition(
                    __dsl_mat,
                    __dsl_scaling,
                    __dsl_rotation,
                    __dsl_position
                );
            }
        }

        [NativeName("aiMatrix4FromTo")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4FromTo")]
        public static extern void Matrix4FromTo(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* from,
            System.Numerics.Vector3* to
        );

        [NativeName("aiMatrix4FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromTo(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> from,
            Ref<System.Numerics.Vector3> to
        )
        {
            fixed (System.Numerics.Vector3* __dsl_to = to)
            fixed (System.Numerics.Vector3* __dsl_from = from)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4FromTo(__dsl_mat, __dsl_from, __dsl_to);
            }
        }

        [NativeName("aiMatrix4Inverse")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4Inverse")]
        public static extern void Matrix4Inverse(System.Numerics.Matrix4x4* mat);

        [NativeName("aiMatrix4Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Inverse(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4Inverse(__dsl_mat);
            }
        }

        [NativeName("aiMatrix4IsIdentity")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4IsIdentity")]
        public static extern int Matrix4IsIdentity(System.Numerics.Matrix4x4* mat);

        [NativeName("aiMatrix4IsIdentity")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4IsIdentity(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                return (int)Matrix4IsIdentity(__dsl_mat);
            }
        }

        [NativeName("aiMatrix4RotationX")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4RotationX")]
        public static extern void Matrix4RotationX(System.Numerics.Matrix4x4* mat, float angle);

        [NativeName("aiMatrix4RotationX")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationX(Ref<System.Numerics.Matrix4x4> mat, float angle)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4RotationX(__dsl_mat, angle);
            }
        }

        [NativeName("aiMatrix4RotationY")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4RotationY")]
        public static extern void Matrix4RotationY(System.Numerics.Matrix4x4* mat, float angle);

        [NativeName("aiMatrix4RotationY")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationY(Ref<System.Numerics.Matrix4x4> mat, float angle)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4RotationY(__dsl_mat, angle);
            }
        }

        [NativeName("aiMatrix4RotationZ")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4RotationZ")]
        public static extern void Matrix4RotationZ(System.Numerics.Matrix4x4* mat, float angle);

        [NativeName("aiMatrix4RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationZ(Ref<System.Numerics.Matrix4x4> mat, float angle)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4RotationZ(__dsl_mat, angle);
            }
        }

        [NativeName("aiMatrix4Scaling")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4Scaling")]
        public static extern void Matrix4Scaling(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling
        );

        [NativeName("aiMatrix4Scaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Scaling(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling
        )
        {
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4Scaling(__dsl_mat, __dsl_scaling);
            }
        }

        [NativeName("aiMatrix4Translation")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMatrix4Translation")]
        public static extern void Matrix4Translation(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* translation
        );

        [NativeName("aiMatrix4Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Translation(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> translation
        )
        {
            fixed (System.Numerics.Vector3* __dsl_translation = translation)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4Translation(__dsl_mat, __dsl_translation);
            }
        }

        [NativeName("aiMultiplyMatrix3")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMultiplyMatrix3")]
        public static extern void MultiplyMatrix3(
            Silk.NET.Maths.Matrix3X3<float>* dst,
            Silk.NET.Maths.Matrix3X3<float>* src
        );

        [NativeName("aiMultiplyMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MultiplyMatrix3(
            Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
            Ref<Silk.NET.Maths.Matrix3X3<float>> src
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_src = src)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_dst = dst)
            {
                MultiplyMatrix3(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiMultiplyMatrix4")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiMultiplyMatrix4")]
        public static extern void MultiplyMatrix4(
            System.Numerics.Matrix4x4* dst,
            System.Numerics.Matrix4x4* src
        );

        [NativeName("aiMultiplyMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MultiplyMatrix4(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<System.Numerics.Matrix4x4> src
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_src = src)
            fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
            {
                MultiplyMatrix4(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiQuaternionAreEqual")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiQuaternionAreEqual")]
        public static extern int QuaternionAreEqual(AssimpQuaternion* a, AssimpQuaternion* b);

        [NativeName("aiQuaternionAreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int QuaternionAreEqual(Ref<AssimpQuaternion> a, Ref<AssimpQuaternion> b)
        {
            fixed (AssimpQuaternion* __dsl_b = b)
            fixed (AssimpQuaternion* __dsl_a = a)
            {
                return (int)QuaternionAreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiQuaternionAreEqualEpsilon")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiQuaternionAreEqualEpsilon")]
        public static extern int QuaternionAreEqualEpsilon(
            AssimpQuaternion* a,
            AssimpQuaternion* b,
            float epsilon
        );

        [NativeName("aiQuaternionAreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int QuaternionAreEqualEpsilon(
            Ref<AssimpQuaternion> a,
            Ref<AssimpQuaternion> b,
            float epsilon
        )
        {
            fixed (AssimpQuaternion* __dsl_b = b)
            fixed (AssimpQuaternion* __dsl_a = a)
            {
                return (int)QuaternionAreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiQuaternionConjugate")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiQuaternionConjugate")]
        public static extern void QuaternionConjugate(AssimpQuaternion* q);

        [NativeName("aiQuaternionConjugate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionConjugate(Ref<AssimpQuaternion> q)
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionConjugate(__dsl_q);
            }
        }

        [NativeName("aiQuaternionFromAxisAngle")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiQuaternionFromAxisAngle")]
        public static extern void QuaternionFromAxisAngle(
            AssimpQuaternion* q,
            System.Numerics.Vector3* axis,
            float angle
        );

        [NativeName("aiQuaternionFromAxisAngle")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromAxisAngle(
            Ref<AssimpQuaternion> q,
            Ref<System.Numerics.Vector3> axis,
            float angle
        )
        {
            fixed (System.Numerics.Vector3* __dsl_axis = axis)
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionFromAxisAngle(__dsl_q, __dsl_axis, angle);
            }
        }

        [NativeName("aiQuaternionFromEulerAngles")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiQuaternionFromEulerAngles")]
        public static extern void QuaternionFromEulerAngles(
            AssimpQuaternion* q,
            float x,
            float y,
            float z
        );

        [NativeName("aiQuaternionFromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromEulerAngles(
            Ref<AssimpQuaternion> q,
            float x,
            float y,
            float z
        )
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionFromEulerAngles(__dsl_q, x, y, z);
            }
        }

        [NativeName("aiQuaternionFromNormalizedQuaternion")]
        [DllImport(
            "assimp",
            ExactSpelling = true,
            EntryPoint = "aiQuaternionFromNormalizedQuaternion"
        )]
        public static extern void QuaternionFromNormalizedQuaternion(
            AssimpQuaternion* q,
            System.Numerics.Vector3* normalized
        );

        [NativeName("aiQuaternionFromNormalizedQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromNormalizedQuaternion(
            Ref<AssimpQuaternion> q,
            Ref<System.Numerics.Vector3> normalized
        )
        {
            fixed (System.Numerics.Vector3* __dsl_normalized = normalized)
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionFromNormalizedQuaternion(__dsl_q, __dsl_normalized);
            }
        }

        [NativeName("aiQuaternionInterpolate")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiQuaternionInterpolate")]
        public static extern void QuaternionInterpolate(
            AssimpQuaternion* dst,
            AssimpQuaternion* start,
            AssimpQuaternion* end,
            float factor
        );

        [NativeName("aiQuaternionInterpolate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionInterpolate(
            Ref<AssimpQuaternion> dst,
            Ref<AssimpQuaternion> start,
            Ref<AssimpQuaternion> end,
            float factor
        )
        {
            fixed (AssimpQuaternion* __dsl_end = end)
            fixed (AssimpQuaternion* __dsl_start = start)
            fixed (AssimpQuaternion* __dsl_dst = dst)
            {
                QuaternionInterpolate(__dsl_dst, __dsl_start, __dsl_end, factor);
            }
        }

        [NativeName("aiQuaternionMultiply")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiQuaternionMultiply")]
        public static extern void QuaternionMultiply(AssimpQuaternion* dst, AssimpQuaternion* q);

        [NativeName("aiQuaternionMultiply")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionMultiply(Ref<AssimpQuaternion> dst, Ref<AssimpQuaternion> q)
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            fixed (AssimpQuaternion* __dsl_dst = dst)
            {
                QuaternionMultiply(__dsl_dst, __dsl_q);
            }
        }

        [NativeName("aiQuaternionNormalize")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiQuaternionNormalize")]
        public static extern void QuaternionNormalize(AssimpQuaternion* q);

        [NativeName("aiQuaternionNormalize")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionNormalize(Ref<AssimpQuaternion> q)
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionNormalize(__dsl_q);
            }
        }

        [NativeName("aiReleaseExportBlob")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiReleaseExportBlob")]
        public static extern void ReleaseExportBlob(ExportDataBlob* pData);

        [NativeName("aiReleaseExportBlob")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseExportBlob(Ref<ExportDataBlob> pData)
        {
            fixed (ExportDataBlob* __dsl_pData = pData)
            {
                ReleaseExportBlob(__dsl_pData);
            }
        }

        [NativeName("aiReleaseExportFormatDescription")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiReleaseExportFormatDescription")]
        public static extern void ReleaseExportFormatDescription(ExportFormatDesc* desc);

        [NativeName("aiReleaseExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseExportFormatDescription(Ref<ExportFormatDesc> desc)
        {
            fixed (ExportFormatDesc* __dsl_desc = desc)
            {
                ReleaseExportFormatDescription(__dsl_desc);
            }
        }

        [NativeName("aiReleaseImport")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiReleaseImport")]
        public static extern void ReleaseImport(Scene* pScene);

        [NativeName("aiReleaseImport")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseImport(Ref<Scene> pScene)
        {
            fixed (Scene* __dsl_pScene = pScene)
            {
                ReleaseImport(__dsl_pScene);
            }
        }

        [NativeName("aiReleasePropertyStore")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiReleasePropertyStore")]
        public static extern void ReleasePropertyStore(PropertyStore* p);

        [NativeName("aiReleasePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleasePropertyStore(Ref<PropertyStore> p)
        {
            fixed (PropertyStore* __dsl_p = p)
            {
                ReleasePropertyStore(__dsl_p);
            }
        }

        [NativeName("aiSetImportPropertyFloat")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiSetImportPropertyFloat")]
        public static extern void SetImportPropertyFloat(
            PropertyStore* store,
            sbyte* szName,
            float value
        );

        [NativeName("aiSetImportPropertyFloat")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyFloat(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            float value
        )
        {
            fixed (sbyte* __dsl_szName = szName)
            fixed (PropertyStore* __dsl_store = store)
            {
                SetImportPropertyFloat(__dsl_store, __dsl_szName, value);
            }
        }

        [NativeName("aiSetImportPropertyInteger")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiSetImportPropertyInteger")]
        public static extern void SetImportPropertyInteger(
            PropertyStore* store,
            sbyte* szName,
            int value
        );

        [NativeName("aiSetImportPropertyInteger")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyInteger(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            int value
        )
        {
            fixed (sbyte* __dsl_szName = szName)
            fixed (PropertyStore* __dsl_store = store)
            {
                SetImportPropertyInteger(__dsl_store, __dsl_szName, value);
            }
        }

        [NativeName("aiSetImportPropertyMatrix")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiSetImportPropertyMatrix")]
        public static extern void SetImportPropertyMatrix(
            PropertyStore* store,
            sbyte* szName,
            System.Numerics.Matrix4x4* mat
        );

        [NativeName("aiSetImportPropertyMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyMatrix(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            Ref<System.Numerics.Matrix4x4> mat
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            fixed (sbyte* __dsl_szName = szName)
            fixed (PropertyStore* __dsl_store = store)
            {
                SetImportPropertyMatrix(__dsl_store, __dsl_szName, __dsl_mat);
            }
        }

        [NativeName("aiSetImportPropertyString")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiSetImportPropertyString")]
        public static extern void SetImportPropertyString(
            PropertyStore* store,
            sbyte* szName,
            String* st
        );

        [NativeName("aiSetImportPropertyString")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyString(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            Ref<String> st
        )
        {
            fixed (String* __dsl_st = st)
            fixed (sbyte* __dsl_szName = szName)
            fixed (PropertyStore* __dsl_store = store)
            {
                SetImportPropertyString(__dsl_store, __dsl_szName, __dsl_st);
            }
        }

        [NativeName("aiTextureTypeToString")]
        [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> TextureTypeToString(TextureType @in) =>
            (sbyte*)TextureTypeToStringRaw(@in);

        [NativeName("aiTextureTypeToString")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiTextureTypeToString")]
        public static extern sbyte* TextureTypeToStringRaw(TextureType @in);

        [NativeName("aiTransformVecByMatrix3")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiTransformVecByMatrix3")]
        public static extern void TransformVecByMatrix3(
            System.Numerics.Vector3* vec,
            Silk.NET.Maths.Matrix3X3<float>* mat
        );

        [NativeName("aiTransformVecByMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransformVecByMatrix3(
            Ref<System.Numerics.Vector3> vec,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            fixed (System.Numerics.Vector3* __dsl_vec = vec)
            {
                TransformVecByMatrix3(__dsl_vec, __dsl_mat);
            }
        }

        [NativeName("aiTransformVecByMatrix4")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiTransformVecByMatrix4")]
        public static extern void TransformVecByMatrix4(
            System.Numerics.Vector3* vec,
            System.Numerics.Matrix4x4* mat
        );

        [NativeName("aiTransformVecByMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransformVecByMatrix4(
            Ref<System.Numerics.Vector3> vec,
            Ref<System.Numerics.Matrix4x4> mat
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            fixed (System.Numerics.Vector3* __dsl_vec = vec)
            {
                TransformVecByMatrix4(__dsl_vec, __dsl_mat);
            }
        }

        [NativeName("aiTransposeMatrix3")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiTransposeMatrix3")]
        public static extern void TransposeMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat);

        [NativeName("aiTransposeMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransposeMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                TransposeMatrix3(__dsl_mat);
            }
        }

        [NativeName("aiTransposeMatrix4")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiTransposeMatrix4")]
        public static extern void TransposeMatrix4(System.Numerics.Matrix4x4* mat);

        [NativeName("aiTransposeMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransposeMatrix4(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                TransposeMatrix4(__dsl_mat);
            }
        }

        [NativeName("aiVector2Add")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2Add")]
        public static extern void Vector2Add(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* src
        );

        [NativeName("aiVector2Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Add(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> src
        )
        {
            fixed (System.Numerics.Vector2* __dsl_src = src)
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2Add(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiVector2AreEqual")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2AreEqual")]
        public static extern int Vector2AreEqual(
            System.Numerics.Vector2* a,
            System.Numerics.Vector2* b
        );

        [NativeName("aiVector2AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector2AreEqual(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b
        )
        {
            fixed (System.Numerics.Vector2* __dsl_b = b)
            fixed (System.Numerics.Vector2* __dsl_a = a)
            {
                return (int)Vector2AreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector2AreEqualEpsilon")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2AreEqualEpsilon")]
        public static extern int Vector2AreEqualEpsilon(
            System.Numerics.Vector2* a,
            System.Numerics.Vector2* b,
            float epsilon
        );

        [NativeName("aiVector2AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector2AreEqualEpsilon(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b,
            float epsilon
        )
        {
            fixed (System.Numerics.Vector2* __dsl_b = b)
            fixed (System.Numerics.Vector2* __dsl_a = a)
            {
                return (int)Vector2AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiVector2DivideByScalar")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2DivideByScalar")]
        public static extern void Vector2DivideByScalar(System.Numerics.Vector2* dst, float s);

        [NativeName("aiVector2DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2DivideByScalar(Ref<System.Numerics.Vector2> dst, float s)
        {
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2DivideByScalar(__dsl_dst, s);
            }
        }

        [NativeName("aiVector2DivideByVector")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2DivideByVector")]
        public static extern void Vector2DivideByVector(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* v
        );

        [NativeName("aiVector2DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2DivideByVector(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> v
        )
        {
            fixed (System.Numerics.Vector2* __dsl_v = v)
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2DivideByVector(__dsl_dst, __dsl_v);
            }
        }

        [NativeName("aiVector2DotProduct")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2DotProduct")]
        public static extern float Vector2DotProduct(
            System.Numerics.Vector2* a,
            System.Numerics.Vector2* b
        );

        [NativeName("aiVector2DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2DotProduct(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b
        )
        {
            fixed (System.Numerics.Vector2* __dsl_b = b)
            fixed (System.Numerics.Vector2* __dsl_a = a)
            {
                return (float)Vector2DotProduct(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector2Length")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2Length")]
        public static extern float Vector2Length(System.Numerics.Vector2* v);

        [NativeName("aiVector2Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2Length(Ref<System.Numerics.Vector2> v)
        {
            fixed (System.Numerics.Vector2* __dsl_v = v)
            {
                return (float)Vector2Length(__dsl_v);
            }
        }

        [NativeName("aiVector2Negate")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2Negate")]
        public static extern void Vector2Negate(System.Numerics.Vector2* dst);

        [NativeName("aiVector2Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Negate(Ref<System.Numerics.Vector2> dst)
        {
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2Negate(__dsl_dst);
            }
        }

        [NativeName("aiVector2Normalize")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2Normalize")]
        public static extern void Vector2Normalize(System.Numerics.Vector2* v);

        [NativeName("aiVector2Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Normalize(Ref<System.Numerics.Vector2> v)
        {
            fixed (System.Numerics.Vector2* __dsl_v = v)
            {
                Vector2Normalize(__dsl_v);
            }
        }

        [NativeName("aiVector2Scale")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2Scale")]
        public static extern void Vector2Scale(System.Numerics.Vector2* dst, float s);

        [NativeName("aiVector2Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Scale(Ref<System.Numerics.Vector2> dst, float s)
        {
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2Scale(__dsl_dst, s);
            }
        }

        [NativeName("aiVector2SquareLength")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2SquareLength")]
        public static extern float Vector2SquareLength(System.Numerics.Vector2* v);

        [NativeName("aiVector2SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2SquareLength(Ref<System.Numerics.Vector2> v)
        {
            fixed (System.Numerics.Vector2* __dsl_v = v)
            {
                return (float)Vector2SquareLength(__dsl_v);
            }
        }

        [NativeName("aiVector2Subtract")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2Subtract")]
        public static extern void Vector2Subtract(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* src
        );

        [NativeName("aiVector2Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Subtract(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> src
        )
        {
            fixed (System.Numerics.Vector2* __dsl_src = src)
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2Subtract(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiVector2SymMul")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector2SymMul")]
        public static extern void Vector2SymMul(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* other
        );

        [NativeName("aiVector2SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2SymMul(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> other
        )
        {
            fixed (System.Numerics.Vector2* __dsl_other = other)
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2SymMul(__dsl_dst, __dsl_other);
            }
        }

        [NativeName("aiVector3Add")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3Add")]
        public static extern void Vector3Add(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* src
        );

        [NativeName("aiVector3Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Add(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> src
        )
        {
            fixed (System.Numerics.Vector3* __dsl_src = src)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3Add(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiVector3AreEqual")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3AreEqual")]
        public static extern int Vector3AreEqual(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        );

        [NativeName("aiVector3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3AreEqual(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            {
                return (int)Vector3AreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector3AreEqualEpsilon")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3AreEqualEpsilon")]
        public static extern int Vector3AreEqualEpsilon(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b,
            float epsilon
        );

        [NativeName("aiVector3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3AreEqualEpsilon(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b,
            float epsilon
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            {
                return (int)Vector3AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiVector3CrossProduct")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3CrossProduct")]
        public static extern void Vector3CrossProduct(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        );

        [NativeName("aiVector3CrossProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3CrossProduct(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3CrossProduct(__dsl_dst, __dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector3DivideByScalar")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3DivideByScalar")]
        public static extern void Vector3DivideByScalar(System.Numerics.Vector3* dst, float s);

        [NativeName("aiVector3DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3DivideByScalar(Ref<System.Numerics.Vector3> dst, float s)
        {
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3DivideByScalar(__dsl_dst, s);
            }
        }

        [NativeName("aiVector3DivideByVector")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3DivideByVector")]
        public static extern void Vector3DivideByVector(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* v
        );

        [NativeName("aiVector3DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3DivideByVector(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> v
        )
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3DivideByVector(__dsl_dst, __dsl_v);
            }
        }

        [NativeName("aiVector3DotProduct")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3DotProduct")]
        public static extern float Vector3DotProduct(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        );

        [NativeName("aiVector3DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3DotProduct(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            {
                return (float)Vector3DotProduct(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector3Length")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3Length")]
        public static extern float Vector3Length(System.Numerics.Vector3* v);

        [NativeName("aiVector3Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3Length(Ref<System.Numerics.Vector3> v)
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                return (float)Vector3Length(__dsl_v);
            }
        }

        [NativeName("aiVector3LessThan")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3LessThan")]
        public static extern int Vector3LessThan(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        );

        [NativeName("aiVector3LessThan")]
        [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3LessThan(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            {
                return (int)Vector3LessThan(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector3Negate")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3Negate")]
        public static extern void Vector3Negate(System.Numerics.Vector3* dst);

        [NativeName("aiVector3Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Negate(Ref<System.Numerics.Vector3> dst)
        {
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3Negate(__dsl_dst);
            }
        }

        [NativeName("aiVector3Normalize")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3Normalize")]
        public static extern void Vector3Normalize(System.Numerics.Vector3* v);

        [NativeName("aiVector3Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Normalize(Ref<System.Numerics.Vector3> v)
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                Vector3Normalize(__dsl_v);
            }
        }

        [NativeName("aiVector3NormalizeSafe")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3NormalizeSafe")]
        public static extern void Vector3NormalizeSafe(System.Numerics.Vector3* v);

        [NativeName("aiVector3NormalizeSafe")]
        [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3NormalizeSafe(Ref<System.Numerics.Vector3> v)
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                Vector3NormalizeSafe(__dsl_v);
            }
        }

        [NativeName("aiVector3RotateByQuaternion")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3RotateByQuaternion")]
        public static extern void Vector3RotateByQuaternion(
            System.Numerics.Vector3* v,
            AssimpQuaternion* q
        );

        [NativeName("aiVector3RotateByQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3RotateByQuaternion(
            Ref<System.Numerics.Vector3> v,
            Ref<AssimpQuaternion> q
        )
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                Vector3RotateByQuaternion(__dsl_v, __dsl_q);
            }
        }

        [NativeName("aiVector3Scale")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3Scale")]
        public static extern void Vector3Scale(System.Numerics.Vector3* dst, float s);

        [NativeName("aiVector3Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Scale(Ref<System.Numerics.Vector3> dst, float s)
        {
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3Scale(__dsl_dst, s);
            }
        }

        [NativeName("aiVector3SquareLength")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3SquareLength")]
        public static extern float Vector3SquareLength(System.Numerics.Vector3* v);

        [NativeName("aiVector3SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3SquareLength(Ref<System.Numerics.Vector3> v)
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                return (float)Vector3SquareLength(__dsl_v);
            }
        }

        [NativeName("aiVector3Subtract")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3Subtract")]
        public static extern void Vector3Subtract(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* src
        );

        [NativeName("aiVector3Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Subtract(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> src
        )
        {
            fixed (System.Numerics.Vector3* __dsl_src = src)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3Subtract(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiVector3SymMul")]
        [DllImport("assimp", ExactSpelling = true, EntryPoint = "aiVector3SymMul")]
        public static extern void Vector3SymMul(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* other
        );

        [NativeName("aiVector3SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3SymMul(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> other
        )
        {
            fixed (System.Numerics.Vector3* __dsl_other = other)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3SymMul(__dsl_dst, __dsl_other);
            }
        }
    }

    public partial class StaticWrapper<T> : IAssimp
        where T : IAssimp.Static
    {
        [NativeName("aiApplyPostProcessing")]
        [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Scene* ApplyPostProcessing(Scene* pScene, uint pFlags) =>
            T.ApplyPostProcessing(pScene, pFlags);

        [NativeName("aiApplyPostProcessing")]
        [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<Scene> ApplyPostProcessing(Ref<Scene> pScene, uint pFlags) =>
            T.ApplyPostProcessing(pScene, pFlags);

        [NativeName("aiAttachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void AttachLogStream(LogStream* stream) => T.AttachLogStream(stream);

        [NativeName("aiAttachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void AttachLogStream(Ref<LogStream> stream) => T.AttachLogStream(stream);

        [NativeName("aiCopyScene")]
        [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CopyScene(Scene* pIn, Scene** pOut) => T.CopyScene(pIn, pOut);

        [NativeName("aiCopyScene")]
        [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CopyScene(Ref<Scene> pIn, Ref2D<Scene> pOut) => T.CopyScene(pIn, pOut);

        [NativeName("aiCreatePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<PropertyStore> CreatePropertyStore() => T.CreatePropertyStore();

        [NativeName("aiCreatePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public PropertyStore* CreatePropertyStoreRaw() => T.CreatePropertyStoreRaw();

        [NativeName("aiCreateQuaternionFromMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CreateQuaternionFromMatrix(
            AssimpQuaternion* quat,
            Silk.NET.Maths.Matrix3X3<float>* mat
        ) => T.CreateQuaternionFromMatrix(quat, mat);

        [NativeName("aiCreateQuaternionFromMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CreateQuaternionFromMatrix(
            Ref<AssimpQuaternion> quat,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        ) => T.CreateQuaternionFromMatrix(quat, mat);

        [NativeName("aiDecomposeMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DecomposeMatrix(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        ) => T.DecomposeMatrix(mat, scaling, rotation, position);

        [NativeName("aiDecomposeMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DecomposeMatrix(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        ) => T.DecomposeMatrix(mat, scaling, rotation, position);

        [NativeName("aiDetachAllLogStreams")]
        [NativeFunction("assimp", EntryPoint = "aiDetachAllLogStreams")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DetachAllLogStreams() => T.DetachAllLogStreams();

        [NativeName("aiDetachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return DetachLogStream(LogStream* stream) => T.DetachLogStream(stream);

        [NativeName("aiDetachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return DetachLogStream(Ref<LogStream> stream) => T.DetachLogStream(stream);

        [NativeName("aiEnableVerboseLogging")]
        [NativeFunction("assimp", EntryPoint = "aiEnableVerboseLogging")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void EnableVerboseLogging(int d) => T.EnableVerboseLogging(d);

        [NativeName("aiExportScene")]
        [NativeFunction("assimp", EntryPoint = "aiExportScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return ExportScene(
            Scene* pScene,
            sbyte* pFormatId,
            sbyte* pFileName,
            uint pPreprocessing
        ) => T.ExportScene(pScene, pFormatId, pFileName, pPreprocessing);

        [NativeName("aiExportScene")]
        [NativeFunction("assimp", EntryPoint = "aiExportScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return ExportScene(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            Ref<sbyte> pFileName,
            uint pPreprocessing
        ) => T.ExportScene(pScene, pFormatId, pFileName, pPreprocessing);

        [NativeName("aiExportSceneEx")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return ExportSceneEx(
            Scene* pScene,
            sbyte* pFormatId,
            sbyte* pFileName,
            FileIO* pIO,
            uint pPreprocessing
        ) => T.ExportSceneEx(pScene, pFormatId, pFileName, pIO, pPreprocessing);

        [NativeName("aiExportSceneEx")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return ExportSceneEx(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            Ref<sbyte> pFileName,
            Ref<FileIO> pIO,
            uint pPreprocessing
        ) => T.ExportSceneEx(pScene, pFormatId, pFileName, pIO, pPreprocessing);

        [NativeName("aiExportSceneToBlob")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ExportDataBlob* ExportSceneToBlob(
            Scene* pScene,
            sbyte* pFormatId,
            uint pPreprocessing
        ) => T.ExportSceneToBlob(pScene, pFormatId, pPreprocessing);

        [NativeName("aiExportSceneToBlob")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ExportDataBlob> ExportSceneToBlob(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            uint pPreprocessing
        ) => T.ExportSceneToBlob(pScene, pFormatId, pPreprocessing);

        [NativeName("aiFreeScene")]
        [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeScene(Scene* pIn) => T.FreeScene(pIn);

        [NativeName("aiFreeScene")]
        [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeScene(Ref<Scene> pIn) => T.FreeScene(pIn);

        [NativeName("aiGetBranchName")]
        [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> GetBranchName() => T.GetBranchName();

        [NativeName("aiGetBranchName")]
        [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* GetBranchNameRaw() => T.GetBranchNameRaw();

        [NativeName("aiGetCompileFlags")]
        [NativeFunction("assimp", EntryPoint = "aiGetCompileFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetCompileFlags() => T.GetCompileFlags();

        [NativeName("aiGetEmbeddedTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Texture* GetEmbeddedTexture(Scene* pIn, sbyte* filename) =>
            T.GetEmbeddedTexture(pIn, filename);

        [NativeName("aiGetEmbeddedTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<Texture> GetEmbeddedTexture(Ref<Scene> pIn, Ref<sbyte> filename) =>
            T.GetEmbeddedTexture(pIn, filename);

        [NativeName("aiGetErrorString")]
        [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> GetErrorString() => T.GetErrorString();

        [NativeName("aiGetErrorString")]
        [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* GetErrorStringRaw() => T.GetErrorStringRaw();

        [NativeName("aiGetExportFormatCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public nuint GetExportFormatCount() => T.GetExportFormatCount();

        [NativeName("aiGetExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ExportFormatDesc> GetExportFormatDescription(nuint pIndex) =>
            T.GetExportFormatDescription(pIndex);

        [NativeName("aiGetExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ExportFormatDesc* GetExportFormatDescriptionRaw(nuint pIndex) =>
            T.GetExportFormatDescriptionRaw(pIndex);

        [NativeName("aiGetExtensionList")]
        [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetExtensionList(String* szOut) => T.GetExtensionList(szOut);

        [NativeName("aiGetExtensionList")]
        [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetExtensionList(Ref<String> szOut) => T.GetExtensionList(szOut);

        [NativeName("aiGetImporterDesc")]
        [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ImporterDesc* GetImporterDesc(sbyte* extension) => T.GetImporterDesc(extension);

        [NativeName("aiGetImporterDesc")]
        [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ImporterDesc> GetImporterDesc(Ref<sbyte> extension) =>
            T.GetImporterDesc(extension);

        [NativeName("aiGetImportFormatCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public nuint GetImportFormatCount() => T.GetImportFormatCount();

        [NativeName("aiGetImportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ImporterDesc> GetImportFormatDescription(nuint pIndex) =>
            T.GetImportFormatDescription(pIndex);

        [NativeName("aiGetImportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ImporterDesc* GetImportFormatDescriptionRaw(nuint pIndex) =>
            T.GetImportFormatDescriptionRaw(pIndex);

        [NativeName("aiGetLegalString")]
        [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> GetLegalString() => T.GetLegalString();

        [NativeName("aiGetLegalString")]
        [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* GetLegalStringRaw() => T.GetLegalStringRaw();

        [NativeName("aiGetMaterialColor")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialColor(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            System.Numerics.Vector4* pOut
        ) => T.GetMaterialColor(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMaterialColor")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialColor(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<System.Numerics.Vector4> pOut
        ) => T.GetMaterialColor(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMaterialFloatArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialFloatArray(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            float* pOut,
            uint* pMax
        ) => T.GetMaterialFloatArray(pMat, pKey, type, index, pOut, pMax);

        [NativeName("aiGetMaterialFloatArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialFloatArray(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<float> pOut,
            Ref<uint> pMax
        ) => T.GetMaterialFloatArray(pMat, pKey, type, index, pOut, pMax);

        [NativeName("aiGetMaterialIntegerArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialIntegerArray(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            int* pOut,
            uint* pMax
        ) => T.GetMaterialIntegerArray(pMat, pKey, type, index, pOut, pMax);

        [NativeName("aiGetMaterialIntegerArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialIntegerArray(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<int> pOut,
            Ref<uint> pMax
        ) => T.GetMaterialIntegerArray(pMat, pKey, type, index, pOut, pMax);

        [NativeName("aiGetMaterialProperty")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialProperty(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            MaterialProperty** pPropOut
        ) => T.GetMaterialProperty(pMat, pKey, type, index, pPropOut);

        [NativeName("aiGetMaterialProperty")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialProperty(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref2D<MaterialProperty> pPropOut
        ) => T.GetMaterialProperty(pMat, pKey, type, index, pPropOut);

        [NativeName("aiGetMaterialString")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialString(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            String* pOut
        ) => T.GetMaterialString(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMaterialString")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialString(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<String> pOut
        ) => T.GetMaterialString(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMaterialTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialTexture(
            Material* mat,
            TextureType type,
            uint index,
            String* path,
            TextureMapping* mapping = null,
            uint* uvindex = null,
            float* blend = null,
            TextureOp* op = null,
            TextureMapMode* mapmode = null,
            uint* flags = null
        ) =>
            T.GetMaterialTexture(
                mat,
                type,
                index,
                path,
                mapping,
                uvindex,
                blend,
                op,
                mapmode,
                flags
            );

        [NativeName("aiGetMaterialTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialTexture(
            Ref<Material> mat,
            TextureType type,
            uint index,
            Ref<String> path,
            Ref<TextureMapping> mapping = null,
            Ref<uint> uvindex = null,
            Ref<float> blend = null,
            Ref<TextureOp> op = null,
            Ref<TextureMapMode> mapmode = null,
            Ref<uint> flags = null
        ) =>
            T.GetMaterialTexture(
                mat,
                type,
                index,
                path,
                mapping,
                uvindex,
                blend,
                op,
                mapmode,
                flags
            );

        [NativeName("aiGetMaterialTextureCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetMaterialTextureCount(Material* pMat, TextureType type) =>
            T.GetMaterialTextureCount(pMat, type);

        [NativeName("aiGetMaterialTextureCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetMaterialTextureCount(Ref<Material> pMat, TextureType type) =>
            T.GetMaterialTextureCount(pMat, type);

        [NativeName("aiGetMaterialUVTransform")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialUVTransform(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            UVTransform* pOut
        ) => T.GetMaterialUVTransform(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMaterialUVTransform")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Return GetMaterialUVTransform(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<UVTransform> pOut
        ) => T.GetMaterialUVTransform(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMemoryRequirements")]
        [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetMemoryRequirements(Scene* pIn, MemoryInfo* @in) =>
            T.GetMemoryRequirements(pIn, @in);

        [NativeName("aiGetMemoryRequirements")]
        [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetMemoryRequirements(Ref<Scene> pIn, Ref<MemoryInfo> @in) =>
            T.GetMemoryRequirements(pIn, @in);

        [NativeName("aiGetPredefinedLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public LogStream GetPredefinedLogStream(DefaultLogStream pStreams, sbyte* file) =>
            T.GetPredefinedLogStream(pStreams, file);

        [NativeName("aiGetPredefinedLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public LogStream GetPredefinedLogStream(DefaultLogStream pStreams, Ref<sbyte> file) =>
            T.GetPredefinedLogStream(pStreams, file);

        [NativeName("aiGetVersionMajor")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionMajor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetVersionMajor() => T.GetVersionMajor();

        [NativeName("aiGetVersionMinor")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionMinor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetVersionMinor() => T.GetVersionMinor();

        [NativeName("aiGetVersionPatch")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionPatch")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetVersionPatch() => T.GetVersionPatch();

        [NativeName("aiGetVersionRevision")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionRevision")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetVersionRevision() => T.GetVersionRevision();

        [NativeName("aiIdentityMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void IdentityMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat) => T.IdentityMatrix3(mat);

        [NativeName("aiIdentityMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void IdentityMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat) =>
            T.IdentityMatrix3(mat);

        [NativeName("aiIdentityMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void IdentityMatrix4(System.Numerics.Matrix4x4* mat) => T.IdentityMatrix4(mat);

        [NativeName("aiIdentityMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void IdentityMatrix4(Ref<System.Numerics.Matrix4x4> mat) => T.IdentityMatrix4(mat);

        [NativeName("aiImportFile")]
        [NativeFunction("assimp", EntryPoint = "aiImportFile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Scene* ImportFile(sbyte* pFile, uint pFlags) => T.ImportFile(pFile, pFlags);

        [NativeName("aiImportFile")]
        [NativeFunction("assimp", EntryPoint = "aiImportFile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<Scene> ImportFile(Ref<sbyte> pFile, uint pFlags) => T.ImportFile(pFile, pFlags);

        [NativeName("aiImportFileEx")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Scene* ImportFileEx(sbyte* pFile, uint pFlags, FileIO* pFS) =>
            T.ImportFileEx(pFile, pFlags, pFS);

        [NativeName("aiImportFileEx")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<Scene> ImportFileEx(Ref<sbyte> pFile, uint pFlags, Ref<FileIO> pFS) =>
            T.ImportFileEx(pFile, pFlags, pFS);

        [NativeName("aiImportFileExWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Scene* ImportFileExWithProperties(
            sbyte* pFile,
            uint pFlags,
            FileIO* pFS,
            PropertyStore* pProps
        ) => T.ImportFileExWithProperties(pFile, pFlags, pFS, pProps);

        [NativeName("aiImportFileExWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<Scene> ImportFileExWithProperties(
            Ref<sbyte> pFile,
            uint pFlags,
            Ref<FileIO> pFS,
            Ref<PropertyStore> pProps
        ) => T.ImportFileExWithProperties(pFile, pFlags, pFS, pProps);

        [NativeName("aiImportFileFromMemory")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Scene* ImportFileFromMemory(
            sbyte* pBuffer,
            uint pLength,
            uint pFlags,
            sbyte* pHint
        ) => T.ImportFileFromMemory(pBuffer, pLength, pFlags, pHint);

        [NativeName("aiImportFileFromMemory")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<Scene> ImportFileFromMemory(
            Ref<sbyte> pBuffer,
            uint pLength,
            uint pFlags,
            Ref<sbyte> pHint
        ) => T.ImportFileFromMemory(pBuffer, pLength, pFlags, pHint);

        [NativeName("aiImportFileFromMemoryWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Scene* ImportFileFromMemoryWithProperties(
            sbyte* pBuffer,
            uint pLength,
            uint pFlags,
            sbyte* pHint,
            PropertyStore* pProps
        ) => T.ImportFileFromMemoryWithProperties(pBuffer, pLength, pFlags, pHint, pProps);

        [NativeName("aiImportFileFromMemoryWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<Scene> ImportFileFromMemoryWithProperties(
            Ref<sbyte> pBuffer,
            uint pLength,
            uint pFlags,
            Ref<sbyte> pHint,
            Ref<PropertyStore> pProps
        ) => T.ImportFileFromMemoryWithProperties(pBuffer, pLength, pFlags, pHint, pProps);

        [NativeName("aiIsExtensionSupported")]
        [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int IsExtensionSupported(sbyte* szExtension) => T.IsExtensionSupported(szExtension);

        [NativeName("aiIsExtensionSupported")]
        [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int IsExtensionSupported(Ref<sbyte> szExtension) =>
            T.IsExtensionSupported(szExtension);

        [NativeName("aiMatrix3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix3AreEqual(
            Silk.NET.Maths.Matrix3X3<float>* a,
            Silk.NET.Maths.Matrix3X3<float>* b
        ) => T.Matrix3AreEqual(a, b);

        [NativeName("aiMatrix3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix3AreEqual(
            Ref<Silk.NET.Maths.Matrix3X3<float>> a,
            Ref<Silk.NET.Maths.Matrix3X3<float>> b
        ) => T.Matrix3AreEqual(a, b);

        [NativeName("aiMatrix3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix3AreEqualEpsilon(
            Silk.NET.Maths.Matrix3X3<float>* a,
            Silk.NET.Maths.Matrix3X3<float>* b,
            float epsilon
        ) => T.Matrix3AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiMatrix3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix3AreEqualEpsilon(
            Ref<Silk.NET.Maths.Matrix3X3<float>> a,
            Ref<Silk.NET.Maths.Matrix3X3<float>> b,
            float epsilon
        ) => T.Matrix3AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiMatrix3Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Matrix3Determinant(Silk.NET.Maths.Matrix3X3<float>* mat) =>
            T.Matrix3Determinant(mat);

        [NativeName("aiMatrix3Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Matrix3Determinant(Ref<Silk.NET.Maths.Matrix3X3<float>> mat) =>
            T.Matrix3Determinant(mat);

        [NativeName("aiMatrix3FromMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3FromMatrix4(
            Silk.NET.Maths.Matrix3X3<float>* dst,
            System.Numerics.Matrix4x4* mat
        ) => T.Matrix3FromMatrix4(dst, mat);

        [NativeName("aiMatrix3FromMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3FromMatrix4(
            Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
            Ref<System.Numerics.Matrix4x4> mat
        ) => T.Matrix3FromMatrix4(dst, mat);

        [NativeName("aiMatrix3FromQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3FromQuaternion(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            AssimpQuaternion* q
        ) => T.Matrix3FromQuaternion(mat, q);

        [NativeName("aiMatrix3FromQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3FromQuaternion(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<AssimpQuaternion> q
        ) => T.Matrix3FromQuaternion(mat, q);

        [NativeName("aiMatrix3FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3FromRotationAroundAxis(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector3* axis,
            float angle
        ) => T.Matrix3FromRotationAroundAxis(mat, axis, angle);

        [NativeName("aiMatrix3FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3FromRotationAroundAxis(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector3> axis,
            float angle
        ) => T.Matrix3FromRotationAroundAxis(mat, axis, angle);

        [NativeName("aiMatrix3FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3FromTo(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector3* from,
            System.Numerics.Vector3* to
        ) => T.Matrix3FromTo(mat, from, to);

        [NativeName("aiMatrix3FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3FromTo(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector3> from,
            Ref<System.Numerics.Vector3> to
        ) => T.Matrix3FromTo(mat, from, to);

        [NativeName("aiMatrix3Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3Inverse(Silk.NET.Maths.Matrix3X3<float>* mat) => T.Matrix3Inverse(mat);

        [NativeName("aiMatrix3Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3Inverse(Ref<Silk.NET.Maths.Matrix3X3<float>> mat) =>
            T.Matrix3Inverse(mat);

        [NativeName("aiMatrix3RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3RotationZ(Silk.NET.Maths.Matrix3X3<float>* mat, float angle) =>
            T.Matrix3RotationZ(mat, angle);

        [NativeName("aiMatrix3RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3RotationZ(Ref<Silk.NET.Maths.Matrix3X3<float>> mat, float angle) =>
            T.Matrix3RotationZ(mat, angle);

        [NativeName("aiMatrix3Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3Translation(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector2* translation
        ) => T.Matrix3Translation(mat, translation);

        [NativeName("aiMatrix3Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix3Translation(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector2> translation
        ) => T.Matrix3Translation(mat, translation);

        [NativeName("aiMatrix4Add")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4Add(System.Numerics.Matrix4x4* dst, System.Numerics.Matrix4x4* src) =>
            T.Matrix4Add(dst, src);

        [NativeName("aiMatrix4Add")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4Add(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<System.Numerics.Matrix4x4> src
        ) => T.Matrix4Add(dst, src);

        [NativeName("aiMatrix4AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix4AreEqual(System.Numerics.Matrix4x4* a, System.Numerics.Matrix4x4* b) =>
            T.Matrix4AreEqual(a, b);

        [NativeName("aiMatrix4AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix4AreEqual(
            Ref<System.Numerics.Matrix4x4> a,
            Ref<System.Numerics.Matrix4x4> b
        ) => T.Matrix4AreEqual(a, b);

        [NativeName("aiMatrix4AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix4AreEqualEpsilon(
            System.Numerics.Matrix4x4* a,
            System.Numerics.Matrix4x4* b,
            float epsilon
        ) => T.Matrix4AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiMatrix4AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix4AreEqualEpsilon(
            Ref<System.Numerics.Matrix4x4> a,
            Ref<System.Numerics.Matrix4x4> b,
            float epsilon
        ) => T.Matrix4AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4DecomposeIntoScalingAxisAnglePosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            System.Numerics.Vector3* axis,
            float* angle,
            System.Numerics.Vector3* position
        ) => T.Matrix4DecomposeIntoScalingAxisAnglePosition(mat, scaling, axis, angle, position);

        [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4DecomposeIntoScalingAxisAnglePosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<System.Numerics.Vector3> axis,
            Ref<float> angle,
            Ref<System.Numerics.Vector3> position
        ) => T.Matrix4DecomposeIntoScalingAxisAnglePosition(mat, scaling, axis, angle, position);

        [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4DecomposeIntoScalingEulerAnglesPosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            System.Numerics.Vector3* rotation,
            System.Numerics.Vector3* position
        ) => T.Matrix4DecomposeIntoScalingEulerAnglesPosition(mat, scaling, rotation, position);

        [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4DecomposeIntoScalingEulerAnglesPosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<System.Numerics.Vector3> rotation,
            Ref<System.Numerics.Vector3> position
        ) => T.Matrix4DecomposeIntoScalingEulerAnglesPosition(mat, scaling, rotation, position);

        [NativeName("aiMatrix4DecomposeNoScaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4DecomposeNoScaling(
            System.Numerics.Matrix4x4* mat,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        ) => T.Matrix4DecomposeNoScaling(mat, rotation, position);

        [NativeName("aiMatrix4DecomposeNoScaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4DecomposeNoScaling(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        ) => T.Matrix4DecomposeNoScaling(mat, rotation, position);

        [NativeName("aiMatrix4Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Matrix4Determinant(System.Numerics.Matrix4x4* mat) =>
            T.Matrix4Determinant(mat);

        [NativeName("aiMatrix4Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Matrix4Determinant(Ref<System.Numerics.Matrix4x4> mat) =>
            T.Matrix4Determinant(mat);

        [NativeName("aiMatrix4FromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromEulerAngles(
            System.Numerics.Matrix4x4* mat,
            float x,
            float y,
            float z
        ) => T.Matrix4FromEulerAngles(mat, x, y, z);

        [NativeName("aiMatrix4FromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromEulerAngles(
            Ref<System.Numerics.Matrix4x4> mat,
            float x,
            float y,
            float z
        ) => T.Matrix4FromEulerAngles(mat, x, y, z);

        [NativeName("aiMatrix4FromMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromMatrix3(
            System.Numerics.Matrix4x4* dst,
            Silk.NET.Maths.Matrix3X3<float>* mat
        ) => T.Matrix4FromMatrix3(dst, mat);

        [NativeName("aiMatrix4FromMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromMatrix3(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        ) => T.Matrix4FromMatrix3(dst, mat);

        [NativeName("aiMatrix4FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromRotationAroundAxis(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* axis,
            float angle
        ) => T.Matrix4FromRotationAroundAxis(mat, axis, angle);

        [NativeName("aiMatrix4FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromRotationAroundAxis(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> axis,
            float angle
        ) => T.Matrix4FromRotationAroundAxis(mat, axis, angle);

        [NativeName("aiMatrix4FromScalingQuaternionPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromScalingQuaternionPosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        ) => T.Matrix4FromScalingQuaternionPosition(mat, scaling, rotation, position);

        [NativeName("aiMatrix4FromScalingQuaternionPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromScalingQuaternionPosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        ) => T.Matrix4FromScalingQuaternionPosition(mat, scaling, rotation, position);

        [NativeName("aiMatrix4FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromTo(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* from,
            System.Numerics.Vector3* to
        ) => T.Matrix4FromTo(mat, from, to);

        [NativeName("aiMatrix4FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4FromTo(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> from,
            Ref<System.Numerics.Vector3> to
        ) => T.Matrix4FromTo(mat, from, to);

        [NativeName("aiMatrix4Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4Inverse(System.Numerics.Matrix4x4* mat) => T.Matrix4Inverse(mat);

        [NativeName("aiMatrix4Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4Inverse(Ref<System.Numerics.Matrix4x4> mat) => T.Matrix4Inverse(mat);

        [NativeName("aiMatrix4IsIdentity")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix4IsIdentity(System.Numerics.Matrix4x4* mat) => T.Matrix4IsIdentity(mat);

        [NativeName("aiMatrix4IsIdentity")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Matrix4IsIdentity(Ref<System.Numerics.Matrix4x4> mat) =>
            T.Matrix4IsIdentity(mat);

        [NativeName("aiMatrix4RotationX")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4RotationX(System.Numerics.Matrix4x4* mat, float angle) =>
            T.Matrix4RotationX(mat, angle);

        [NativeName("aiMatrix4RotationX")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4RotationX(Ref<System.Numerics.Matrix4x4> mat, float angle) =>
            T.Matrix4RotationX(mat, angle);

        [NativeName("aiMatrix4RotationY")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4RotationY(System.Numerics.Matrix4x4* mat, float angle) =>
            T.Matrix4RotationY(mat, angle);

        [NativeName("aiMatrix4RotationY")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4RotationY(Ref<System.Numerics.Matrix4x4> mat, float angle) =>
            T.Matrix4RotationY(mat, angle);

        [NativeName("aiMatrix4RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4RotationZ(System.Numerics.Matrix4x4* mat, float angle) =>
            T.Matrix4RotationZ(mat, angle);

        [NativeName("aiMatrix4RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4RotationZ(Ref<System.Numerics.Matrix4x4> mat, float angle) =>
            T.Matrix4RotationZ(mat, angle);

        [NativeName("aiMatrix4Scaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4Scaling(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling
        ) => T.Matrix4Scaling(mat, scaling);

        [NativeName("aiMatrix4Scaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4Scaling(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling
        ) => T.Matrix4Scaling(mat, scaling);

        [NativeName("aiMatrix4Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4Translation(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* translation
        ) => T.Matrix4Translation(mat, translation);

        [NativeName("aiMatrix4Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Matrix4Translation(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> translation
        ) => T.Matrix4Translation(mat, translation);

        [NativeName("aiMultiplyMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MultiplyMatrix3(
            Silk.NET.Maths.Matrix3X3<float>* dst,
            Silk.NET.Maths.Matrix3X3<float>* src
        ) => T.MultiplyMatrix3(dst, src);

        [NativeName("aiMultiplyMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MultiplyMatrix3(
            Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
            Ref<Silk.NET.Maths.Matrix3X3<float>> src
        ) => T.MultiplyMatrix3(dst, src);

        [NativeName("aiMultiplyMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MultiplyMatrix4(
            System.Numerics.Matrix4x4* dst,
            System.Numerics.Matrix4x4* src
        ) => T.MultiplyMatrix4(dst, src);

        [NativeName("aiMultiplyMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MultiplyMatrix4(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<System.Numerics.Matrix4x4> src
        ) => T.MultiplyMatrix4(dst, src);

        [NativeName("aiQuaternionAreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int QuaternionAreEqual(AssimpQuaternion* a, AssimpQuaternion* b) =>
            T.QuaternionAreEqual(a, b);

        [NativeName("aiQuaternionAreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int QuaternionAreEqual(Ref<AssimpQuaternion> a, Ref<AssimpQuaternion> b) =>
            T.QuaternionAreEqual(a, b);

        [NativeName("aiQuaternionAreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int QuaternionAreEqualEpsilon(
            AssimpQuaternion* a,
            AssimpQuaternion* b,
            float epsilon
        ) => T.QuaternionAreEqualEpsilon(a, b, epsilon);

        [NativeName("aiQuaternionAreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int QuaternionAreEqualEpsilon(
            Ref<AssimpQuaternion> a,
            Ref<AssimpQuaternion> b,
            float epsilon
        ) => T.QuaternionAreEqualEpsilon(a, b, epsilon);

        [NativeName("aiQuaternionConjugate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionConjugate(AssimpQuaternion* q) => T.QuaternionConjugate(q);

        [NativeName("aiQuaternionConjugate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionConjugate(Ref<AssimpQuaternion> q) => T.QuaternionConjugate(q);

        [NativeName("aiQuaternionFromAxisAngle")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionFromAxisAngle(
            AssimpQuaternion* q,
            System.Numerics.Vector3* axis,
            float angle
        ) => T.QuaternionFromAxisAngle(q, axis, angle);

        [NativeName("aiQuaternionFromAxisAngle")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionFromAxisAngle(
            Ref<AssimpQuaternion> q,
            Ref<System.Numerics.Vector3> axis,
            float angle
        ) => T.QuaternionFromAxisAngle(q, axis, angle);

        [NativeName("aiQuaternionFromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionFromEulerAngles(AssimpQuaternion* q, float x, float y, float z) =>
            T.QuaternionFromEulerAngles(q, x, y, z);

        [NativeName("aiQuaternionFromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionFromEulerAngles(Ref<AssimpQuaternion> q, float x, float y, float z) =>
            T.QuaternionFromEulerAngles(q, x, y, z);

        [NativeName("aiQuaternionFromNormalizedQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionFromNormalizedQuaternion(
            AssimpQuaternion* q,
            System.Numerics.Vector3* normalized
        ) => T.QuaternionFromNormalizedQuaternion(q, normalized);

        [NativeName("aiQuaternionFromNormalizedQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionFromNormalizedQuaternion(
            Ref<AssimpQuaternion> q,
            Ref<System.Numerics.Vector3> normalized
        ) => T.QuaternionFromNormalizedQuaternion(q, normalized);

        [NativeName("aiQuaternionInterpolate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionInterpolate(
            AssimpQuaternion* dst,
            AssimpQuaternion* start,
            AssimpQuaternion* end,
            float factor
        ) => T.QuaternionInterpolate(dst, start, end, factor);

        [NativeName("aiQuaternionInterpolate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionInterpolate(
            Ref<AssimpQuaternion> dst,
            Ref<AssimpQuaternion> start,
            Ref<AssimpQuaternion> end,
            float factor
        ) => T.QuaternionInterpolate(dst, start, end, factor);

        [NativeName("aiQuaternionMultiply")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionMultiply(AssimpQuaternion* dst, AssimpQuaternion* q) =>
            T.QuaternionMultiply(dst, q);

        [NativeName("aiQuaternionMultiply")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionMultiply(Ref<AssimpQuaternion> dst, Ref<AssimpQuaternion> q) =>
            T.QuaternionMultiply(dst, q);

        [NativeName("aiQuaternionNormalize")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionNormalize(AssimpQuaternion* q) => T.QuaternionNormalize(q);

        [NativeName("aiQuaternionNormalize")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void QuaternionNormalize(Ref<AssimpQuaternion> q) => T.QuaternionNormalize(q);

        [NativeName("aiReleaseExportBlob")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReleaseExportBlob(ExportDataBlob* pData) => T.ReleaseExportBlob(pData);

        [NativeName("aiReleaseExportBlob")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReleaseExportBlob(Ref<ExportDataBlob> pData) => T.ReleaseExportBlob(pData);

        [NativeName("aiReleaseExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReleaseExportFormatDescription(ExportFormatDesc* desc) =>
            T.ReleaseExportFormatDescription(desc);

        [NativeName("aiReleaseExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReleaseExportFormatDescription(Ref<ExportFormatDesc> desc) =>
            T.ReleaseExportFormatDescription(desc);

        [NativeName("aiReleaseImport")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReleaseImport(Scene* pScene) => T.ReleaseImport(pScene);

        [NativeName("aiReleaseImport")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReleaseImport(Ref<Scene> pScene) => T.ReleaseImport(pScene);

        [NativeName("aiReleasePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReleasePropertyStore(PropertyStore* p) => T.ReleasePropertyStore(p);

        [NativeName("aiReleasePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReleasePropertyStore(Ref<PropertyStore> p) => T.ReleasePropertyStore(p);

        [NativeName("aiSetImportPropertyFloat")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetImportPropertyFloat(PropertyStore* store, sbyte* szName, float value) =>
            T.SetImportPropertyFloat(store, szName, value);

        [NativeName("aiSetImportPropertyFloat")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetImportPropertyFloat(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            float value
        ) => T.SetImportPropertyFloat(store, szName, value);

        [NativeName("aiSetImportPropertyInteger")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetImportPropertyInteger(PropertyStore* store, sbyte* szName, int value) =>
            T.SetImportPropertyInteger(store, szName, value);

        [NativeName("aiSetImportPropertyInteger")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetImportPropertyInteger(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            int value
        ) => T.SetImportPropertyInteger(store, szName, value);

        [NativeName("aiSetImportPropertyMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetImportPropertyMatrix(
            PropertyStore* store,
            sbyte* szName,
            System.Numerics.Matrix4x4* mat
        ) => T.SetImportPropertyMatrix(store, szName, mat);

        [NativeName("aiSetImportPropertyMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetImportPropertyMatrix(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            Ref<System.Numerics.Matrix4x4> mat
        ) => T.SetImportPropertyMatrix(store, szName, mat);

        [NativeName("aiSetImportPropertyString")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetImportPropertyString(PropertyStore* store, sbyte* szName, String* st) =>
            T.SetImportPropertyString(store, szName, st);

        [NativeName("aiSetImportPropertyString")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetImportPropertyString(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            Ref<String> st
        ) => T.SetImportPropertyString(store, szName, st);

        [NativeName("aiTextureTypeToString")]
        [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> TextureTypeToString(TextureType @in) => T.TextureTypeToString(@in);

        [NativeName("aiTextureTypeToString")]
        [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* TextureTypeToStringRaw(TextureType @in) => T.TextureTypeToStringRaw(@in);

        [NativeName("aiTransformVecByMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TransformVecByMatrix3(
            System.Numerics.Vector3* vec,
            Silk.NET.Maths.Matrix3X3<float>* mat
        ) => T.TransformVecByMatrix3(vec, mat);

        [NativeName("aiTransformVecByMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TransformVecByMatrix3(
            Ref<System.Numerics.Vector3> vec,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        ) => T.TransformVecByMatrix3(vec, mat);

        [NativeName("aiTransformVecByMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TransformVecByMatrix4(
            System.Numerics.Vector3* vec,
            System.Numerics.Matrix4x4* mat
        ) => T.TransformVecByMatrix4(vec, mat);

        [NativeName("aiTransformVecByMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TransformVecByMatrix4(
            Ref<System.Numerics.Vector3> vec,
            Ref<System.Numerics.Matrix4x4> mat
        ) => T.TransformVecByMatrix4(vec, mat);

        [NativeName("aiTransposeMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TransposeMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat) =>
            T.TransposeMatrix3(mat);

        [NativeName("aiTransposeMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TransposeMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat) =>
            T.TransposeMatrix3(mat);

        [NativeName("aiTransposeMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TransposeMatrix4(System.Numerics.Matrix4x4* mat) => T.TransposeMatrix4(mat);

        [NativeName("aiTransposeMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TransposeMatrix4(Ref<System.Numerics.Matrix4x4> mat) => T.TransposeMatrix4(mat);

        [NativeName("aiVector2Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Add(System.Numerics.Vector2* dst, System.Numerics.Vector2* src) =>
            T.Vector2Add(dst, src);

        [NativeName("aiVector2Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Add(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> src
        ) => T.Vector2Add(dst, src);

        [NativeName("aiVector2AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector2AreEqual(System.Numerics.Vector2* a, System.Numerics.Vector2* b) =>
            T.Vector2AreEqual(a, b);

        [NativeName("aiVector2AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector2AreEqual(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b
        ) => T.Vector2AreEqual(a, b);

        [NativeName("aiVector2AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector2AreEqualEpsilon(
            System.Numerics.Vector2* a,
            System.Numerics.Vector2* b,
            float epsilon
        ) => T.Vector2AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiVector2AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector2AreEqualEpsilon(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b,
            float epsilon
        ) => T.Vector2AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiVector2DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2DivideByScalar(System.Numerics.Vector2* dst, float s) =>
            T.Vector2DivideByScalar(dst, s);

        [NativeName("aiVector2DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2DivideByScalar(Ref<System.Numerics.Vector2> dst, float s) =>
            T.Vector2DivideByScalar(dst, s);

        [NativeName("aiVector2DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2DivideByVector(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* v
        ) => T.Vector2DivideByVector(dst, v);

        [NativeName("aiVector2DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2DivideByVector(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> v
        ) => T.Vector2DivideByVector(dst, v);

        [NativeName("aiVector2DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector2DotProduct(System.Numerics.Vector2* a, System.Numerics.Vector2* b) =>
            T.Vector2DotProduct(a, b);

        [NativeName("aiVector2DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector2DotProduct(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b
        ) => T.Vector2DotProduct(a, b);

        [NativeName("aiVector2Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector2Length(System.Numerics.Vector2* v) => T.Vector2Length(v);

        [NativeName("aiVector2Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector2Length(Ref<System.Numerics.Vector2> v) => T.Vector2Length(v);

        [NativeName("aiVector2Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Negate(System.Numerics.Vector2* dst) => T.Vector2Negate(dst);

        [NativeName("aiVector2Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Negate(Ref<System.Numerics.Vector2> dst) => T.Vector2Negate(dst);

        [NativeName("aiVector2Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Normalize(System.Numerics.Vector2* v) => T.Vector2Normalize(v);

        [NativeName("aiVector2Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Normalize(Ref<System.Numerics.Vector2> v) => T.Vector2Normalize(v);

        [NativeName("aiVector2Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Scale(System.Numerics.Vector2* dst, float s) => T.Vector2Scale(dst, s);

        [NativeName("aiVector2Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Scale(Ref<System.Numerics.Vector2> dst, float s) =>
            T.Vector2Scale(dst, s);

        [NativeName("aiVector2SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector2SquareLength(System.Numerics.Vector2* v) => T.Vector2SquareLength(v);

        [NativeName("aiVector2SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector2SquareLength(Ref<System.Numerics.Vector2> v) =>
            T.Vector2SquareLength(v);

        [NativeName("aiVector2Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Subtract(System.Numerics.Vector2* dst, System.Numerics.Vector2* src) =>
            T.Vector2Subtract(dst, src);

        [NativeName("aiVector2Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2Subtract(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> src
        ) => T.Vector2Subtract(dst, src);

        [NativeName("aiVector2SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2SymMul(System.Numerics.Vector2* dst, System.Numerics.Vector2* other) =>
            T.Vector2SymMul(dst, other);

        [NativeName("aiVector2SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector2SymMul(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> other
        ) => T.Vector2SymMul(dst, other);

        [NativeName("aiVector3Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Add(System.Numerics.Vector3* dst, System.Numerics.Vector3* src) =>
            T.Vector3Add(dst, src);

        [NativeName("aiVector3Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Add(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> src
        ) => T.Vector3Add(dst, src);

        [NativeName("aiVector3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector3AreEqual(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
            T.Vector3AreEqual(a, b);

        [NativeName("aiVector3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector3AreEqual(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        ) => T.Vector3AreEqual(a, b);

        [NativeName("aiVector3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector3AreEqualEpsilon(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b,
            float epsilon
        ) => T.Vector3AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiVector3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector3AreEqualEpsilon(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b,
            float epsilon
        ) => T.Vector3AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiVector3CrossProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3CrossProduct(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        ) => T.Vector3CrossProduct(dst, a, b);

        [NativeName("aiVector3CrossProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3CrossProduct(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        ) => T.Vector3CrossProduct(dst, a, b);

        [NativeName("aiVector3DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3DivideByScalar(System.Numerics.Vector3* dst, float s) =>
            T.Vector3DivideByScalar(dst, s);

        [NativeName("aiVector3DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3DivideByScalar(Ref<System.Numerics.Vector3> dst, float s) =>
            T.Vector3DivideByScalar(dst, s);

        [NativeName("aiVector3DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3DivideByVector(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* v
        ) => T.Vector3DivideByVector(dst, v);

        [NativeName("aiVector3DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3DivideByVector(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> v
        ) => T.Vector3DivideByVector(dst, v);

        [NativeName("aiVector3DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector3DotProduct(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
            T.Vector3DotProduct(a, b);

        [NativeName("aiVector3DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector3DotProduct(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        ) => T.Vector3DotProduct(a, b);

        [NativeName("aiVector3Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector3Length(System.Numerics.Vector3* v) => T.Vector3Length(v);

        [NativeName("aiVector3Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector3Length(Ref<System.Numerics.Vector3> v) => T.Vector3Length(v);

        [NativeName("aiVector3LessThan")]
        [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector3LessThan(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
            T.Vector3LessThan(a, b);

        [NativeName("aiVector3LessThan")]
        [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int Vector3LessThan(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        ) => T.Vector3LessThan(a, b);

        [NativeName("aiVector3Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Negate(System.Numerics.Vector3* dst) => T.Vector3Negate(dst);

        [NativeName("aiVector3Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Negate(Ref<System.Numerics.Vector3> dst) => T.Vector3Negate(dst);

        [NativeName("aiVector3Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Normalize(System.Numerics.Vector3* v) => T.Vector3Normalize(v);

        [NativeName("aiVector3Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Normalize(Ref<System.Numerics.Vector3> v) => T.Vector3Normalize(v);

        [NativeName("aiVector3NormalizeSafe")]
        [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3NormalizeSafe(System.Numerics.Vector3* v) => T.Vector3NormalizeSafe(v);

        [NativeName("aiVector3NormalizeSafe")]
        [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3NormalizeSafe(Ref<System.Numerics.Vector3> v) =>
            T.Vector3NormalizeSafe(v);

        [NativeName("aiVector3RotateByQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3RotateByQuaternion(System.Numerics.Vector3* v, AssimpQuaternion* q) =>
            T.Vector3RotateByQuaternion(v, q);

        [NativeName("aiVector3RotateByQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3RotateByQuaternion(
            Ref<System.Numerics.Vector3> v,
            Ref<AssimpQuaternion> q
        ) => T.Vector3RotateByQuaternion(v, q);

        [NativeName("aiVector3Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Scale(System.Numerics.Vector3* dst, float s) => T.Vector3Scale(dst, s);

        [NativeName("aiVector3Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Scale(Ref<System.Numerics.Vector3> dst, float s) =>
            T.Vector3Scale(dst, s);

        [NativeName("aiVector3SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector3SquareLength(System.Numerics.Vector3* v) => T.Vector3SquareLength(v);

        [NativeName("aiVector3SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float Vector3SquareLength(Ref<System.Numerics.Vector3> v) =>
            T.Vector3SquareLength(v);

        [NativeName("aiVector3Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Subtract(System.Numerics.Vector3* dst, System.Numerics.Vector3* src) =>
            T.Vector3Subtract(dst, src);

        [NativeName("aiVector3Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3Subtract(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> src
        ) => T.Vector3Subtract(dst, src);

        [NativeName("aiVector3SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3SymMul(System.Numerics.Vector3* dst, System.Numerics.Vector3* other) =>
            T.Vector3SymMul(dst, other);

        [NativeName("aiVector3SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void Vector3SymMul(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> other
        ) => T.Vector3SymMul(dst, other);
    }

    public partial class ThisThread
    {
        [NativeName("aiApplyPostProcessing")]
        [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Scene* ApplyPostProcessing(Scene* pScene, uint pFlags) =>
            Underlying.Value!.ApplyPostProcessing(pScene, pFlags);

        [NativeName("aiApplyPostProcessing")]
        [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ApplyPostProcessing(Ref<Scene> pScene, uint pFlags)
        {
            fixed (Scene* __dsl_pScene = pScene)
            {
                return (Scene*)ApplyPostProcessing(__dsl_pScene, pFlags);
            }
        }

        [NativeName("aiAttachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void AttachLogStream(LogStream* stream) =>
            Underlying.Value!.AttachLogStream(stream);

        [NativeName("aiAttachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void AttachLogStream(Ref<LogStream> stream)
        {
            fixed (LogStream* __dsl_stream = stream)
            {
                AttachLogStream(__dsl_stream);
            }
        }

        [NativeName("aiCopyScene")]
        [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CopyScene(Scene* pIn, Scene** pOut) =>
            Underlying.Value!.CopyScene(pIn, pOut);

        [NativeName("aiCopyScene")]
        [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CopyScene(Ref<Scene> pIn, Ref2D<Scene> pOut)
        {
            fixed (Scene** __dsl_pOut = pOut)
            fixed (Scene* __dsl_pIn = pIn)
            {
                CopyScene(__dsl_pIn, __dsl_pOut);
            }
        }

        [NativeName("aiCreatePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<PropertyStore> CreatePropertyStore() =>
            Underlying.Value!.CreatePropertyStore();

        [NativeName("aiCreatePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static PropertyStore* CreatePropertyStoreRaw() =>
            Underlying.Value!.CreatePropertyStoreRaw();

        [NativeName("aiCreateQuaternionFromMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CreateQuaternionFromMatrix(
            AssimpQuaternion* quat,
            Silk.NET.Maths.Matrix3X3<float>* mat
        ) => Underlying.Value!.CreateQuaternionFromMatrix(quat, mat);

        [NativeName("aiCreateQuaternionFromMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CreateQuaternionFromMatrix(
            Ref<AssimpQuaternion> quat,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            fixed (AssimpQuaternion* __dsl_quat = quat)
            {
                CreateQuaternionFromMatrix(__dsl_quat, __dsl_mat);
            }
        }

        [NativeName("aiDecomposeMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DecomposeMatrix(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        ) => Underlying.Value!.DecomposeMatrix(mat, scaling, rotation, position);

        [NativeName("aiDecomposeMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DecomposeMatrix(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (AssimpQuaternion* __dsl_rotation = rotation)
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                DecomposeMatrix(__dsl_mat, __dsl_scaling, __dsl_rotation, __dsl_position);
            }
        }

        [NativeName("aiDetachAllLogStreams")]
        [NativeFunction("assimp", EntryPoint = "aiDetachAllLogStreams")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DetachAllLogStreams() => Underlying.Value!.DetachAllLogStreams();

        [NativeName("aiDetachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return DetachLogStream(LogStream* stream) =>
            Underlying.Value!.DetachLogStream(stream);

        [NativeName("aiDetachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return DetachLogStream(Ref<LogStream> stream)
        {
            fixed (LogStream* __dsl_stream = stream)
            {
                return (Return)DetachLogStream(__dsl_stream);
            }
        }

        [NativeName("aiEnableVerboseLogging")]
        [NativeFunction("assimp", EntryPoint = "aiEnableVerboseLogging")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void EnableVerboseLogging(int d) => Underlying.Value!.EnableVerboseLogging(d);

        [NativeName("aiExportScene")]
        [NativeFunction("assimp", EntryPoint = "aiExportScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return ExportScene(
            Scene* pScene,
            sbyte* pFormatId,
            sbyte* pFileName,
            uint pPreprocessing
        ) => Underlying.Value!.ExportScene(pScene, pFormatId, pFileName, pPreprocessing);

        [NativeName("aiExportScene")]
        [NativeFunction("assimp", EntryPoint = "aiExportScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return ExportScene(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            Ref<sbyte> pFileName,
            uint pPreprocessing
        )
        {
            fixed (sbyte* __dsl_pFileName = pFileName)
            fixed (sbyte* __dsl_pFormatId = pFormatId)
            fixed (Scene* __dsl_pScene = pScene)
            {
                return (Return)ExportScene(
                    __dsl_pScene,
                    __dsl_pFormatId,
                    __dsl_pFileName,
                    pPreprocessing
                );
            }
        }

        [NativeName("aiExportSceneEx")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return ExportSceneEx(
            Scene* pScene,
            sbyte* pFormatId,
            sbyte* pFileName,
            FileIO* pIO,
            uint pPreprocessing
        ) => Underlying.Value!.ExportSceneEx(pScene, pFormatId, pFileName, pIO, pPreprocessing);

        [NativeName("aiExportSceneEx")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return ExportSceneEx(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            Ref<sbyte> pFileName,
            Ref<FileIO> pIO,
            uint pPreprocessing
        )
        {
            fixed (FileIO* __dsl_pIO = pIO)
            fixed (sbyte* __dsl_pFileName = pFileName)
            fixed (sbyte* __dsl_pFormatId = pFormatId)
            fixed (Scene* __dsl_pScene = pScene)
            {
                return (Return)ExportSceneEx(
                    __dsl_pScene,
                    __dsl_pFormatId,
                    __dsl_pFileName,
                    __dsl_pIO,
                    pPreprocessing
                );
            }
        }

        [NativeName("aiExportSceneToBlob")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ExportDataBlob* ExportSceneToBlob(
            Scene* pScene,
            sbyte* pFormatId,
            uint pPreprocessing
        ) => Underlying.Value!.ExportSceneToBlob(pScene, pFormatId, pPreprocessing);

        [NativeName("aiExportSceneToBlob")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ExportDataBlob> ExportSceneToBlob(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            uint pPreprocessing
        )
        {
            fixed (sbyte* __dsl_pFormatId = pFormatId)
            fixed (Scene* __dsl_pScene = pScene)
            {
                return (ExportDataBlob*)ExportSceneToBlob(
                    __dsl_pScene,
                    __dsl_pFormatId,
                    pPreprocessing
                );
            }
        }

        [NativeName("aiFreeScene")]
        [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeScene(Scene* pIn) => Underlying.Value!.FreeScene(pIn);

        [NativeName("aiFreeScene")]
        [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeScene(Ref<Scene> pIn)
        {
            fixed (Scene* __dsl_pIn = pIn)
            {
                FreeScene(__dsl_pIn);
            }
        }

        [NativeName("aiGetBranchName")]
        [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> GetBranchName() => Underlying.Value!.GetBranchName();

        [NativeName("aiGetBranchName")]
        [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* GetBranchNameRaw() => Underlying.Value!.GetBranchNameRaw();

        [NativeName("aiGetCompileFlags")]
        [NativeFunction("assimp", EntryPoint = "aiGetCompileFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetCompileFlags() => Underlying.Value!.GetCompileFlags();

        [NativeName("aiGetEmbeddedTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Texture* GetEmbeddedTexture(Scene* pIn, sbyte* filename) =>
            Underlying.Value!.GetEmbeddedTexture(pIn, filename);

        [NativeName("aiGetEmbeddedTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Texture> GetEmbeddedTexture(Ref<Scene> pIn, Ref<sbyte> filename)
        {
            fixed (sbyte* __dsl_filename = filename)
            fixed (Scene* __dsl_pIn = pIn)
            {
                return (Texture*)GetEmbeddedTexture(__dsl_pIn, __dsl_filename);
            }
        }

        [NativeName("aiGetErrorString")]
        [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> GetErrorString() => Underlying.Value!.GetErrorString();

        [NativeName("aiGetErrorString")]
        [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* GetErrorStringRaw() => Underlying.Value!.GetErrorStringRaw();

        [NativeName("aiGetExportFormatCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static nuint GetExportFormatCount() => Underlying.Value!.GetExportFormatCount();

        [NativeName("aiGetExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ExportFormatDesc> GetExportFormatDescription(nuint pIndex) =>
            Underlying.Value!.GetExportFormatDescription(pIndex);

        [NativeName("aiGetExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ExportFormatDesc* GetExportFormatDescriptionRaw(nuint pIndex) =>
            Underlying.Value!.GetExportFormatDescriptionRaw(pIndex);

        [NativeName("aiGetExtensionList")]
        [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetExtensionList(String* szOut) =>
            Underlying.Value!.GetExtensionList(szOut);

        [NativeName("aiGetExtensionList")]
        [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetExtensionList(Ref<String> szOut)
        {
            fixed (String* __dsl_szOut = szOut)
            {
                GetExtensionList(__dsl_szOut);
            }
        }

        [NativeName("aiGetImporterDesc")]
        [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ImporterDesc* GetImporterDesc(sbyte* extension) =>
            Underlying.Value!.GetImporterDesc(extension);

        [NativeName("aiGetImporterDesc")]
        [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ImporterDesc> GetImporterDesc(Ref<sbyte> extension)
        {
            fixed (sbyte* __dsl_extension = extension)
            {
                return (ImporterDesc*)GetImporterDesc(__dsl_extension);
            }
        }

        [NativeName("aiGetImportFormatCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static nuint GetImportFormatCount() => Underlying.Value!.GetImportFormatCount();

        [NativeName("aiGetImportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ImporterDesc> GetImportFormatDescription(nuint pIndex) =>
            Underlying.Value!.GetImportFormatDescription(pIndex);

        [NativeName("aiGetImportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ImporterDesc* GetImportFormatDescriptionRaw(nuint pIndex) =>
            Underlying.Value!.GetImportFormatDescriptionRaw(pIndex);

        [NativeName("aiGetLegalString")]
        [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> GetLegalString() => Underlying.Value!.GetLegalString();

        [NativeName("aiGetLegalString")]
        [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* GetLegalStringRaw() => Underlying.Value!.GetLegalStringRaw();

        [NativeName("aiGetMaterialColor")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialColor(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            System.Numerics.Vector4* pOut
        ) => Underlying.Value!.GetMaterialColor(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMaterialColor")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialColor(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<System.Numerics.Vector4> pOut
        )
        {
            fixed (System.Numerics.Vector4* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialColor(__dsl_pMat, __dsl_pKey, type, index, __dsl_pOut);
            }
        }

        [NativeName("aiGetMaterialFloatArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialFloatArray(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            float* pOut,
            uint* pMax
        ) => Underlying.Value!.GetMaterialFloatArray(pMat, pKey, type, index, pOut, pMax);

        [NativeName("aiGetMaterialFloatArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialFloatArray(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<float> pOut,
            Ref<uint> pMax
        )
        {
            fixed (uint* __dsl_pMax = pMax)
            fixed (float* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialFloatArray(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut,
                    __dsl_pMax
                );
            }
        }

        [NativeName("aiGetMaterialIntegerArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialIntegerArray(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            int* pOut,
            uint* pMax
        ) => Underlying.Value!.GetMaterialIntegerArray(pMat, pKey, type, index, pOut, pMax);

        [NativeName("aiGetMaterialIntegerArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialIntegerArray(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<int> pOut,
            Ref<uint> pMax
        )
        {
            fixed (uint* __dsl_pMax = pMax)
            fixed (int* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialIntegerArray(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut,
                    __dsl_pMax
                );
            }
        }

        [NativeName("aiGetMaterialProperty")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialProperty(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            MaterialProperty** pPropOut
        ) => Underlying.Value!.GetMaterialProperty(pMat, pKey, type, index, pPropOut);

        [NativeName("aiGetMaterialProperty")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialProperty(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref2D<MaterialProperty> pPropOut
        )
        {
            fixed (MaterialProperty** __dsl_pPropOut = pPropOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialProperty(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pPropOut
                );
            }
        }

        [NativeName("aiGetMaterialString")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialString(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            String* pOut
        ) => Underlying.Value!.GetMaterialString(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMaterialString")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialString(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<String> pOut
        )
        {
            fixed (String* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialString(__dsl_pMat, __dsl_pKey, type, index, __dsl_pOut);
            }
        }

        [NativeName("aiGetMaterialTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialTexture(
            Material* mat,
            TextureType type,
            uint index,
            String* path,
            TextureMapping* mapping = null,
            uint* uvindex = null,
            float* blend = null,
            TextureOp* op = null,
            TextureMapMode* mapmode = null,
            uint* flags = null
        ) =>
            Underlying.Value!.GetMaterialTexture(
                mat,
                type,
                index,
                path,
                mapping,
                uvindex,
                blend,
                op,
                mapmode,
                flags
            );

        [NativeName("aiGetMaterialTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialTexture(
            Ref<Material> mat,
            TextureType type,
            uint index,
            Ref<String> path,
            Ref<TextureMapping> mapping = null,
            Ref<uint> uvindex = null,
            Ref<float> blend = null,
            Ref<TextureOp> op = null,
            Ref<TextureMapMode> mapmode = null,
            Ref<uint> flags = null
        )
        {
            fixed (uint* __dsl_flags = flags)
            fixed (TextureMapMode* __dsl_mapmode = mapmode)
            fixed (TextureOp* __dsl_op = op)
            fixed (float* __dsl_blend = blend)
            fixed (uint* __dsl_uvindex = uvindex)
            fixed (TextureMapping* __dsl_mapping = mapping)
            fixed (String* __dsl_path = path)
            fixed (Material* __dsl_mat = mat)
            {
                return (Return)GetMaterialTexture(
                    __dsl_mat,
                    type,
                    index,
                    __dsl_path,
                    __dsl_mapping,
                    __dsl_uvindex,
                    __dsl_blend,
                    __dsl_op,
                    __dsl_mapmode,
                    __dsl_flags
                );
            }
        }

        [NativeName("aiGetMaterialTextureCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetMaterialTextureCount(Material* pMat, TextureType type) =>
            Underlying.Value!.GetMaterialTextureCount(pMat, type);

        [NativeName("aiGetMaterialTextureCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetMaterialTextureCount(Ref<Material> pMat, TextureType type)
        {
            fixed (Material* __dsl_pMat = pMat)
            {
                return (uint)GetMaterialTextureCount(__dsl_pMat, type);
            }
        }

        [NativeName("aiGetMaterialUVTransform")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialUVTransform(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            UVTransform* pOut
        ) => Underlying.Value!.GetMaterialUVTransform(pMat, pKey, type, index, pOut);

        [NativeName("aiGetMaterialUVTransform")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Return GetMaterialUVTransform(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<UVTransform> pOut
        )
        {
            fixed (UVTransform* __dsl_pOut = pOut)
            fixed (sbyte* __dsl_pKey = pKey)
            fixed (Material* __dsl_pMat = pMat)
            {
                return (Return)GetMaterialUVTransform(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut
                );
            }
        }

        [NativeName("aiGetMemoryRequirements")]
        [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryRequirements(Scene* pIn, MemoryInfo* @in) =>
            Underlying.Value!.GetMemoryRequirements(pIn, @in);

        [NativeName("aiGetMemoryRequirements")]
        [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryRequirements(Ref<Scene> pIn, Ref<MemoryInfo> @in)
        {
            fixed (MemoryInfo* __dsl_in = @in)
            fixed (Scene* __dsl_pIn = pIn)
            {
                GetMemoryRequirements(__dsl_pIn, __dsl_in);
            }
        }

        [NativeName("aiGetPredefinedLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static LogStream GetPredefinedLogStream(DefaultLogStream pStreams, sbyte* file) =>
            Underlying.Value!.GetPredefinedLogStream(pStreams, file);

        [NativeName("aiGetPredefinedLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static LogStream GetPredefinedLogStream(DefaultLogStream pStreams, Ref<sbyte> file)
        {
            fixed (sbyte* __dsl_file = file)
            {
                return (LogStream)GetPredefinedLogStream(pStreams, __dsl_file);
            }
        }

        [NativeName("aiGetVersionMajor")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionMajor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetVersionMajor() => Underlying.Value!.GetVersionMajor();

        [NativeName("aiGetVersionMinor")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionMinor")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetVersionMinor() => Underlying.Value!.GetVersionMinor();

        [NativeName("aiGetVersionPatch")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionPatch")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetVersionPatch() => Underlying.Value!.GetVersionPatch();

        [NativeName("aiGetVersionRevision")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionRevision")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetVersionRevision() => Underlying.Value!.GetVersionRevision();

        [NativeName("aiIdentityMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void IdentityMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat) =>
            Underlying.Value!.IdentityMatrix3(mat);

        [NativeName("aiIdentityMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void IdentityMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                IdentityMatrix3(__dsl_mat);
            }
        }

        [NativeName("aiIdentityMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void IdentityMatrix4(System.Numerics.Matrix4x4* mat) =>
            Underlying.Value!.IdentityMatrix4(mat);

        [NativeName("aiIdentityMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void IdentityMatrix4(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                IdentityMatrix4(__dsl_mat);
            }
        }

        [NativeName("aiImportFile")]
        [NativeFunction("assimp", EntryPoint = "aiImportFile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Scene* ImportFile(sbyte* pFile, uint pFlags) =>
            Underlying.Value!.ImportFile(pFile, pFlags);

        [NativeName("aiImportFile")]
        [NativeFunction("assimp", EntryPoint = "aiImportFile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFile(Ref<sbyte> pFile, uint pFlags)
        {
            fixed (sbyte* __dsl_pFile = pFile)
            {
                return (Scene*)ImportFile(__dsl_pFile, pFlags);
            }
        }

        [NativeName("aiImportFileEx")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Scene* ImportFileEx(sbyte* pFile, uint pFlags, FileIO* pFS) =>
            Underlying.Value!.ImportFileEx(pFile, pFlags, pFS);

        [NativeName("aiImportFileEx")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFileEx(Ref<sbyte> pFile, uint pFlags, Ref<FileIO> pFS)
        {
            fixed (FileIO* __dsl_pFS = pFS)
            fixed (sbyte* __dsl_pFile = pFile)
            {
                return (Scene*)ImportFileEx(__dsl_pFile, pFlags, __dsl_pFS);
            }
        }

        [NativeName("aiImportFileExWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Scene* ImportFileExWithProperties(
            sbyte* pFile,
            uint pFlags,
            FileIO* pFS,
            PropertyStore* pProps
        ) => Underlying.Value!.ImportFileExWithProperties(pFile, pFlags, pFS, pProps);

        [NativeName("aiImportFileExWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFileExWithProperties(
            Ref<sbyte> pFile,
            uint pFlags,
            Ref<FileIO> pFS,
            Ref<PropertyStore> pProps
        )
        {
            fixed (PropertyStore* __dsl_pProps = pProps)
            fixed (FileIO* __dsl_pFS = pFS)
            fixed (sbyte* __dsl_pFile = pFile)
            {
                return (Scene*)ImportFileExWithProperties(
                    __dsl_pFile,
                    pFlags,
                    __dsl_pFS,
                    __dsl_pProps
                );
            }
        }

        [NativeName("aiImportFileFromMemory")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Scene* ImportFileFromMemory(
            sbyte* pBuffer,
            uint pLength,
            uint pFlags,
            sbyte* pHint
        ) => Underlying.Value!.ImportFileFromMemory(pBuffer, pLength, pFlags, pHint);

        [NativeName("aiImportFileFromMemory")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFileFromMemory(
            Ref<sbyte> pBuffer,
            uint pLength,
            uint pFlags,
            Ref<sbyte> pHint
        )
        {
            fixed (sbyte* __dsl_pHint = pHint)
            fixed (sbyte* __dsl_pBuffer = pBuffer)
            {
                return (Scene*)ImportFileFromMemory(__dsl_pBuffer, pLength, pFlags, __dsl_pHint);
            }
        }

        [NativeName("aiImportFileFromMemoryWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Scene* ImportFileFromMemoryWithProperties(
            sbyte* pBuffer,
            uint pLength,
            uint pFlags,
            sbyte* pHint,
            PropertyStore* pProps
        ) =>
            Underlying.Value!.ImportFileFromMemoryWithProperties(
                pBuffer,
                pLength,
                pFlags,
                pHint,
                pProps
            );

        [NativeName("aiImportFileFromMemoryWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Scene> ImportFileFromMemoryWithProperties(
            Ref<sbyte> pBuffer,
            uint pLength,
            uint pFlags,
            Ref<sbyte> pHint,
            Ref<PropertyStore> pProps
        )
        {
            fixed (PropertyStore* __dsl_pProps = pProps)
            fixed (sbyte* __dsl_pHint = pHint)
            fixed (sbyte* __dsl_pBuffer = pBuffer)
            {
                return (Scene*)ImportFileFromMemoryWithProperties(
                    __dsl_pBuffer,
                    pLength,
                    pFlags,
                    __dsl_pHint,
                    __dsl_pProps
                );
            }
        }

        [NativeName("aiIsExtensionSupported")]
        [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int IsExtensionSupported(sbyte* szExtension) =>
            Underlying.Value!.IsExtensionSupported(szExtension);

        [NativeName("aiIsExtensionSupported")]
        [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int IsExtensionSupported(Ref<sbyte> szExtension)
        {
            fixed (sbyte* __dsl_szExtension = szExtension)
            {
                return (int)IsExtensionSupported(__dsl_szExtension);
            }
        }

        [NativeName("aiMatrix3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix3AreEqual(
            Silk.NET.Maths.Matrix3X3<float>* a,
            Silk.NET.Maths.Matrix3X3<float>* b
        ) => Underlying.Value!.Matrix3AreEqual(a, b);

        [NativeName("aiMatrix3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix3AreEqual(
            Ref<Silk.NET.Maths.Matrix3X3<float>> a,
            Ref<Silk.NET.Maths.Matrix3X3<float>> b
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_b = b)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_a = a)
            {
                return (int)Matrix3AreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiMatrix3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix3AreEqualEpsilon(
            Silk.NET.Maths.Matrix3X3<float>* a,
            Silk.NET.Maths.Matrix3X3<float>* b,
            float epsilon
        ) => Underlying.Value!.Matrix3AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiMatrix3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix3AreEqualEpsilon(
            Ref<Silk.NET.Maths.Matrix3X3<float>> a,
            Ref<Silk.NET.Maths.Matrix3X3<float>> b,
            float epsilon
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_b = b)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_a = a)
            {
                return (int)Matrix3AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiMatrix3Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Matrix3Determinant(Silk.NET.Maths.Matrix3X3<float>* mat) =>
            Underlying.Value!.Matrix3Determinant(mat);

        [NativeName("aiMatrix3Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Matrix3Determinant(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                return (float)Matrix3Determinant(__dsl_mat);
            }
        }

        [NativeName("aiMatrix3FromMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromMatrix4(
            Silk.NET.Maths.Matrix3X3<float>* dst,
            System.Numerics.Matrix4x4* mat
        ) => Underlying.Value!.Matrix3FromMatrix4(dst, mat);

        [NativeName("aiMatrix3FromMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromMatrix4(
            Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
            Ref<System.Numerics.Matrix4x4> mat
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_dst = dst)
            {
                Matrix3FromMatrix4(__dsl_dst, __dsl_mat);
            }
        }

        [NativeName("aiMatrix3FromQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromQuaternion(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            AssimpQuaternion* q
        ) => Underlying.Value!.Matrix3FromQuaternion(mat, q);

        [NativeName("aiMatrix3FromQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromQuaternion(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<AssimpQuaternion> q
        )
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3FromQuaternion(__dsl_mat, __dsl_q);
            }
        }

        [NativeName("aiMatrix3FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromRotationAroundAxis(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector3* axis,
            float angle
        ) => Underlying.Value!.Matrix3FromRotationAroundAxis(mat, axis, angle);

        [NativeName("aiMatrix3FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromRotationAroundAxis(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector3> axis,
            float angle
        )
        {
            fixed (System.Numerics.Vector3* __dsl_axis = axis)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3FromRotationAroundAxis(__dsl_mat, __dsl_axis, angle);
            }
        }

        [NativeName("aiMatrix3FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromTo(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector3* from,
            System.Numerics.Vector3* to
        ) => Underlying.Value!.Matrix3FromTo(mat, from, to);

        [NativeName("aiMatrix3FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3FromTo(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector3> from,
            Ref<System.Numerics.Vector3> to
        )
        {
            fixed (System.Numerics.Vector3* __dsl_to = to)
            fixed (System.Numerics.Vector3* __dsl_from = from)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3FromTo(__dsl_mat, __dsl_from, __dsl_to);
            }
        }

        [NativeName("aiMatrix3Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3Inverse(Silk.NET.Maths.Matrix3X3<float>* mat) =>
            Underlying.Value!.Matrix3Inverse(mat);

        [NativeName("aiMatrix3Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3Inverse(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3Inverse(__dsl_mat);
            }
        }

        [NativeName("aiMatrix3RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3RotationZ(Silk.NET.Maths.Matrix3X3<float>* mat, float angle) =>
            Underlying.Value!.Matrix3RotationZ(mat, angle);

        [NativeName("aiMatrix3RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3RotationZ(Ref<Silk.NET.Maths.Matrix3X3<float>> mat, float angle)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3RotationZ(__dsl_mat, angle);
            }
        }

        [NativeName("aiMatrix3Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3Translation(
            Silk.NET.Maths.Matrix3X3<float>* mat,
            System.Numerics.Vector2* translation
        ) => Underlying.Value!.Matrix3Translation(mat, translation);

        [NativeName("aiMatrix3Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix3Translation(
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
            Ref<System.Numerics.Vector2> translation
        )
        {
            fixed (System.Numerics.Vector2* __dsl_translation = translation)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                Matrix3Translation(__dsl_mat, __dsl_translation);
            }
        }

        [NativeName("aiMatrix4Add")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Add(
            System.Numerics.Matrix4x4* dst,
            System.Numerics.Matrix4x4* src
        ) => Underlying.Value!.Matrix4Add(dst, src);

        [NativeName("aiMatrix4Add")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Add(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<System.Numerics.Matrix4x4> src
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_src = src)
            fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
            {
                Matrix4Add(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiMatrix4AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4AreEqual(
            System.Numerics.Matrix4x4* a,
            System.Numerics.Matrix4x4* b
        ) => Underlying.Value!.Matrix4AreEqual(a, b);

        [NativeName("aiMatrix4AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4AreEqual(
            Ref<System.Numerics.Matrix4x4> a,
            Ref<System.Numerics.Matrix4x4> b
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_b = b)
            fixed (System.Numerics.Matrix4x4* __dsl_a = a)
            {
                return (int)Matrix4AreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiMatrix4AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4AreEqualEpsilon(
            System.Numerics.Matrix4x4* a,
            System.Numerics.Matrix4x4* b,
            float epsilon
        ) => Underlying.Value!.Matrix4AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiMatrix4AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4AreEqualEpsilon(
            Ref<System.Numerics.Matrix4x4> a,
            Ref<System.Numerics.Matrix4x4> b,
            float epsilon
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_b = b)
            fixed (System.Numerics.Matrix4x4* __dsl_a = a)
            {
                return (int)Matrix4AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeIntoScalingAxisAnglePosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            System.Numerics.Vector3* axis,
            float* angle,
            System.Numerics.Vector3* position
        ) =>
            Underlying.Value!.Matrix4DecomposeIntoScalingAxisAnglePosition(
                mat,
                scaling,
                axis,
                angle,
                position
            );

        [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeIntoScalingAxisAnglePosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<System.Numerics.Vector3> axis,
            Ref<float> angle,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (float* __dsl_angle = angle)
            fixed (System.Numerics.Vector3* __dsl_axis = axis)
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4DecomposeIntoScalingAxisAnglePosition(
                    __dsl_mat,
                    __dsl_scaling,
                    __dsl_axis,
                    __dsl_angle,
                    __dsl_position
                );
            }
        }

        [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeIntoScalingEulerAnglesPosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            System.Numerics.Vector3* rotation,
            System.Numerics.Vector3* position
        ) =>
            Underlying.Value!.Matrix4DecomposeIntoScalingEulerAnglesPosition(
                mat,
                scaling,
                rotation,
                position
            );

        [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeIntoScalingEulerAnglesPosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<System.Numerics.Vector3> rotation,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (System.Numerics.Vector3* __dsl_rotation = rotation)
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4DecomposeIntoScalingEulerAnglesPosition(
                    __dsl_mat,
                    __dsl_scaling,
                    __dsl_rotation,
                    __dsl_position
                );
            }
        }

        [NativeName("aiMatrix4DecomposeNoScaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeNoScaling(
            System.Numerics.Matrix4x4* mat,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        ) => Underlying.Value!.Matrix4DecomposeNoScaling(mat, rotation, position);

        [NativeName("aiMatrix4DecomposeNoScaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4DecomposeNoScaling(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (AssimpQuaternion* __dsl_rotation = rotation)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4DecomposeNoScaling(__dsl_mat, __dsl_rotation, __dsl_position);
            }
        }

        [NativeName("aiMatrix4Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Matrix4Determinant(System.Numerics.Matrix4x4* mat) =>
            Underlying.Value!.Matrix4Determinant(mat);

        [NativeName("aiMatrix4Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Matrix4Determinant(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                return (float)Matrix4Determinant(__dsl_mat);
            }
        }

        [NativeName("aiMatrix4FromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromEulerAngles(
            System.Numerics.Matrix4x4* mat,
            float x,
            float y,
            float z
        ) => Underlying.Value!.Matrix4FromEulerAngles(mat, x, y, z);

        [NativeName("aiMatrix4FromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromEulerAngles(
            Ref<System.Numerics.Matrix4x4> mat,
            float x,
            float y,
            float z
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4FromEulerAngles(__dsl_mat, x, y, z);
            }
        }

        [NativeName("aiMatrix4FromMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromMatrix3(
            System.Numerics.Matrix4x4* dst,
            Silk.NET.Maths.Matrix3X3<float>* mat
        ) => Underlying.Value!.Matrix4FromMatrix3(dst, mat);

        [NativeName("aiMatrix4FromMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromMatrix3(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
            {
                Matrix4FromMatrix3(__dsl_dst, __dsl_mat);
            }
        }

        [NativeName("aiMatrix4FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromRotationAroundAxis(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* axis,
            float angle
        ) => Underlying.Value!.Matrix4FromRotationAroundAxis(mat, axis, angle);

        [NativeName("aiMatrix4FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromRotationAroundAxis(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> axis,
            float angle
        )
        {
            fixed (System.Numerics.Vector3* __dsl_axis = axis)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4FromRotationAroundAxis(__dsl_mat, __dsl_axis, angle);
            }
        }

        [NativeName("aiMatrix4FromScalingQuaternionPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromScalingQuaternionPosition(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling,
            AssimpQuaternion* rotation,
            System.Numerics.Vector3* position
        ) =>
            Underlying.Value!.Matrix4FromScalingQuaternionPosition(
                mat,
                scaling,
                rotation,
                position
            );

        [NativeName("aiMatrix4FromScalingQuaternionPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromScalingQuaternionPosition(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<AssimpQuaternion> rotation,
            Ref<System.Numerics.Vector3> position
        )
        {
            fixed (System.Numerics.Vector3* __dsl_position = position)
            fixed (AssimpQuaternion* __dsl_rotation = rotation)
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4FromScalingQuaternionPosition(
                    __dsl_mat,
                    __dsl_scaling,
                    __dsl_rotation,
                    __dsl_position
                );
            }
        }

        [NativeName("aiMatrix4FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromTo(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* from,
            System.Numerics.Vector3* to
        ) => Underlying.Value!.Matrix4FromTo(mat, from, to);

        [NativeName("aiMatrix4FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4FromTo(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> from,
            Ref<System.Numerics.Vector3> to
        )
        {
            fixed (System.Numerics.Vector3* __dsl_to = to)
            fixed (System.Numerics.Vector3* __dsl_from = from)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4FromTo(__dsl_mat, __dsl_from, __dsl_to);
            }
        }

        [NativeName("aiMatrix4Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Inverse(System.Numerics.Matrix4x4* mat) =>
            Underlying.Value!.Matrix4Inverse(mat);

        [NativeName("aiMatrix4Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Inverse(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4Inverse(__dsl_mat);
            }
        }

        [NativeName("aiMatrix4IsIdentity")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4IsIdentity(System.Numerics.Matrix4x4* mat) =>
            Underlying.Value!.Matrix4IsIdentity(mat);

        [NativeName("aiMatrix4IsIdentity")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Matrix4IsIdentity(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                return (int)Matrix4IsIdentity(__dsl_mat);
            }
        }

        [NativeName("aiMatrix4RotationX")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationX(System.Numerics.Matrix4x4* mat, float angle) =>
            Underlying.Value!.Matrix4RotationX(mat, angle);

        [NativeName("aiMatrix4RotationX")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationX(Ref<System.Numerics.Matrix4x4> mat, float angle)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4RotationX(__dsl_mat, angle);
            }
        }

        [NativeName("aiMatrix4RotationY")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationY(System.Numerics.Matrix4x4* mat, float angle) =>
            Underlying.Value!.Matrix4RotationY(mat, angle);

        [NativeName("aiMatrix4RotationY")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationY(Ref<System.Numerics.Matrix4x4> mat, float angle)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4RotationY(__dsl_mat, angle);
            }
        }

        [NativeName("aiMatrix4RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationZ(System.Numerics.Matrix4x4* mat, float angle) =>
            Underlying.Value!.Matrix4RotationZ(mat, angle);

        [NativeName("aiMatrix4RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4RotationZ(Ref<System.Numerics.Matrix4x4> mat, float angle)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4RotationZ(__dsl_mat, angle);
            }
        }

        [NativeName("aiMatrix4Scaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Scaling(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* scaling
        ) => Underlying.Value!.Matrix4Scaling(mat, scaling);

        [NativeName("aiMatrix4Scaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Scaling(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> scaling
        )
        {
            fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4Scaling(__dsl_mat, __dsl_scaling);
            }
        }

        [NativeName("aiMatrix4Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Translation(
            System.Numerics.Matrix4x4* mat,
            System.Numerics.Vector3* translation
        ) => Underlying.Value!.Matrix4Translation(mat, translation);

        [NativeName("aiMatrix4Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Matrix4Translation(
            Ref<System.Numerics.Matrix4x4> mat,
            Ref<System.Numerics.Vector3> translation
        )
        {
            fixed (System.Numerics.Vector3* __dsl_translation = translation)
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                Matrix4Translation(__dsl_mat, __dsl_translation);
            }
        }

        [NativeName("aiMultiplyMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MultiplyMatrix3(
            Silk.NET.Maths.Matrix3X3<float>* dst,
            Silk.NET.Maths.Matrix3X3<float>* src
        ) => Underlying.Value!.MultiplyMatrix3(dst, src);

        [NativeName("aiMultiplyMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MultiplyMatrix3(
            Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
            Ref<Silk.NET.Maths.Matrix3X3<float>> src
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_src = src)
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_dst = dst)
            {
                MultiplyMatrix3(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiMultiplyMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MultiplyMatrix4(
            System.Numerics.Matrix4x4* dst,
            System.Numerics.Matrix4x4* src
        ) => Underlying.Value!.MultiplyMatrix4(dst, src);

        [NativeName("aiMultiplyMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MultiplyMatrix4(
            Ref<System.Numerics.Matrix4x4> dst,
            Ref<System.Numerics.Matrix4x4> src
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_src = src)
            fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
            {
                MultiplyMatrix4(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiQuaternionAreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int QuaternionAreEqual(AssimpQuaternion* a, AssimpQuaternion* b) =>
            Underlying.Value!.QuaternionAreEqual(a, b);

        [NativeName("aiQuaternionAreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int QuaternionAreEqual(Ref<AssimpQuaternion> a, Ref<AssimpQuaternion> b)
        {
            fixed (AssimpQuaternion* __dsl_b = b)
            fixed (AssimpQuaternion* __dsl_a = a)
            {
                return (int)QuaternionAreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiQuaternionAreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int QuaternionAreEqualEpsilon(
            AssimpQuaternion* a,
            AssimpQuaternion* b,
            float epsilon
        ) => Underlying.Value!.QuaternionAreEqualEpsilon(a, b, epsilon);

        [NativeName("aiQuaternionAreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int QuaternionAreEqualEpsilon(
            Ref<AssimpQuaternion> a,
            Ref<AssimpQuaternion> b,
            float epsilon
        )
        {
            fixed (AssimpQuaternion* __dsl_b = b)
            fixed (AssimpQuaternion* __dsl_a = a)
            {
                return (int)QuaternionAreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiQuaternionConjugate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionConjugate(AssimpQuaternion* q) =>
            Underlying.Value!.QuaternionConjugate(q);

        [NativeName("aiQuaternionConjugate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionConjugate(Ref<AssimpQuaternion> q)
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionConjugate(__dsl_q);
            }
        }

        [NativeName("aiQuaternionFromAxisAngle")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromAxisAngle(
            AssimpQuaternion* q,
            System.Numerics.Vector3* axis,
            float angle
        ) => Underlying.Value!.QuaternionFromAxisAngle(q, axis, angle);

        [NativeName("aiQuaternionFromAxisAngle")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromAxisAngle(
            Ref<AssimpQuaternion> q,
            Ref<System.Numerics.Vector3> axis,
            float angle
        )
        {
            fixed (System.Numerics.Vector3* __dsl_axis = axis)
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionFromAxisAngle(__dsl_q, __dsl_axis, angle);
            }
        }

        [NativeName("aiQuaternionFromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromEulerAngles(
            AssimpQuaternion* q,
            float x,
            float y,
            float z
        ) => Underlying.Value!.QuaternionFromEulerAngles(q, x, y, z);

        [NativeName("aiQuaternionFromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromEulerAngles(
            Ref<AssimpQuaternion> q,
            float x,
            float y,
            float z
        )
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionFromEulerAngles(__dsl_q, x, y, z);
            }
        }

        [NativeName("aiQuaternionFromNormalizedQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromNormalizedQuaternion(
            AssimpQuaternion* q,
            System.Numerics.Vector3* normalized
        ) => Underlying.Value!.QuaternionFromNormalizedQuaternion(q, normalized);

        [NativeName("aiQuaternionFromNormalizedQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionFromNormalizedQuaternion(
            Ref<AssimpQuaternion> q,
            Ref<System.Numerics.Vector3> normalized
        )
        {
            fixed (System.Numerics.Vector3* __dsl_normalized = normalized)
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionFromNormalizedQuaternion(__dsl_q, __dsl_normalized);
            }
        }

        [NativeName("aiQuaternionInterpolate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionInterpolate(
            AssimpQuaternion* dst,
            AssimpQuaternion* start,
            AssimpQuaternion* end,
            float factor
        ) => Underlying.Value!.QuaternionInterpolate(dst, start, end, factor);

        [NativeName("aiQuaternionInterpolate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionInterpolate(
            Ref<AssimpQuaternion> dst,
            Ref<AssimpQuaternion> start,
            Ref<AssimpQuaternion> end,
            float factor
        )
        {
            fixed (AssimpQuaternion* __dsl_end = end)
            fixed (AssimpQuaternion* __dsl_start = start)
            fixed (AssimpQuaternion* __dsl_dst = dst)
            {
                QuaternionInterpolate(__dsl_dst, __dsl_start, __dsl_end, factor);
            }
        }

        [NativeName("aiQuaternionMultiply")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionMultiply(AssimpQuaternion* dst, AssimpQuaternion* q) =>
            Underlying.Value!.QuaternionMultiply(dst, q);

        [NativeName("aiQuaternionMultiply")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionMultiply(Ref<AssimpQuaternion> dst, Ref<AssimpQuaternion> q)
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            fixed (AssimpQuaternion* __dsl_dst = dst)
            {
                QuaternionMultiply(__dsl_dst, __dsl_q);
            }
        }

        [NativeName("aiQuaternionNormalize")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionNormalize(AssimpQuaternion* q) =>
            Underlying.Value!.QuaternionNormalize(q);

        [NativeName("aiQuaternionNormalize")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void QuaternionNormalize(Ref<AssimpQuaternion> q)
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            {
                QuaternionNormalize(__dsl_q);
            }
        }

        [NativeName("aiReleaseExportBlob")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseExportBlob(ExportDataBlob* pData) =>
            Underlying.Value!.ReleaseExportBlob(pData);

        [NativeName("aiReleaseExportBlob")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseExportBlob(Ref<ExportDataBlob> pData)
        {
            fixed (ExportDataBlob* __dsl_pData = pData)
            {
                ReleaseExportBlob(__dsl_pData);
            }
        }

        [NativeName("aiReleaseExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseExportFormatDescription(ExportFormatDesc* desc) =>
            Underlying.Value!.ReleaseExportFormatDescription(desc);

        [NativeName("aiReleaseExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseExportFormatDescription(Ref<ExportFormatDesc> desc)
        {
            fixed (ExportFormatDesc* __dsl_desc = desc)
            {
                ReleaseExportFormatDescription(__dsl_desc);
            }
        }

        [NativeName("aiReleaseImport")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseImport(Scene* pScene) => Underlying.Value!.ReleaseImport(pScene);

        [NativeName("aiReleaseImport")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleaseImport(Ref<Scene> pScene)
        {
            fixed (Scene* __dsl_pScene = pScene)
            {
                ReleaseImport(__dsl_pScene);
            }
        }

        [NativeName("aiReleasePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleasePropertyStore(PropertyStore* p) =>
            Underlying.Value!.ReleasePropertyStore(p);

        [NativeName("aiReleasePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReleasePropertyStore(Ref<PropertyStore> p)
        {
            fixed (PropertyStore* __dsl_p = p)
            {
                ReleasePropertyStore(__dsl_p);
            }
        }

        [NativeName("aiSetImportPropertyFloat")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyFloat(
            PropertyStore* store,
            sbyte* szName,
            float value
        ) => Underlying.Value!.SetImportPropertyFloat(store, szName, value);

        [NativeName("aiSetImportPropertyFloat")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyFloat(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            float value
        )
        {
            fixed (sbyte* __dsl_szName = szName)
            fixed (PropertyStore* __dsl_store = store)
            {
                SetImportPropertyFloat(__dsl_store, __dsl_szName, value);
            }
        }

        [NativeName("aiSetImportPropertyInteger")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyInteger(
            PropertyStore* store,
            sbyte* szName,
            int value
        ) => Underlying.Value!.SetImportPropertyInteger(store, szName, value);

        [NativeName("aiSetImportPropertyInteger")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyInteger(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            int value
        )
        {
            fixed (sbyte* __dsl_szName = szName)
            fixed (PropertyStore* __dsl_store = store)
            {
                SetImportPropertyInteger(__dsl_store, __dsl_szName, value);
            }
        }

        [NativeName("aiSetImportPropertyMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyMatrix(
            PropertyStore* store,
            sbyte* szName,
            System.Numerics.Matrix4x4* mat
        ) => Underlying.Value!.SetImportPropertyMatrix(store, szName, mat);

        [NativeName("aiSetImportPropertyMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyMatrix(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            Ref<System.Numerics.Matrix4x4> mat
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            fixed (sbyte* __dsl_szName = szName)
            fixed (PropertyStore* __dsl_store = store)
            {
                SetImportPropertyMatrix(__dsl_store, __dsl_szName, __dsl_mat);
            }
        }

        [NativeName("aiSetImportPropertyString")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyString(
            PropertyStore* store,
            sbyte* szName,
            String* st
        ) => Underlying.Value!.SetImportPropertyString(store, szName, st);

        [NativeName("aiSetImportPropertyString")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetImportPropertyString(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            Ref<String> st
        )
        {
            fixed (String* __dsl_st = st)
            fixed (sbyte* __dsl_szName = szName)
            fixed (PropertyStore* __dsl_store = store)
            {
                SetImportPropertyString(__dsl_store, __dsl_szName, __dsl_st);
            }
        }

        [NativeName("aiTextureTypeToString")]
        [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> TextureTypeToString(TextureType @in) =>
            Underlying.Value!.TextureTypeToString(@in);

        [NativeName("aiTextureTypeToString")]
        [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* TextureTypeToStringRaw(TextureType @in) =>
            Underlying.Value!.TextureTypeToStringRaw(@in);

        [NativeName("aiTransformVecByMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransformVecByMatrix3(
            System.Numerics.Vector3* vec,
            Silk.NET.Maths.Matrix3X3<float>* mat
        ) => Underlying.Value!.TransformVecByMatrix3(vec, mat);

        [NativeName("aiTransformVecByMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransformVecByMatrix3(
            Ref<System.Numerics.Vector3> vec,
            Ref<Silk.NET.Maths.Matrix3X3<float>> mat
        )
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            fixed (System.Numerics.Vector3* __dsl_vec = vec)
            {
                TransformVecByMatrix3(__dsl_vec, __dsl_mat);
            }
        }

        [NativeName("aiTransformVecByMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransformVecByMatrix4(
            System.Numerics.Vector3* vec,
            System.Numerics.Matrix4x4* mat
        ) => Underlying.Value!.TransformVecByMatrix4(vec, mat);

        [NativeName("aiTransformVecByMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransformVecByMatrix4(
            Ref<System.Numerics.Vector3> vec,
            Ref<System.Numerics.Matrix4x4> mat
        )
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            fixed (System.Numerics.Vector3* __dsl_vec = vec)
            {
                TransformVecByMatrix4(__dsl_vec, __dsl_mat);
            }
        }

        [NativeName("aiTransposeMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransposeMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat) =>
            Underlying.Value!.TransposeMatrix3(mat);

        [NativeName("aiTransposeMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransposeMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
        {
            fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
            {
                TransposeMatrix3(__dsl_mat);
            }
        }

        [NativeName("aiTransposeMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransposeMatrix4(System.Numerics.Matrix4x4* mat) =>
            Underlying.Value!.TransposeMatrix4(mat);

        [NativeName("aiTransposeMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TransposeMatrix4(Ref<System.Numerics.Matrix4x4> mat)
        {
            fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
            {
                TransposeMatrix4(__dsl_mat);
            }
        }

        [NativeName("aiVector2Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Add(System.Numerics.Vector2* dst, System.Numerics.Vector2* src) =>
            Underlying.Value!.Vector2Add(dst, src);

        [NativeName("aiVector2Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Add(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> src
        )
        {
            fixed (System.Numerics.Vector2* __dsl_src = src)
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2Add(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiVector2AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector2AreEqual(System.Numerics.Vector2* a, System.Numerics.Vector2* b) =>
            Underlying.Value!.Vector2AreEqual(a, b);

        [NativeName("aiVector2AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector2AreEqual(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b
        )
        {
            fixed (System.Numerics.Vector2* __dsl_b = b)
            fixed (System.Numerics.Vector2* __dsl_a = a)
            {
                return (int)Vector2AreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector2AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector2AreEqualEpsilon(
            System.Numerics.Vector2* a,
            System.Numerics.Vector2* b,
            float epsilon
        ) => Underlying.Value!.Vector2AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiVector2AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector2AreEqualEpsilon(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b,
            float epsilon
        )
        {
            fixed (System.Numerics.Vector2* __dsl_b = b)
            fixed (System.Numerics.Vector2* __dsl_a = a)
            {
                return (int)Vector2AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiVector2DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2DivideByScalar(System.Numerics.Vector2* dst, float s) =>
            Underlying.Value!.Vector2DivideByScalar(dst, s);

        [NativeName("aiVector2DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2DivideByScalar(Ref<System.Numerics.Vector2> dst, float s)
        {
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2DivideByScalar(__dsl_dst, s);
            }
        }

        [NativeName("aiVector2DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2DivideByVector(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* v
        ) => Underlying.Value!.Vector2DivideByVector(dst, v);

        [NativeName("aiVector2DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2DivideByVector(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> v
        )
        {
            fixed (System.Numerics.Vector2* __dsl_v = v)
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2DivideByVector(__dsl_dst, __dsl_v);
            }
        }

        [NativeName("aiVector2DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2DotProduct(
            System.Numerics.Vector2* a,
            System.Numerics.Vector2* b
        ) => Underlying.Value!.Vector2DotProduct(a, b);

        [NativeName("aiVector2DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2DotProduct(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b
        )
        {
            fixed (System.Numerics.Vector2* __dsl_b = b)
            fixed (System.Numerics.Vector2* __dsl_a = a)
            {
                return (float)Vector2DotProduct(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector2Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2Length(System.Numerics.Vector2* v) =>
            Underlying.Value!.Vector2Length(v);

        [NativeName("aiVector2Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2Length(Ref<System.Numerics.Vector2> v)
        {
            fixed (System.Numerics.Vector2* __dsl_v = v)
            {
                return (float)Vector2Length(__dsl_v);
            }
        }

        [NativeName("aiVector2Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Negate(System.Numerics.Vector2* dst) =>
            Underlying.Value!.Vector2Negate(dst);

        [NativeName("aiVector2Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Negate(Ref<System.Numerics.Vector2> dst)
        {
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2Negate(__dsl_dst);
            }
        }

        [NativeName("aiVector2Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Normalize(System.Numerics.Vector2* v) =>
            Underlying.Value!.Vector2Normalize(v);

        [NativeName("aiVector2Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Normalize(Ref<System.Numerics.Vector2> v)
        {
            fixed (System.Numerics.Vector2* __dsl_v = v)
            {
                Vector2Normalize(__dsl_v);
            }
        }

        [NativeName("aiVector2Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Scale(System.Numerics.Vector2* dst, float s) =>
            Underlying.Value!.Vector2Scale(dst, s);

        [NativeName("aiVector2Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Scale(Ref<System.Numerics.Vector2> dst, float s)
        {
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2Scale(__dsl_dst, s);
            }
        }

        [NativeName("aiVector2SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2SquareLength(System.Numerics.Vector2* v) =>
            Underlying.Value!.Vector2SquareLength(v);

        [NativeName("aiVector2SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector2SquareLength(Ref<System.Numerics.Vector2> v)
        {
            fixed (System.Numerics.Vector2* __dsl_v = v)
            {
                return (float)Vector2SquareLength(__dsl_v);
            }
        }

        [NativeName("aiVector2Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Subtract(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* src
        ) => Underlying.Value!.Vector2Subtract(dst, src);

        [NativeName("aiVector2Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2Subtract(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> src
        )
        {
            fixed (System.Numerics.Vector2* __dsl_src = src)
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2Subtract(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiVector2SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2SymMul(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* other
        ) => Underlying.Value!.Vector2SymMul(dst, other);

        [NativeName("aiVector2SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector2SymMul(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> other
        )
        {
            fixed (System.Numerics.Vector2* __dsl_other = other)
            fixed (System.Numerics.Vector2* __dsl_dst = dst)
            {
                Vector2SymMul(__dsl_dst, __dsl_other);
            }
        }

        [NativeName("aiVector3Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Add(System.Numerics.Vector3* dst, System.Numerics.Vector3* src) =>
            Underlying.Value!.Vector3Add(dst, src);

        [NativeName("aiVector3Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Add(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> src
        )
        {
            fixed (System.Numerics.Vector3* __dsl_src = src)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3Add(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiVector3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3AreEqual(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
            Underlying.Value!.Vector3AreEqual(a, b);

        [NativeName("aiVector3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3AreEqual(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            {
                return (int)Vector3AreEqual(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3AreEqualEpsilon(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b,
            float epsilon
        ) => Underlying.Value!.Vector3AreEqualEpsilon(a, b, epsilon);

        [NativeName("aiVector3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3AreEqualEpsilon(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b,
            float epsilon
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            {
                return (int)Vector3AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
            }
        }

        [NativeName("aiVector3CrossProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3CrossProduct(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        ) => Underlying.Value!.Vector3CrossProduct(dst, a, b);

        [NativeName("aiVector3CrossProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3CrossProduct(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3CrossProduct(__dsl_dst, __dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector3DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3DivideByScalar(System.Numerics.Vector3* dst, float s) =>
            Underlying.Value!.Vector3DivideByScalar(dst, s);

        [NativeName("aiVector3DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3DivideByScalar(Ref<System.Numerics.Vector3> dst, float s)
        {
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3DivideByScalar(__dsl_dst, s);
            }
        }

        [NativeName("aiVector3DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3DivideByVector(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* v
        ) => Underlying.Value!.Vector3DivideByVector(dst, v);

        [NativeName("aiVector3DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3DivideByVector(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> v
        )
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3DivideByVector(__dsl_dst, __dsl_v);
            }
        }

        [NativeName("aiVector3DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3DotProduct(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        ) => Underlying.Value!.Vector3DotProduct(a, b);

        [NativeName("aiVector3DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3DotProduct(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            {
                return (float)Vector3DotProduct(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector3Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3Length(System.Numerics.Vector3* v) =>
            Underlying.Value!.Vector3Length(v);

        [NativeName("aiVector3Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3Length(Ref<System.Numerics.Vector3> v)
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                return (float)Vector3Length(__dsl_v);
            }
        }

        [NativeName("aiVector3LessThan")]
        [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3LessThan(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
            Underlying.Value!.Vector3LessThan(a, b);

        [NativeName("aiVector3LessThan")]
        [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int Vector3LessThan(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        )
        {
            fixed (System.Numerics.Vector3* __dsl_b = b)
            fixed (System.Numerics.Vector3* __dsl_a = a)
            {
                return (int)Vector3LessThan(__dsl_a, __dsl_b);
            }
        }

        [NativeName("aiVector3Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Negate(System.Numerics.Vector3* dst) =>
            Underlying.Value!.Vector3Negate(dst);

        [NativeName("aiVector3Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Negate(Ref<System.Numerics.Vector3> dst)
        {
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3Negate(__dsl_dst);
            }
        }

        [NativeName("aiVector3Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Normalize(System.Numerics.Vector3* v) =>
            Underlying.Value!.Vector3Normalize(v);

        [NativeName("aiVector3Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Normalize(Ref<System.Numerics.Vector3> v)
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                Vector3Normalize(__dsl_v);
            }
        }

        [NativeName("aiVector3NormalizeSafe")]
        [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3NormalizeSafe(System.Numerics.Vector3* v) =>
            Underlying.Value!.Vector3NormalizeSafe(v);

        [NativeName("aiVector3NormalizeSafe")]
        [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3NormalizeSafe(Ref<System.Numerics.Vector3> v)
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                Vector3NormalizeSafe(__dsl_v);
            }
        }

        [NativeName("aiVector3RotateByQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3RotateByQuaternion(
            System.Numerics.Vector3* v,
            AssimpQuaternion* q
        ) => Underlying.Value!.Vector3RotateByQuaternion(v, q);

        [NativeName("aiVector3RotateByQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3RotateByQuaternion(
            Ref<System.Numerics.Vector3> v,
            Ref<AssimpQuaternion> q
        )
        {
            fixed (AssimpQuaternion* __dsl_q = q)
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                Vector3RotateByQuaternion(__dsl_v, __dsl_q);
            }
        }

        [NativeName("aiVector3Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Scale(System.Numerics.Vector3* dst, float s) =>
            Underlying.Value!.Vector3Scale(dst, s);

        [NativeName("aiVector3Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Scale(Ref<System.Numerics.Vector3> dst, float s)
        {
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3Scale(__dsl_dst, s);
            }
        }

        [NativeName("aiVector3SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3SquareLength(System.Numerics.Vector3* v) =>
            Underlying.Value!.Vector3SquareLength(v);

        [NativeName("aiVector3SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float Vector3SquareLength(Ref<System.Numerics.Vector3> v)
        {
            fixed (System.Numerics.Vector3* __dsl_v = v)
            {
                return (float)Vector3SquareLength(__dsl_v);
            }
        }

        [NativeName("aiVector3Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Subtract(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* src
        ) => Underlying.Value!.Vector3Subtract(dst, src);

        [NativeName("aiVector3Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3Subtract(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> src
        )
        {
            fixed (System.Numerics.Vector3* __dsl_src = src)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3Subtract(__dsl_dst, __dsl_src);
            }
        }

        [NativeName("aiVector3SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3SymMul(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* other
        ) => Underlying.Value!.Vector3SymMul(dst, other);

        [NativeName("aiVector3SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void Vector3SymMul(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> other
        )
        {
            fixed (System.Numerics.Vector3* __dsl_other = other)
            fixed (System.Numerics.Vector3* __dsl_dst = dst)
            {
                Vector3SymMul(__dsl_dst, __dsl_other);
            }
        }
    }

    [NativeName("AI_MAXLEN")]
    public const nuint Maxlen = 1024;

    [NativeName("AI_SUCCESS")]
    public const Return Success = Return.ReturnSuccess;

    [NativeName("AI_FAILURE")]
    public const Return Failure = Return.ReturnFailure;

    [NativeName("AI_OUTOFMEMORY")]
    public const Return Outofmemory = Return.ReturnOutofmemory;

    [NativeName("DLS_FILE")]
    public const DefaultLogStream DlsFile = DefaultLogStream.DefaultLogStreamFile;

    [NativeName("DLS_STDOUT")]
    public const DefaultLogStream DlsStdout = DefaultLogStream.DefaultLogStreamStdout;

    [NativeName("DLS_STDERR")]
    public const DefaultLogStream DlsStderr = DefaultLogStream.DefaultLogStreamStderr;

    [NativeName("DLS_DEBUGGER")]
    public const DefaultLogStream DlsDebugger = DefaultLogStream.DefaultLogStreamDebugger;

    [NativeName("AI_FALSE")]
    public const int False = 0;

    [NativeName("AI_TRUE")]
    public const int True = 1;

    [NativeName("AI_DEFAULT_MATERIAL_NAME")]
    public static Utf8String DefaultMaterialName => "DefaultMaterial"u8;

    [NativeName("AI_TEXTURE_TYPE_MAX")]
    public const TextureType TextureTypeMax = TextureType.GltfMetallicRoughness;

    [NativeName("AI_MATKEY_NAME")]
    public static Utf8String MatkeyName => "?mat.name"u8;

    [NativeName("AI_MATKEY_TWOSIDED")]
    public static Utf8String MatkeyTwosided => "$mat.twosided"u8;

    [NativeName("AI_MATKEY_SHADING_MODEL")]
    public static Utf8String MatkeyShadingModel => "$mat.shadingm"u8;

    [NativeName("AI_MATKEY_ENABLE_WIREFRAME")]
    public static Utf8String MatkeyEnableWireframe => "$mat.wireframe"u8;

    [NativeName("AI_MATKEY_BLEND_FUNC")]
    public static Utf8String MatkeyBlendFunc => "$mat.blend"u8;

    [NativeName("AI_MATKEY_OPACITY")]
    public static Utf8String MatkeyOpacity => "$mat.opacity"u8;

    [NativeName("AI_MATKEY_TRANSPARENCYFACTOR")]
    public static Utf8String MatkeyTransparencyfactor => "$mat.transparencyfactor"u8;

    [NativeName("AI_MATKEY_BUMPSCALING")]
    public static Utf8String MatkeyBumpscaling => "$mat.bumpscaling"u8;

    [NativeName("AI_MATKEY_SHININESS")]
    public static Utf8String MatkeyShininess => "$mat.shininess"u8;

    [NativeName("AI_MATKEY_REFLECTIVITY")]
    public static Utf8String MatkeyReflectivity => "$mat.reflectivity"u8;

    [NativeName("AI_MATKEY_SHININESS_STRENGTH")]
    public static Utf8String MatkeyShininessStrength => "$mat.shinpercent"u8;

    [NativeName("AI_MATKEY_REFRACTI")]
    public static Utf8String MatkeyRefracti => "$mat.refracti"u8;

    [NativeName("AI_MATKEY_COLOR_DIFFUSE")]
    public static Utf8String MatkeyColorDiffuse => "$clr.diffuse"u8;

    [NativeName("AI_MATKEY_COLOR_AMBIENT")]
    public static Utf8String MatkeyColorAmbient => "$clr.ambient"u8;

    [NativeName("AI_MATKEY_COLOR_SPECULAR")]
    public static Utf8String MatkeyColorSpecular => "$clr.specular"u8;

    [NativeName("AI_MATKEY_COLOR_EMISSIVE")]
    public static Utf8String MatkeyColorEmissive => "$clr.emissive"u8;

    [NativeName("AI_MATKEY_COLOR_TRANSPARENT")]
    public static Utf8String MatkeyColorTransparent => "$clr.transparent"u8;

    [NativeName("AI_MATKEY_COLOR_REFLECTIVE")]
    public static Utf8String MatkeyColorReflective => "$clr.reflective"u8;

    [NativeName("AI_MATKEY_GLOBAL_BACKGROUND_IMAGE")]
    public static Utf8String MatkeyGlobalBackgroundImage => "?bg.global"u8;

    [NativeName("AI_MATKEY_GLOBAL_SHADERLANG")]
    public static Utf8String MatkeyGlobalShaderlang => "?sh.lang"u8;

    [NativeName("AI_MATKEY_SHADER_VERTEX")]
    public static Utf8String MatkeyShaderVertex => "?sh.vs"u8;

    [NativeName("AI_MATKEY_SHADER_FRAGMENT")]
    public static Utf8String MatkeyShaderFragment => "?sh.fs"u8;

    [NativeName("AI_MATKEY_SHADER_GEO")]
    public static Utf8String MatkeyShaderGeo => "?sh.gs"u8;

    [NativeName("AI_MATKEY_SHADER_TESSELATION")]
    public static Utf8String MatkeyShaderTesselation => "?sh.ts"u8;

    [NativeName("AI_MATKEY_SHADER_PRIMITIVE")]
    public static Utf8String MatkeyShaderPrimitive => "?sh.ps"u8;

    [NativeName("AI_MATKEY_SHADER_COMPUTE")]
    public static Utf8String MatkeyShaderCompute => "?sh.cs"u8;

    [NativeName("AI_MATKEY_USE_COLOR_MAP")]
    public static Utf8String MatkeyUseColorMap => "$mat.useColorMap"u8;

    [NativeName("AI_MATKEY_BASE_COLOR")]
    public static Utf8String MatkeyBaseColor => "$clr.base"u8;

    [NativeName("AI_MATKEY_BASE_COLOR_TEXTURE")]
    public const TextureType MatkeyBaseColorTexture = TextureType.BaseColor;

    [NativeName("AI_MATKEY_USE_METALLIC_MAP")]
    public static Utf8String MatkeyUseMetallicMap => "$mat.useMetallicMap"u8;

    [NativeName("AI_MATKEY_METALLIC_FACTOR")]
    public static Utf8String MatkeyMetallicFactor => "$mat.metallicFactor"u8;

    [NativeName("AI_MATKEY_METALLIC_TEXTURE")]
    public const TextureType MatkeyMetallicTexture = TextureType.Metalness;

    [NativeName("AI_MATKEY_USE_ROUGHNESS_MAP")]
    public static Utf8String MatkeyUseRoughnessMap => "$mat.useRoughnessMap"u8;

    [NativeName("AI_MATKEY_ROUGHNESS_FACTOR")]
    public static Utf8String MatkeyRoughnessFactor => "$mat.roughnessFactor"u8;

    [NativeName("AI_MATKEY_ROUGHNESS_TEXTURE")]
    public const TextureType MatkeyRoughnessTexture = TextureType.DiffuseRoughness;

    [NativeName("AI_MATKEY_ANISOTROPY_FACTOR")]
    public static Utf8String MatkeyAnisotropyFactor => "$mat.anisotropyFactor"u8;

    [NativeName("AI_MATKEY_SPECULAR_FACTOR")]
    public static Utf8String MatkeySpecularFactor => "$mat.specularFactor"u8;

    [NativeName("AI_MATKEY_GLOSSINESS_FACTOR")]
    public static Utf8String MatkeyGlossinessFactor => "$mat.glossinessFactor"u8;

    [NativeName("AI_MATKEY_SHEEN_COLOR_FACTOR")]
    public static Utf8String MatkeySheenColorFactor => "$clr.sheen.factor"u8;

    [NativeName("AI_MATKEY_SHEEN_ROUGHNESS_FACTOR")]
    public static Utf8String MatkeySheenRoughnessFactor => "$mat.sheen.roughnessFactor"u8;

    [NativeName("AI_MATKEY_SHEEN_COLOR_TEXTURE")]
    public const TextureType MatkeySheenColorTexture = TextureType.Sheen;

    [NativeName("AI_MATKEY_SHEEN_ROUGHNESS_TEXTURE")]
    public const TextureType MatkeySheenRoughnessTexture = TextureType.Sheen;

    [NativeName("AI_MATKEY_CLEARCOAT_FACTOR")]
    public static Utf8String MatkeyClearcoatFactor => "$mat.clearcoat.factor"u8;

    [NativeName("AI_MATKEY_CLEARCOAT_ROUGHNESS_FACTOR")]
    public static Utf8String MatkeyClearcoatRoughnessFactor => "$mat.clearcoat.roughnessFactor"u8;

    [NativeName("AI_MATKEY_CLEARCOAT_TEXTURE")]
    public const TextureType MatkeyClearcoatTexture = TextureType.Clearcoat;

    [NativeName("AI_MATKEY_CLEARCOAT_ROUGHNESS_TEXTURE")]
    public const TextureType MatkeyClearcoatRoughnessTexture = TextureType.Clearcoat;

    [NativeName("AI_MATKEY_CLEARCOAT_NORMAL_TEXTURE")]
    public const TextureType MatkeyClearcoatNormalTexture = TextureType.Clearcoat;

    [NativeName("AI_MATKEY_TRANSMISSION_FACTOR")]
    public static Utf8String MatkeyTransmissionFactor => "$mat.transmission.factor"u8;

    [NativeName("AI_MATKEY_TRANSMISSION_TEXTURE")]
    public const TextureType MatkeyTransmissionTexture = TextureType.Transmission;

    [NativeName("AI_MATKEY_VOLUME_THICKNESS_FACTOR")]
    public static Utf8String MatkeyVolumeThicknessFactor => "$mat.volume.thicknessFactor"u8;

    [NativeName("AI_MATKEY_VOLUME_THICKNESS_TEXTURE")]
    public const TextureType MatkeyVolumeThicknessTexture = TextureType.Transmission;

    [NativeName("AI_MATKEY_VOLUME_ATTENUATION_DISTANCE")]
    public static Utf8String MatkeyVolumeAttenuationDistance => "$mat.volume.attenuationDistance"u8;

    [NativeName("AI_MATKEY_VOLUME_ATTENUATION_COLOR")]
    public static Utf8String MatkeyVolumeAttenuationColor => "$mat.volume.attenuationColor"u8;

    [NativeName("AI_MATKEY_USE_EMISSIVE_MAP")]
    public static Utf8String MatkeyUseEmissiveMap => "$mat.useEmissiveMap"u8;

    [NativeName("AI_MATKEY_EMISSIVE_INTENSITY")]
    public static Utf8String MatkeyEmissiveIntensity => "$mat.emissiveIntensity"u8;

    [NativeName("AI_MATKEY_USE_AO_MAP")]
    public static Utf8String MatkeyUseAoMap => "$mat.useAOMap"u8;

    [NativeName("AI_MATKEY_ANISOTROPY_ROTATION")]
    public static Utf8String MatkeyAnisotropyRotation => "$mat.anisotropyRotation"u8;

    [NativeName("AI_MATKEY_ANISOTROPY_TEXTURE")]
    public const TextureType MatkeyAnisotropyTexture = TextureType.Anisotropy;

    [NativeName("_AI_MATKEY_TEXTURE_BASE")]
    public static Utf8String AiMatkeyTextureBase => "$tex.file"u8;

    [NativeName("_AI_MATKEY_UVWSRC_BASE")]
    public static Utf8String AiMatkeyUvwsrcBase => "$tex.uvwsrc"u8;

    [NativeName("_AI_MATKEY_TEXOP_BASE")]
    public static Utf8String AiMatkeyTexopBase => "$tex.op"u8;

    [NativeName("_AI_MATKEY_MAPPING_BASE")]
    public static Utf8String AiMatkeyMappingBase => "$tex.mapping"u8;

    [NativeName("_AI_MATKEY_TEXBLEND_BASE")]
    public static Utf8String AiMatkeyTexblendBase => "$tex.blend"u8;

    [NativeName("_AI_MATKEY_MAPPINGMODE_U_BASE")]
    public static Utf8String AiMatkeyMappingmodeUBase => "$tex.mapmodeu"u8;

    [NativeName("_AI_MATKEY_MAPPINGMODE_V_BASE")]
    public static Utf8String AiMatkeyMappingmodeVBase => "$tex.mapmodev"u8;

    [NativeName("_AI_MATKEY_TEXMAP_AXIS_BASE")]
    public static Utf8String AiMatkeyTexmapAxisBase => "$tex.mapaxis"u8;

    [NativeName("_AI_MATKEY_UVTRANSFORM_BASE")]
    public static Utf8String AiMatkeyUvtransformBase => "$tex.uvtrafo"u8;

    [NativeName("_AI_MATKEY_TEXFLAGS_BASE")]
    public static Utf8String AiMatkeyTexflagsBase => "$tex.flags"u8;

    [NativeName("AI_MAX_FACE_INDICES")]
    public const int MaxFaceIndices = 0x7fff;

    [NativeName("AI_MAX_BONE_WEIGHTS")]
    public const int MaxBoneWeights = 0x7fffffff;

    [NativeName("AI_MAX_VERTICES")]
    public const int MaxVertices = 0x7fffffff;

    [NativeName("AI_MAX_FACES")]
    public const int MaxFaces = 0x7fffffff;

    [NativeName("AI_MAX_NUMBER_OF_COLOR_SETS")]
    public const int MaxNumberOfColorSets = 0x8;

    [NativeName("AI_MAX_NUMBER_OF_TEXTURECOORDS")]
    public const int MaxNumberOfTexturecoords = 0x8;

    [NativeName("AI_EMBEDDED_TEXNAME_PREFIX")]
    public static Utf8String EmbeddedTexnamePrefix => "*"u8;

    [NativeName("HINTMAXTEXTURELEN")]
    public const int Hintmaxtexturelen = 9;

    [NativeName("AI_SCENE_FLAGS_INCOMPLETE")]
    public const int SceneFlagsIncomplete = 0x1;

    [NativeName("AI_SCENE_FLAGS_VALIDATED")]
    public const int SceneFlagsValidated = 0x2;

    [NativeName("AI_SCENE_FLAGS_VALIDATION_WARNING")]
    public const int SceneFlagsValidationWarning = 0x4;

    [NativeName("AI_SCENE_FLAGS_NON_VERBOSE_FORMAT")]
    public const int SceneFlagsNonVerboseFormat = 0x8;

    [NativeName("AI_SCENE_FLAGS_TERRAIN")]
    public const int SceneFlagsTerrain = 0x10;

    [NativeName("AI_SCENE_FLAGS_ALLOW_SHARED")]
    public const int SceneFlagsAllowShared = 0x20;

    [NativeName("ASSIMP_CFLAGS_SHARED")]
    public const int AssimpCflagsShared = 0x1;

    [NativeName("ASSIMP_CFLAGS_STLPORT")]
    public const int AssimpCflagsStlport = 0x2;

    [NativeName("ASSIMP_CFLAGS_DEBUG")]
    public const int AssimpCflagsDebug = 0x4;

    [NativeName("ASSIMP_CFLAGS_NOBOOST")]
    public const int AssimpCflagsNoboost = 0x8;

    [NativeName("ASSIMP_CFLAGS_SINGLETHREADED")]
    public const int AssimpCflagsSinglethreaded = 0x10;

    [NativeName("ASSIMP_CFLAGS_DOUBLE_SUPPORT")]
    public const int AssimpCflagsDoubleSupport = 0x20;

    [NativeName("aiApplyPostProcessing")]
    [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Scene* IAssimp.ApplyPostProcessing(Scene* pScene, uint pFlags) =>
        (
            (delegate* unmanaged<Scene*, uint, Scene*>)(
                _slots[0] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[0] = nativeContext.LoadFunction("aiApplyPostProcessing", "assimp")
            )
        )(pScene, pFlags);

    [NativeName("aiApplyPostProcessing")]
    [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Scene* ApplyPostProcessing(Scene* pScene, uint pFlags) =>
        DllImport.ApplyPostProcessing(pScene, pFlags);

    [NativeName("aiApplyPostProcessing")]
    [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<Scene> IAssimp.ApplyPostProcessing(Ref<Scene> pScene, uint pFlags)
    {
        fixed (Scene* __dsl_pScene = pScene)
        {
            return (Scene*)((IAssimp)this).ApplyPostProcessing(__dsl_pScene, pFlags);
        }
    }

    [NativeName("aiApplyPostProcessing")]
    [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<Scene> ApplyPostProcessing(Ref<Scene> pScene, uint pFlags) =>
        DllImport.ApplyPostProcessing(pScene, pFlags);

    [NativeName("aiAttachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.AttachLogStream(LogStream* stream) =>
        (
            (delegate* unmanaged<LogStream*, void>)(
                _slots[1] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[1] = nativeContext.LoadFunction("aiAttachLogStream", "assimp")
            )
        )(stream);

    [NativeName("aiAttachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void AttachLogStream(LogStream* stream) => DllImport.AttachLogStream(stream);

    [NativeName("aiAttachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.AttachLogStream(Ref<LogStream> stream)
    {
        fixed (LogStream* __dsl_stream = stream)
        {
            ((IAssimp)this).AttachLogStream(__dsl_stream);
        }
    }

    [NativeName("aiAttachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void AttachLogStream(Ref<LogStream> stream) => DllImport.AttachLogStream(stream);

    [NativeName("aiCopyScene")]
    [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.CopyScene(Scene* pIn, Scene** pOut) =>
        (
            (delegate* unmanaged<Scene*, Scene**, void>)(
                _slots[2] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[2] = nativeContext.LoadFunction("aiCopyScene", "assimp")
            )
        )(pIn, pOut);

    [NativeName("aiCopyScene")]
    [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CopyScene(Scene* pIn, Scene** pOut) => DllImport.CopyScene(pIn, pOut);

    [NativeName("aiCopyScene")]
    [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.CopyScene(Ref<Scene> pIn, Ref2D<Scene> pOut)
    {
        fixed (Scene** __dsl_pOut = pOut)
        fixed (Scene* __dsl_pIn = pIn)
        {
            ((IAssimp)this).CopyScene(__dsl_pIn, __dsl_pOut);
        }
    }

    [NativeName("aiCopyScene")]
    [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CopyScene(Ref<Scene> pIn, Ref2D<Scene> pOut) =>
        DllImport.CopyScene(pIn, pOut);

    [NativeName("aiCreatePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<PropertyStore> IAssimp.CreatePropertyStore() =>
        (PropertyStore*)((IAssimp)this).CreatePropertyStoreRaw();

    [NativeName("aiCreatePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<PropertyStore> CreatePropertyStore() => DllImport.CreatePropertyStore();

    [NativeName("aiCreatePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    PropertyStore* IAssimp.CreatePropertyStoreRaw() =>
        (
            (delegate* unmanaged<PropertyStore*>)(
                _slots[3] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[3] = nativeContext.LoadFunction("aiCreatePropertyStore", "assimp")
            )
        )();

    [NativeName("aiCreatePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static PropertyStore* CreatePropertyStoreRaw() => DllImport.CreatePropertyStoreRaw();

    [NativeName("aiCreateQuaternionFromMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.CreateQuaternionFromMatrix(
        AssimpQuaternion* quat,
        Silk.NET.Maths.Matrix3X3<float>* mat
    ) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, Silk.NET.Maths.Matrix3X3<float>*, void>)(
                _slots[4] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[4] = nativeContext.LoadFunction(
                        "aiCreateQuaternionFromMatrix",
                        "assimp"
                    )
            )
        )(quat, mat);

    [NativeName("aiCreateQuaternionFromMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CreateQuaternionFromMatrix(
        AssimpQuaternion* quat,
        Silk.NET.Maths.Matrix3X3<float>* mat
    ) => DllImport.CreateQuaternionFromMatrix(quat, mat);

    [NativeName("aiCreateQuaternionFromMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.CreateQuaternionFromMatrix(
        Ref<AssimpQuaternion> quat,
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat
    )
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        fixed (AssimpQuaternion* __dsl_quat = quat)
        {
            ((IAssimp)this).CreateQuaternionFromMatrix(__dsl_quat, __dsl_mat);
        }
    }

    [NativeName("aiCreateQuaternionFromMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CreateQuaternionFromMatrix(
        Ref<AssimpQuaternion> quat,
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat
    ) => DllImport.CreateQuaternionFromMatrix(quat, mat);

    [NativeName("aiDecomposeMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.DecomposeMatrix(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling,
        AssimpQuaternion* rotation,
        System.Numerics.Vector3* position
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                System.Numerics.Vector3*,
                AssimpQuaternion*,
                System.Numerics.Vector3*,
                void>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction("aiDecomposeMatrix", "assimp")
            )
        )(mat, scaling, rotation, position);

    [NativeName("aiDecomposeMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DecomposeMatrix(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling,
        AssimpQuaternion* rotation,
        System.Numerics.Vector3* position
    ) => DllImport.DecomposeMatrix(mat, scaling, rotation, position);

    [NativeName("aiDecomposeMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.DecomposeMatrix(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<AssimpQuaternion> rotation,
        Ref<System.Numerics.Vector3> position
    )
    {
        fixed (System.Numerics.Vector3* __dsl_position = position)
        fixed (AssimpQuaternion* __dsl_rotation = rotation)
        fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).DecomposeMatrix(
                __dsl_mat,
                __dsl_scaling,
                __dsl_rotation,
                __dsl_position
            );
        }
    }

    [NativeName("aiDecomposeMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DecomposeMatrix(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<AssimpQuaternion> rotation,
        Ref<System.Numerics.Vector3> position
    ) => DllImport.DecomposeMatrix(mat, scaling, rotation, position);

    [NativeName("aiDetachAllLogStreams")]
    [NativeFunction("assimp", EntryPoint = "aiDetachAllLogStreams")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.DetachAllLogStreams() =>
        (
            (delegate* unmanaged<void>)(
                _slots[6] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[6] = nativeContext.LoadFunction("aiDetachAllLogStreams", "assimp")
            )
        )();

    [NativeName("aiDetachAllLogStreams")]
    [NativeFunction("assimp", EntryPoint = "aiDetachAllLogStreams")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DetachAllLogStreams() => DllImport.DetachAllLogStreams();

    [NativeName("aiDetachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.DetachLogStream(LogStream* stream) =>
        (
            (delegate* unmanaged<LogStream*, Return>)(
                _slots[7] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[7] = nativeContext.LoadFunction("aiDetachLogStream", "assimp")
            )
        )(stream);

    [NativeName("aiDetachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return DetachLogStream(LogStream* stream) => DllImport.DetachLogStream(stream);

    [NativeName("aiDetachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.DetachLogStream(Ref<LogStream> stream)
    {
        fixed (LogStream* __dsl_stream = stream)
        {
            return (Return)((IAssimp)this).DetachLogStream(__dsl_stream);
        }
    }

    [NativeName("aiDetachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return DetachLogStream(Ref<LogStream> stream) =>
        DllImport.DetachLogStream(stream);

    [NativeName("aiEnableVerboseLogging")]
    [NativeFunction("assimp", EntryPoint = "aiEnableVerboseLogging")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.EnableVerboseLogging(int d) =>
        (
            (delegate* unmanaged<int, void>)(
                _slots[8] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[8] = nativeContext.LoadFunction("aiEnableVerboseLogging", "assimp")
            )
        )(d);

    [NativeName("aiEnableVerboseLogging")]
    [NativeFunction("assimp", EntryPoint = "aiEnableVerboseLogging")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void EnableVerboseLogging(int d) => DllImport.EnableVerboseLogging(d);

    [NativeName("aiExportScene")]
    [NativeFunction("assimp", EntryPoint = "aiExportScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.ExportScene(
        Scene* pScene,
        sbyte* pFormatId,
        sbyte* pFileName,
        uint pPreprocessing
    ) =>
        (
            (delegate* unmanaged<Scene*, sbyte*, sbyte*, uint, Return>)(
                _slots[9] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[9] = nativeContext.LoadFunction("aiExportScene", "assimp")
            )
        )(pScene, pFormatId, pFileName, pPreprocessing);

    [NativeName("aiExportScene")]
    [NativeFunction("assimp", EntryPoint = "aiExportScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return ExportScene(
        Scene* pScene,
        sbyte* pFormatId,
        sbyte* pFileName,
        uint pPreprocessing
    ) => DllImport.ExportScene(pScene, pFormatId, pFileName, pPreprocessing);

    [NativeName("aiExportScene")]
    [NativeFunction("assimp", EntryPoint = "aiExportScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.ExportScene(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        Ref<sbyte> pFileName,
        uint pPreprocessing
    )
    {
        fixed (sbyte* __dsl_pFileName = pFileName)
        fixed (sbyte* __dsl_pFormatId = pFormatId)
        fixed (Scene* __dsl_pScene = pScene)
        {
            return (Return)
                ((IAssimp)this).ExportScene(
                    __dsl_pScene,
                    __dsl_pFormatId,
                    __dsl_pFileName,
                    pPreprocessing
                );
        }
    }

    [NativeName("aiExportScene")]
    [NativeFunction("assimp", EntryPoint = "aiExportScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return ExportScene(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        Ref<sbyte> pFileName,
        uint pPreprocessing
    ) => DllImport.ExportScene(pScene, pFormatId, pFileName, pPreprocessing);

    [NativeName("aiExportSceneEx")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.ExportSceneEx(
        Scene* pScene,
        sbyte* pFormatId,
        sbyte* pFileName,
        FileIO* pIO,
        uint pPreprocessing
    ) =>
        (
            (delegate* unmanaged<Scene*, sbyte*, sbyte*, FileIO*, uint, Return>)(
                _slots[10] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[10] = nativeContext.LoadFunction("aiExportSceneEx", "assimp")
            )
        )(pScene, pFormatId, pFileName, pIO, pPreprocessing);

    [NativeName("aiExportSceneEx")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return ExportSceneEx(
        Scene* pScene,
        sbyte* pFormatId,
        sbyte* pFileName,
        FileIO* pIO,
        uint pPreprocessing
    ) => DllImport.ExportSceneEx(pScene, pFormatId, pFileName, pIO, pPreprocessing);

    [NativeName("aiExportSceneEx")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.ExportSceneEx(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        Ref<sbyte> pFileName,
        Ref<FileIO> pIO,
        uint pPreprocessing
    )
    {
        fixed (FileIO* __dsl_pIO = pIO)
        fixed (sbyte* __dsl_pFileName = pFileName)
        fixed (sbyte* __dsl_pFormatId = pFormatId)
        fixed (Scene* __dsl_pScene = pScene)
        {
            return (Return)
                ((IAssimp)this).ExportSceneEx(
                    __dsl_pScene,
                    __dsl_pFormatId,
                    __dsl_pFileName,
                    __dsl_pIO,
                    pPreprocessing
                );
        }
    }

    [NativeName("aiExportSceneEx")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return ExportSceneEx(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        Ref<sbyte> pFileName,
        Ref<FileIO> pIO,
        uint pPreprocessing
    ) => DllImport.ExportSceneEx(pScene, pFormatId, pFileName, pIO, pPreprocessing);

    [NativeName("aiExportSceneToBlob")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ExportDataBlob* IAssimp.ExportSceneToBlob(
        Scene* pScene,
        sbyte* pFormatId,
        uint pPreprocessing
    ) =>
        (
            (delegate* unmanaged<Scene*, sbyte*, uint, ExportDataBlob*>)(
                _slots[11] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[11] = nativeContext.LoadFunction("aiExportSceneToBlob", "assimp")
            )
        )(pScene, pFormatId, pPreprocessing);

    [NativeName("aiExportSceneToBlob")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ExportDataBlob* ExportSceneToBlob(
        Scene* pScene,
        sbyte* pFormatId,
        uint pPreprocessing
    ) => DllImport.ExportSceneToBlob(pScene, pFormatId, pPreprocessing);

    [NativeName("aiExportSceneToBlob")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ExportDataBlob> IAssimp.ExportSceneToBlob(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        uint pPreprocessing
    )
    {
        fixed (sbyte* __dsl_pFormatId = pFormatId)
        fixed (Scene* __dsl_pScene = pScene)
        {
            return (ExportDataBlob*)
                ((IAssimp)this).ExportSceneToBlob(__dsl_pScene, __dsl_pFormatId, pPreprocessing);
        }
    }

    [NativeName("aiExportSceneToBlob")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ExportDataBlob> ExportSceneToBlob(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        uint pPreprocessing
    ) => DllImport.ExportSceneToBlob(pScene, pFormatId, pPreprocessing);

    [NativeName("aiFreeScene")]
    [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.FreeScene(Scene* pIn) =>
        (
            (delegate* unmanaged<Scene*, void>)(
                _slots[12] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[12] = nativeContext.LoadFunction("aiFreeScene", "assimp")
            )
        )(pIn);

    [NativeName("aiFreeScene")]
    [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeScene(Scene* pIn) => DllImport.FreeScene(pIn);

    [NativeName("aiFreeScene")]
    [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.FreeScene(Ref<Scene> pIn)
    {
        fixed (Scene* __dsl_pIn = pIn)
        {
            ((IAssimp)this).FreeScene(__dsl_pIn);
        }
    }

    [NativeName("aiFreeScene")]
    [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeScene(Ref<Scene> pIn) => DllImport.FreeScene(pIn);

    [NativeName("aiGetBranchName")]
    [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> IAssimp.GetBranchName() => (sbyte*)((IAssimp)this).GetBranchNameRaw();

    [NativeName("aiGetBranchName")]
    [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> GetBranchName() => DllImport.GetBranchName();

    [NativeName("aiGetBranchName")]
    [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* IAssimp.GetBranchNameRaw() =>
        (
            (delegate* unmanaged<sbyte*>)(
                _slots[13] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[13] = nativeContext.LoadFunction("aiGetBranchName", "assimp")
            )
        )();

    [NativeName("aiGetBranchName")]
    [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* GetBranchNameRaw() => DllImport.GetBranchNameRaw();

    [NativeName("aiGetCompileFlags")]
    [NativeFunction("assimp", EntryPoint = "aiGetCompileFlags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IAssimp.GetCompileFlags() =>
        (
            (delegate* unmanaged<uint>)(
                _slots[14] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[14] = nativeContext.LoadFunction("aiGetCompileFlags", "assimp")
            )
        )();

    [NativeName("aiGetCompileFlags")]
    [NativeFunction("assimp", EntryPoint = "aiGetCompileFlags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetCompileFlags() => DllImport.GetCompileFlags();

    [NativeName("aiGetEmbeddedTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Texture* IAssimp.GetEmbeddedTexture(Scene* pIn, sbyte* filename) =>
        (
            (delegate* unmanaged<Scene*, sbyte*, Texture*>)(
                _slots[15] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[15] = nativeContext.LoadFunction("aiGetEmbeddedTexture", "assimp")
            )
        )(pIn, filename);

    [NativeName("aiGetEmbeddedTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Texture* GetEmbeddedTexture(Scene* pIn, sbyte* filename) =>
        DllImport.GetEmbeddedTexture(pIn, filename);

    [NativeName("aiGetEmbeddedTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<Texture> IAssimp.GetEmbeddedTexture(Ref<Scene> pIn, Ref<sbyte> filename)
    {
        fixed (sbyte* __dsl_filename = filename)
        fixed (Scene* __dsl_pIn = pIn)
        {
            return (Texture*)((IAssimp)this).GetEmbeddedTexture(__dsl_pIn, __dsl_filename);
        }
    }

    [NativeName("aiGetEmbeddedTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<Texture> GetEmbeddedTexture(Ref<Scene> pIn, Ref<sbyte> filename) =>
        DllImport.GetEmbeddedTexture(pIn, filename);

    [NativeName("aiGetErrorString")]
    [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> IAssimp.GetErrorString() => (sbyte*)((IAssimp)this).GetErrorStringRaw();

    [NativeName("aiGetErrorString")]
    [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> GetErrorString() => DllImport.GetErrorString();

    [NativeName("aiGetErrorString")]
    [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* IAssimp.GetErrorStringRaw() =>
        (
            (delegate* unmanaged<sbyte*>)(
                _slots[16] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[16] = nativeContext.LoadFunction("aiGetErrorString", "assimp")
            )
        )();

    [NativeName("aiGetErrorString")]
    [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* GetErrorStringRaw() => DllImport.GetErrorStringRaw();

    [NativeName("aiGetExportFormatCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatCount")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    nuint IAssimp.GetExportFormatCount() =>
        (
            (delegate* unmanaged<nuint>)(
                _slots[17] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[17] = nativeContext.LoadFunction("aiGetExportFormatCount", "assimp")
            )
        )();

    [NativeName("aiGetExportFormatCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatCount")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static nuint GetExportFormatCount() => DllImport.GetExportFormatCount();

    [NativeName("aiGetExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ExportFormatDesc> IAssimp.GetExportFormatDescription(nuint pIndex) =>
        (ExportFormatDesc*)((IAssimp)this).GetExportFormatDescriptionRaw(pIndex);

    [NativeName("aiGetExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ExportFormatDesc> GetExportFormatDescription(nuint pIndex) =>
        DllImport.GetExportFormatDescription(pIndex);

    [NativeName("aiGetExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ExportFormatDesc* IAssimp.GetExportFormatDescriptionRaw(nuint pIndex) =>
        (
            (delegate* unmanaged<nuint, ExportFormatDesc*>)(
                _slots[18] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[18] = nativeContext.LoadFunction(
                        "aiGetExportFormatDescription",
                        "assimp"
                    )
            )
        )(pIndex);

    [NativeName("aiGetExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ExportFormatDesc* GetExportFormatDescriptionRaw(nuint pIndex) =>
        DllImport.GetExportFormatDescriptionRaw(pIndex);

    [NativeName("aiGetExtensionList")]
    [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.GetExtensionList(String* szOut) =>
        (
            (delegate* unmanaged<String*, void>)(
                _slots[19] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[19] = nativeContext.LoadFunction("aiGetExtensionList", "assimp")
            )
        )(szOut);

    [NativeName("aiGetExtensionList")]
    [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetExtensionList(String* szOut) => DllImport.GetExtensionList(szOut);

    [NativeName("aiGetExtensionList")]
    [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.GetExtensionList(Ref<String> szOut)
    {
        fixed (String* __dsl_szOut = szOut)
        {
            ((IAssimp)this).GetExtensionList(__dsl_szOut);
        }
    }

    [NativeName("aiGetExtensionList")]
    [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetExtensionList(Ref<String> szOut) => DllImport.GetExtensionList(szOut);

    [NativeName("aiGetImporterDesc")]
    [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ImporterDesc* IAssimp.GetImporterDesc(sbyte* extension) =>
        (
            (delegate* unmanaged<sbyte*, ImporterDesc*>)(
                _slots[20] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[20] = nativeContext.LoadFunction("aiGetImporterDesc", "assimp")
            )
        )(extension);

    [NativeName("aiGetImporterDesc")]
    [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ImporterDesc* GetImporterDesc(sbyte* extension) =>
        DllImport.GetImporterDesc(extension);

    [NativeName("aiGetImporterDesc")]
    [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ImporterDesc> IAssimp.GetImporterDesc(Ref<sbyte> extension)
    {
        fixed (sbyte* __dsl_extension = extension)
        {
            return (ImporterDesc*)((IAssimp)this).GetImporterDesc(__dsl_extension);
        }
    }

    [NativeName("aiGetImporterDesc")]
    [NativeFunction("assimp", EntryPoint = "aiGetImporterDesc")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ImporterDesc> GetImporterDesc(Ref<sbyte> extension) =>
        DllImport.GetImporterDesc(extension);

    [NativeName("aiGetImportFormatCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatCount")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    nuint IAssimp.GetImportFormatCount() =>
        (
            (delegate* unmanaged<nuint>)(
                _slots[21] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[21] = nativeContext.LoadFunction("aiGetImportFormatCount", "assimp")
            )
        )();

    [NativeName("aiGetImportFormatCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatCount")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static nuint GetImportFormatCount() => DllImport.GetImportFormatCount();

    [NativeName("aiGetImportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ImporterDesc> IAssimp.GetImportFormatDescription(nuint pIndex) =>
        (ImporterDesc*)((IAssimp)this).GetImportFormatDescriptionRaw(pIndex);

    [NativeName("aiGetImportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ImporterDesc> GetImportFormatDescription(nuint pIndex) =>
        DllImport.GetImportFormatDescription(pIndex);

    [NativeName("aiGetImportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ImporterDesc* IAssimp.GetImportFormatDescriptionRaw(nuint pIndex) =>
        (
            (delegate* unmanaged<nuint, ImporterDesc*>)(
                _slots[22] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[22] = nativeContext.LoadFunction(
                        "aiGetImportFormatDescription",
                        "assimp"
                    )
            )
        )(pIndex);

    [NativeName("aiGetImportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ImporterDesc* GetImportFormatDescriptionRaw(nuint pIndex) =>
        DllImport.GetImportFormatDescriptionRaw(pIndex);

    [NativeName("aiGetLegalString")]
    [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> IAssimp.GetLegalString() => (sbyte*)((IAssimp)this).GetLegalStringRaw();

    [NativeName("aiGetLegalString")]
    [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> GetLegalString() => DllImport.GetLegalString();

    [NativeName("aiGetLegalString")]
    [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* IAssimp.GetLegalStringRaw() =>
        (
            (delegate* unmanaged<sbyte*>)(
                _slots[23] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[23] = nativeContext.LoadFunction("aiGetLegalString", "assimp")
            )
        )();

    [NativeName("aiGetLegalString")]
    [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* GetLegalStringRaw() => DllImport.GetLegalStringRaw();

    [NativeName("aiGetMaterialColor")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialColor(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        System.Numerics.Vector4* pOut
    ) =>
        (
            (delegate* unmanaged<Material*, sbyte*, uint, uint, System.Numerics.Vector4*, Return>)(
                _slots[24] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[24] = nativeContext.LoadFunction("aiGetMaterialColor", "assimp")
            )
        )(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMaterialColor")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialColor(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        System.Numerics.Vector4* pOut
    ) => DllImport.GetMaterialColor(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMaterialColor")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialColor(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<System.Numerics.Vector4> pOut
    )
    {
        fixed (System.Numerics.Vector4* __dsl_pOut = pOut)
        fixed (sbyte* __dsl_pKey = pKey)
        fixed (Material* __dsl_pMat = pMat)
        {
            return (Return)
                ((IAssimp)this).GetMaterialColor(__dsl_pMat, __dsl_pKey, type, index, __dsl_pOut);
        }
    }

    [NativeName("aiGetMaterialColor")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialColor(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<System.Numerics.Vector4> pOut
    ) => DllImport.GetMaterialColor(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMaterialFloatArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialFloatArray(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        float* pOut,
        uint* pMax
    ) =>
        (
            (delegate* unmanaged<Material*, sbyte*, uint, uint, float*, uint*, Return>)(
                _slots[25] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[25] = nativeContext.LoadFunction("aiGetMaterialFloatArray", "assimp")
            )
        )(pMat, pKey, type, index, pOut, pMax);

    [NativeName("aiGetMaterialFloatArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialFloatArray(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        float* pOut,
        uint* pMax
    ) => DllImport.GetMaterialFloatArray(pMat, pKey, type, index, pOut, pMax);

    [NativeName("aiGetMaterialFloatArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialFloatArray(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<float> pOut,
        Ref<uint> pMax
    )
    {
        fixed (uint* __dsl_pMax = pMax)
        fixed (float* __dsl_pOut = pOut)
        fixed (sbyte* __dsl_pKey = pKey)
        fixed (Material* __dsl_pMat = pMat)
        {
            return (Return)
                ((IAssimp)this).GetMaterialFloatArray(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut,
                    __dsl_pMax
                );
        }
    }

    [NativeName("aiGetMaterialFloatArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialFloatArray(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<float> pOut,
        Ref<uint> pMax
    ) => DllImport.GetMaterialFloatArray(pMat, pKey, type, index, pOut, pMax);

    [NativeName("aiGetMaterialIntegerArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialIntegerArray(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        int* pOut,
        uint* pMax
    ) =>
        (
            (delegate* unmanaged<Material*, sbyte*, uint, uint, int*, uint*, Return>)(
                _slots[26] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[26] = nativeContext.LoadFunction("aiGetMaterialIntegerArray", "assimp")
            )
        )(pMat, pKey, type, index, pOut, pMax);

    [NativeName("aiGetMaterialIntegerArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialIntegerArray(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        int* pOut,
        uint* pMax
    ) => DllImport.GetMaterialIntegerArray(pMat, pKey, type, index, pOut, pMax);

    [NativeName("aiGetMaterialIntegerArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialIntegerArray(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<int> pOut,
        Ref<uint> pMax
    )
    {
        fixed (uint* __dsl_pMax = pMax)
        fixed (int* __dsl_pOut = pOut)
        fixed (sbyte* __dsl_pKey = pKey)
        fixed (Material* __dsl_pMat = pMat)
        {
            return (Return)
                ((IAssimp)this).GetMaterialIntegerArray(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut,
                    __dsl_pMax
                );
        }
    }

    [NativeName("aiGetMaterialIntegerArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialIntegerArray(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<int> pOut,
        Ref<uint> pMax
    ) => DllImport.GetMaterialIntegerArray(pMat, pKey, type, index, pOut, pMax);

    [NativeName("aiGetMaterialProperty")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialProperty(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        MaterialProperty** pPropOut
    ) =>
        (
            (delegate* unmanaged<Material*, sbyte*, uint, uint, MaterialProperty**, Return>)(
                _slots[27] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[27] = nativeContext.LoadFunction("aiGetMaterialProperty", "assimp")
            )
        )(pMat, pKey, type, index, pPropOut);

    [NativeName("aiGetMaterialProperty")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialProperty(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        MaterialProperty** pPropOut
    ) => DllImport.GetMaterialProperty(pMat, pKey, type, index, pPropOut);

    [NativeName("aiGetMaterialProperty")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialProperty(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref2D<MaterialProperty> pPropOut
    )
    {
        fixed (MaterialProperty** __dsl_pPropOut = pPropOut)
        fixed (sbyte* __dsl_pKey = pKey)
        fixed (Material* __dsl_pMat = pMat)
        {
            return (Return)
                ((IAssimp)this).GetMaterialProperty(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pPropOut
                );
        }
    }

    [NativeName("aiGetMaterialProperty")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialProperty(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref2D<MaterialProperty> pPropOut
    ) => DllImport.GetMaterialProperty(pMat, pKey, type, index, pPropOut);

    [NativeName("aiGetMaterialString")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialString(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        String* pOut
    ) =>
        (
            (delegate* unmanaged<Material*, sbyte*, uint, uint, String*, Return>)(
                _slots[28] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[28] = nativeContext.LoadFunction("aiGetMaterialString", "assimp")
            )
        )(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMaterialString")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialString(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        String* pOut
    ) => DllImport.GetMaterialString(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMaterialString")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialString(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<String> pOut
    )
    {
        fixed (String* __dsl_pOut = pOut)
        fixed (sbyte* __dsl_pKey = pKey)
        fixed (Material* __dsl_pMat = pMat)
        {
            return (Return)
                ((IAssimp)this).GetMaterialString(__dsl_pMat, __dsl_pKey, type, index, __dsl_pOut);
        }
    }

    [NativeName("aiGetMaterialString")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialString(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<String> pOut
    ) => DllImport.GetMaterialString(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMaterialTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialTexture(
        Material* mat,
        TextureType type,
        uint index,
        String* path,
        TextureMapping* mapping = null,
        uint* uvindex = null,
        float* blend = null,
        TextureOp* op = null,
        TextureMapMode* mapmode = null,
        uint* flags = null
    ) =>
        (
            (delegate* unmanaged<
                Material*,
                TextureType,
                uint,
                String*,
                TextureMapping*,
                uint*,
                float*,
                TextureOp*,
                TextureMapMode*,
                uint*,
                Return>)(
                _slots[29] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[29] = nativeContext.LoadFunction("aiGetMaterialTexture", "assimp")
            )
        )(mat, type, index, path, mapping, uvindex, blend, op, mapmode, flags);

    [NativeName("aiGetMaterialTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialTexture(
        Material* mat,
        TextureType type,
        uint index,
        String* path,
        TextureMapping* mapping = null,
        uint* uvindex = null,
        float* blend = null,
        TextureOp* op = null,
        TextureMapMode* mapmode = null,
        uint* flags = null
    ) =>
        DllImport.GetMaterialTexture(
            mat,
            type,
            index,
            path,
            mapping,
            uvindex,
            blend,
            op,
            mapmode,
            flags
        );

    [NativeName("aiGetMaterialTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialTexture(
        Ref<Material> mat,
        TextureType type,
        uint index,
        Ref<String> path,
        Ref<TextureMapping> mapping = null,
        Ref<uint> uvindex = null,
        Ref<float> blend = null,
        Ref<TextureOp> op = null,
        Ref<TextureMapMode> mapmode = null,
        Ref<uint> flags = null
    )
    {
        fixed (uint* __dsl_flags = flags)
        fixed (TextureMapMode* __dsl_mapmode = mapmode)
        fixed (TextureOp* __dsl_op = op)
        fixed (float* __dsl_blend = blend)
        fixed (uint* __dsl_uvindex = uvindex)
        fixed (TextureMapping* __dsl_mapping = mapping)
        fixed (String* __dsl_path = path)
        fixed (Material* __dsl_mat = mat)
        {
            return (Return)
                ((IAssimp)this).GetMaterialTexture(
                    __dsl_mat,
                    type,
                    index,
                    __dsl_path,
                    __dsl_mapping,
                    __dsl_uvindex,
                    __dsl_blend,
                    __dsl_op,
                    __dsl_mapmode,
                    __dsl_flags
                );
        }
    }

    [NativeName("aiGetMaterialTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialTexture(
        Ref<Material> mat,
        TextureType type,
        uint index,
        Ref<String> path,
        Ref<TextureMapping> mapping = null,
        Ref<uint> uvindex = null,
        Ref<float> blend = null,
        Ref<TextureOp> op = null,
        Ref<TextureMapMode> mapmode = null,
        Ref<uint> flags = null
    ) =>
        DllImport.GetMaterialTexture(
            mat,
            type,
            index,
            path,
            mapping,
            uvindex,
            blend,
            op,
            mapmode,
            flags
        );

    [NativeName("aiGetMaterialTextureCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IAssimp.GetMaterialTextureCount(Material* pMat, TextureType type) =>
        (
            (delegate* unmanaged<Material*, TextureType, uint>)(
                _slots[30] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[30] = nativeContext.LoadFunction("aiGetMaterialTextureCount", "assimp")
            )
        )(pMat, type);

    [NativeName("aiGetMaterialTextureCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetMaterialTextureCount(Material* pMat, TextureType type) =>
        DllImport.GetMaterialTextureCount(pMat, type);

    [NativeName("aiGetMaterialTextureCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IAssimp.GetMaterialTextureCount(Ref<Material> pMat, TextureType type)
    {
        fixed (Material* __dsl_pMat = pMat)
        {
            return (uint)((IAssimp)this).GetMaterialTextureCount(__dsl_pMat, type);
        }
    }

    [NativeName("aiGetMaterialTextureCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetMaterialTextureCount(Ref<Material> pMat, TextureType type) =>
        DllImport.GetMaterialTextureCount(pMat, type);

    [NativeName("aiGetMaterialUVTransform")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialUVTransform(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        UVTransform* pOut
    ) =>
        (
            (delegate* unmanaged<Material*, sbyte*, uint, uint, UVTransform*, Return>)(
                _slots[31] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[31] = nativeContext.LoadFunction("aiGetMaterialUVTransform", "assimp")
            )
        )(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMaterialUVTransform")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialUVTransform(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        UVTransform* pOut
    ) => DllImport.GetMaterialUVTransform(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMaterialUVTransform")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Return IAssimp.GetMaterialUVTransform(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<UVTransform> pOut
    )
    {
        fixed (UVTransform* __dsl_pOut = pOut)
        fixed (sbyte* __dsl_pKey = pKey)
        fixed (Material* __dsl_pMat = pMat)
        {
            return (Return)
                ((IAssimp)this).GetMaterialUVTransform(
                    __dsl_pMat,
                    __dsl_pKey,
                    type,
                    index,
                    __dsl_pOut
                );
        }
    }

    [NativeName("aiGetMaterialUVTransform")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Return GetMaterialUVTransform(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<UVTransform> pOut
    ) => DllImport.GetMaterialUVTransform(pMat, pKey, type, index, pOut);

    [NativeName("aiGetMemoryRequirements")]
    [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.GetMemoryRequirements(Scene* pIn, MemoryInfo* @in) =>
        (
            (delegate* unmanaged<Scene*, MemoryInfo*, void>)(
                _slots[32] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[32] = nativeContext.LoadFunction("aiGetMemoryRequirements", "assimp")
            )
        )(pIn, @in);

    [NativeName("aiGetMemoryRequirements")]
    [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetMemoryRequirements(Scene* pIn, MemoryInfo* @in) =>
        DllImport.GetMemoryRequirements(pIn, @in);

    [NativeName("aiGetMemoryRequirements")]
    [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.GetMemoryRequirements(Ref<Scene> pIn, Ref<MemoryInfo> @in)
    {
        fixed (MemoryInfo* __dsl_in = @in)
        fixed (Scene* __dsl_pIn = pIn)
        {
            ((IAssimp)this).GetMemoryRequirements(__dsl_pIn, __dsl_in);
        }
    }

    [NativeName("aiGetMemoryRequirements")]
    [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetMemoryRequirements(Ref<Scene> pIn, Ref<MemoryInfo> @in) =>
        DllImport.GetMemoryRequirements(pIn, @in);

    [NativeName("aiGetPredefinedLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    LogStream IAssimp.GetPredefinedLogStream(DefaultLogStream pStreams, sbyte* file) =>
        (
            (delegate* unmanaged<DefaultLogStream, sbyte*, LogStream>)(
                _slots[33] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[33] = nativeContext.LoadFunction("aiGetPredefinedLogStream", "assimp")
            )
        )(pStreams, file);

    [NativeName("aiGetPredefinedLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static LogStream GetPredefinedLogStream(DefaultLogStream pStreams, sbyte* file) =>
        DllImport.GetPredefinedLogStream(pStreams, file);

    [NativeName("aiGetPredefinedLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    LogStream IAssimp.GetPredefinedLogStream(DefaultLogStream pStreams, Ref<sbyte> file)
    {
        fixed (sbyte* __dsl_file = file)
        {
            return (LogStream)((IAssimp)this).GetPredefinedLogStream(pStreams, __dsl_file);
        }
    }

    [NativeName("aiGetPredefinedLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static LogStream GetPredefinedLogStream(DefaultLogStream pStreams, Ref<sbyte> file) =>
        DllImport.GetPredefinedLogStream(pStreams, file);

    [NativeName("aiGetVersionMajor")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionMajor")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IAssimp.GetVersionMajor() =>
        (
            (delegate* unmanaged<uint>)(
                _slots[34] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[34] = nativeContext.LoadFunction("aiGetVersionMajor", "assimp")
            )
        )();

    [NativeName("aiGetVersionMajor")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionMajor")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetVersionMajor() => DllImport.GetVersionMajor();

    [NativeName("aiGetVersionMinor")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionMinor")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IAssimp.GetVersionMinor() =>
        (
            (delegate* unmanaged<uint>)(
                _slots[35] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[35] = nativeContext.LoadFunction("aiGetVersionMinor", "assimp")
            )
        )();

    [NativeName("aiGetVersionMinor")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionMinor")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetVersionMinor() => DllImport.GetVersionMinor();

    [NativeName("aiGetVersionPatch")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionPatch")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IAssimp.GetVersionPatch() =>
        (
            (delegate* unmanaged<uint>)(
                _slots[36] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[36] = nativeContext.LoadFunction("aiGetVersionPatch", "assimp")
            )
        )();

    [NativeName("aiGetVersionPatch")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionPatch")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetVersionPatch() => DllImport.GetVersionPatch();

    [NativeName("aiGetVersionRevision")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionRevision")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IAssimp.GetVersionRevision() =>
        (
            (delegate* unmanaged<uint>)(
                _slots[37] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[37] = nativeContext.LoadFunction("aiGetVersionRevision", "assimp")
            )
        )();

    [NativeName("aiGetVersionRevision")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionRevision")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetVersionRevision() => DllImport.GetVersionRevision();

    [NativeName("aiIdentityMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.IdentityMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat) =>
        (
            (delegate* unmanaged<Silk.NET.Maths.Matrix3X3<float>*, void>)(
                _slots[38] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[38] = nativeContext.LoadFunction("aiIdentityMatrix3", "assimp")
            )
        )(mat);

    [NativeName("aiIdentityMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void IdentityMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat) =>
        DllImport.IdentityMatrix3(mat);

    [NativeName("aiIdentityMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.IdentityMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            ((IAssimp)this).IdentityMatrix3(__dsl_mat);
        }
    }

    [NativeName("aiIdentityMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void IdentityMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat) =>
        DllImport.IdentityMatrix3(mat);

    [NativeName("aiIdentityMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.IdentityMatrix4(System.Numerics.Matrix4x4* mat) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, void>)(
                _slots[39] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[39] = nativeContext.LoadFunction("aiIdentityMatrix4", "assimp")
            )
        )(mat);

    [NativeName("aiIdentityMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void IdentityMatrix4(System.Numerics.Matrix4x4* mat) =>
        DllImport.IdentityMatrix4(mat);

    [NativeName("aiIdentityMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.IdentityMatrix4(Ref<System.Numerics.Matrix4x4> mat)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).IdentityMatrix4(__dsl_mat);
        }
    }

    [NativeName("aiIdentityMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void IdentityMatrix4(Ref<System.Numerics.Matrix4x4> mat) =>
        DllImport.IdentityMatrix4(mat);

    [NativeName("aiImportFile")]
    [NativeFunction("assimp", EntryPoint = "aiImportFile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Scene* IAssimp.ImportFile(sbyte* pFile, uint pFlags) =>
        (
            (delegate* unmanaged<sbyte*, uint, Scene*>)(
                _slots[40] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[40] = nativeContext.LoadFunction("aiImportFile", "assimp")
            )
        )(pFile, pFlags);

    [NativeName("aiImportFile")]
    [NativeFunction("assimp", EntryPoint = "aiImportFile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Scene* ImportFile(sbyte* pFile, uint pFlags) =>
        DllImport.ImportFile(pFile, pFlags);

    [NativeName("aiImportFile")]
    [NativeFunction("assimp", EntryPoint = "aiImportFile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<Scene> IAssimp.ImportFile(Ref<sbyte> pFile, uint pFlags)
    {
        fixed (sbyte* __dsl_pFile = pFile)
        {
            return (Scene*)((IAssimp)this).ImportFile(__dsl_pFile, pFlags);
        }
    }

    [NativeName("aiImportFile")]
    [NativeFunction("assimp", EntryPoint = "aiImportFile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<Scene> ImportFile(Ref<sbyte> pFile, uint pFlags) =>
        DllImport.ImportFile(pFile, pFlags);

    [NativeName("aiImportFileEx")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Scene* IAssimp.ImportFileEx(sbyte* pFile, uint pFlags, FileIO* pFS) =>
        (
            (delegate* unmanaged<sbyte*, uint, FileIO*, Scene*>)(
                _slots[41] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[41] = nativeContext.LoadFunction("aiImportFileEx", "assimp")
            )
        )(pFile, pFlags, pFS);

    [NativeName("aiImportFileEx")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Scene* ImportFileEx(sbyte* pFile, uint pFlags, FileIO* pFS) =>
        DllImport.ImportFileEx(pFile, pFlags, pFS);

    [NativeName("aiImportFileEx")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<Scene> IAssimp.ImportFileEx(Ref<sbyte> pFile, uint pFlags, Ref<FileIO> pFS)
    {
        fixed (FileIO* __dsl_pFS = pFS)
        fixed (sbyte* __dsl_pFile = pFile)
        {
            return (Scene*)((IAssimp)this).ImportFileEx(__dsl_pFile, pFlags, __dsl_pFS);
        }
    }

    [NativeName("aiImportFileEx")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<Scene> ImportFileEx(Ref<sbyte> pFile, uint pFlags, Ref<FileIO> pFS) =>
        DllImport.ImportFileEx(pFile, pFlags, pFS);

    [NativeName("aiImportFileExWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Scene* IAssimp.ImportFileExWithProperties(
        sbyte* pFile,
        uint pFlags,
        FileIO* pFS,
        PropertyStore* pProps
    ) =>
        (
            (delegate* unmanaged<sbyte*, uint, FileIO*, PropertyStore*, Scene*>)(
                _slots[42] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[42] = nativeContext.LoadFunction(
                        "aiImportFileExWithProperties",
                        "assimp"
                    )
            )
        )(pFile, pFlags, pFS, pProps);

    [NativeName("aiImportFileExWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Scene* ImportFileExWithProperties(
        sbyte* pFile,
        uint pFlags,
        FileIO* pFS,
        PropertyStore* pProps
    ) => DllImport.ImportFileExWithProperties(pFile, pFlags, pFS, pProps);

    [NativeName("aiImportFileExWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<Scene> IAssimp.ImportFileExWithProperties(
        Ref<sbyte> pFile,
        uint pFlags,
        Ref<FileIO> pFS,
        Ref<PropertyStore> pProps
    )
    {
        fixed (PropertyStore* __dsl_pProps = pProps)
        fixed (FileIO* __dsl_pFS = pFS)
        fixed (sbyte* __dsl_pFile = pFile)
        {
            return (Scene*)
                ((IAssimp)this).ImportFileExWithProperties(
                    __dsl_pFile,
                    pFlags,
                    __dsl_pFS,
                    __dsl_pProps
                );
        }
    }

    [NativeName("aiImportFileExWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<Scene> ImportFileExWithProperties(
        Ref<sbyte> pFile,
        uint pFlags,
        Ref<FileIO> pFS,
        Ref<PropertyStore> pProps
    ) => DllImport.ImportFileExWithProperties(pFile, pFlags, pFS, pProps);

    [NativeName("aiImportFileFromMemory")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Scene* IAssimp.ImportFileFromMemory(sbyte* pBuffer, uint pLength, uint pFlags, sbyte* pHint) =>
        (
            (delegate* unmanaged<sbyte*, uint, uint, sbyte*, Scene*>)(
                _slots[43] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[43] = nativeContext.LoadFunction("aiImportFileFromMemory", "assimp")
            )
        )(pBuffer, pLength, pFlags, pHint);

    [NativeName("aiImportFileFromMemory")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Scene* ImportFileFromMemory(
        sbyte* pBuffer,
        uint pLength,
        uint pFlags,
        sbyte* pHint
    ) => DllImport.ImportFileFromMemory(pBuffer, pLength, pFlags, pHint);

    [NativeName("aiImportFileFromMemory")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<Scene> IAssimp.ImportFileFromMemory(
        Ref<sbyte> pBuffer,
        uint pLength,
        uint pFlags,
        Ref<sbyte> pHint
    )
    {
        fixed (sbyte* __dsl_pHint = pHint)
        fixed (sbyte* __dsl_pBuffer = pBuffer)
        {
            return (Scene*)
                ((IAssimp)this).ImportFileFromMemory(__dsl_pBuffer, pLength, pFlags, __dsl_pHint);
        }
    }

    [NativeName("aiImportFileFromMemory")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<Scene> ImportFileFromMemory(
        Ref<sbyte> pBuffer,
        uint pLength,
        uint pFlags,
        Ref<sbyte> pHint
    ) => DllImport.ImportFileFromMemory(pBuffer, pLength, pFlags, pHint);

    [NativeName("aiImportFileFromMemoryWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Scene* IAssimp.ImportFileFromMemoryWithProperties(
        sbyte* pBuffer,
        uint pLength,
        uint pFlags,
        sbyte* pHint,
        PropertyStore* pProps
    ) =>
        (
            (delegate* unmanaged<sbyte*, uint, uint, sbyte*, PropertyStore*, Scene*>)(
                _slots[44] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[44] = nativeContext.LoadFunction(
                        "aiImportFileFromMemoryWithProperties",
                        "assimp"
                    )
            )
        )(pBuffer, pLength, pFlags, pHint, pProps);

    [NativeName("aiImportFileFromMemoryWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Scene* ImportFileFromMemoryWithProperties(
        sbyte* pBuffer,
        uint pLength,
        uint pFlags,
        sbyte* pHint,
        PropertyStore* pProps
    ) => DllImport.ImportFileFromMemoryWithProperties(pBuffer, pLength, pFlags, pHint, pProps);

    [NativeName("aiImportFileFromMemoryWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<Scene> IAssimp.ImportFileFromMemoryWithProperties(
        Ref<sbyte> pBuffer,
        uint pLength,
        uint pFlags,
        Ref<sbyte> pHint,
        Ref<PropertyStore> pProps
    )
    {
        fixed (PropertyStore* __dsl_pProps = pProps)
        fixed (sbyte* __dsl_pHint = pHint)
        fixed (sbyte* __dsl_pBuffer = pBuffer)
        {
            return (Scene*)
                ((IAssimp)this).ImportFileFromMemoryWithProperties(
                    __dsl_pBuffer,
                    pLength,
                    pFlags,
                    __dsl_pHint,
                    __dsl_pProps
                );
        }
    }

    [NativeName("aiImportFileFromMemoryWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<Scene> ImportFileFromMemoryWithProperties(
        Ref<sbyte> pBuffer,
        uint pLength,
        uint pFlags,
        Ref<sbyte> pHint,
        Ref<PropertyStore> pProps
    ) => DllImport.ImportFileFromMemoryWithProperties(pBuffer, pLength, pFlags, pHint, pProps);

    [NativeName("aiIsExtensionSupported")]
    [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.IsExtensionSupported(sbyte* szExtension) =>
        (
            (delegate* unmanaged<sbyte*, int>)(
                _slots[45] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[45] = nativeContext.LoadFunction("aiIsExtensionSupported", "assimp")
            )
        )(szExtension);

    [NativeName("aiIsExtensionSupported")]
    [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int IsExtensionSupported(sbyte* szExtension) =>
        DllImport.IsExtensionSupported(szExtension);

    [NativeName("aiIsExtensionSupported")]
    [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.IsExtensionSupported(Ref<sbyte> szExtension)
    {
        fixed (sbyte* __dsl_szExtension = szExtension)
        {
            return (int)((IAssimp)this).IsExtensionSupported(__dsl_szExtension);
        }
    }

    [NativeName("aiIsExtensionSupported")]
    [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int IsExtensionSupported(Ref<sbyte> szExtension) =>
        DllImport.IsExtensionSupported(szExtension);

    [NativeName("aiMatrix3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix3AreEqual(
        Silk.NET.Maths.Matrix3X3<float>* a,
        Silk.NET.Maths.Matrix3X3<float>* b
    ) =>
        (
            (delegate* unmanaged<
                Silk.NET.Maths.Matrix3X3<float>*,
                Silk.NET.Maths.Matrix3X3<float>*,
                int>)(
                _slots[46] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[46] = nativeContext.LoadFunction("aiMatrix3AreEqual", "assimp")
            )
        )(a, b);

    [NativeName("aiMatrix3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix3AreEqual(
        Silk.NET.Maths.Matrix3X3<float>* a,
        Silk.NET.Maths.Matrix3X3<float>* b
    ) => DllImport.Matrix3AreEqual(a, b);

    [NativeName("aiMatrix3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix3AreEqual(
        Ref<Silk.NET.Maths.Matrix3X3<float>> a,
        Ref<Silk.NET.Maths.Matrix3X3<float>> b
    )
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_b = b)
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_a = a)
        {
            return (int)((IAssimp)this).Matrix3AreEqual(__dsl_a, __dsl_b);
        }
    }

    [NativeName("aiMatrix3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix3AreEqual(
        Ref<Silk.NET.Maths.Matrix3X3<float>> a,
        Ref<Silk.NET.Maths.Matrix3X3<float>> b
    ) => DllImport.Matrix3AreEqual(a, b);

    [NativeName("aiMatrix3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix3AreEqualEpsilon(
        Silk.NET.Maths.Matrix3X3<float>* a,
        Silk.NET.Maths.Matrix3X3<float>* b,
        float epsilon
    ) =>
        (
            (delegate* unmanaged<
                Silk.NET.Maths.Matrix3X3<float>*,
                Silk.NET.Maths.Matrix3X3<float>*,
                float,
                int>)(
                _slots[47] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[47] = nativeContext.LoadFunction("aiMatrix3AreEqualEpsilon", "assimp")
            )
        )(a, b, epsilon);

    [NativeName("aiMatrix3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix3AreEqualEpsilon(
        Silk.NET.Maths.Matrix3X3<float>* a,
        Silk.NET.Maths.Matrix3X3<float>* b,
        float epsilon
    ) => DllImport.Matrix3AreEqualEpsilon(a, b, epsilon);

    [NativeName("aiMatrix3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix3AreEqualEpsilon(
        Ref<Silk.NET.Maths.Matrix3X3<float>> a,
        Ref<Silk.NET.Maths.Matrix3X3<float>> b,
        float epsilon
    )
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_b = b)
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_a = a)
        {
            return (int)((IAssimp)this).Matrix3AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
        }
    }

    [NativeName("aiMatrix3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix3AreEqualEpsilon(
        Ref<Silk.NET.Maths.Matrix3X3<float>> a,
        Ref<Silk.NET.Maths.Matrix3X3<float>> b,
        float epsilon
    ) => DllImport.Matrix3AreEqualEpsilon(a, b, epsilon);

    [NativeName("aiMatrix3Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Matrix3Determinant(Silk.NET.Maths.Matrix3X3<float>* mat) =>
        (
            (delegate* unmanaged<Silk.NET.Maths.Matrix3X3<float>*, float>)(
                _slots[48] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[48] = nativeContext.LoadFunction("aiMatrix3Determinant", "assimp")
            )
        )(mat);

    [NativeName("aiMatrix3Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Matrix3Determinant(Silk.NET.Maths.Matrix3X3<float>* mat) =>
        DllImport.Matrix3Determinant(mat);

    [NativeName("aiMatrix3Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Matrix3Determinant(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            return (float)((IAssimp)this).Matrix3Determinant(__dsl_mat);
        }
    }

    [NativeName("aiMatrix3Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Matrix3Determinant(Ref<Silk.NET.Maths.Matrix3X3<float>> mat) =>
        DllImport.Matrix3Determinant(mat);

    [NativeName("aiMatrix3FromMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3FromMatrix4(
        Silk.NET.Maths.Matrix3X3<float>* dst,
        System.Numerics.Matrix4x4* mat
    ) =>
        (
            (delegate* unmanaged<
                Silk.NET.Maths.Matrix3X3<float>*,
                System.Numerics.Matrix4x4*,
                void>)(
                _slots[49] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[49] = nativeContext.LoadFunction("aiMatrix3FromMatrix4", "assimp")
            )
        )(dst, mat);

    [NativeName("aiMatrix3FromMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3FromMatrix4(
        Silk.NET.Maths.Matrix3X3<float>* dst,
        System.Numerics.Matrix4x4* mat
    ) => DllImport.Matrix3FromMatrix4(dst, mat);

    [NativeName("aiMatrix3FromMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3FromMatrix4(
        Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
        Ref<System.Numerics.Matrix4x4> mat
    )
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_dst = dst)
        {
            ((IAssimp)this).Matrix3FromMatrix4(__dsl_dst, __dsl_mat);
        }
    }

    [NativeName("aiMatrix3FromMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3FromMatrix4(
        Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
        Ref<System.Numerics.Matrix4x4> mat
    ) => DllImport.Matrix3FromMatrix4(dst, mat);

    [NativeName("aiMatrix3FromQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3FromQuaternion(Silk.NET.Maths.Matrix3X3<float>* mat, AssimpQuaternion* q) =>
        (
            (delegate* unmanaged<Silk.NET.Maths.Matrix3X3<float>*, AssimpQuaternion*, void>)(
                _slots[50] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[50] = nativeContext.LoadFunction("aiMatrix3FromQuaternion", "assimp")
            )
        )(mat, q);

    [NativeName("aiMatrix3FromQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3FromQuaternion(
        Silk.NET.Maths.Matrix3X3<float>* mat,
        AssimpQuaternion* q
    ) => DllImport.Matrix3FromQuaternion(mat, q);

    [NativeName("aiMatrix3FromQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3FromQuaternion(
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
        Ref<AssimpQuaternion> q
    )
    {
        fixed (AssimpQuaternion* __dsl_q = q)
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix3FromQuaternion(__dsl_mat, __dsl_q);
        }
    }

    [NativeName("aiMatrix3FromQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3FromQuaternion(
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
        Ref<AssimpQuaternion> q
    ) => DllImport.Matrix3FromQuaternion(mat, q);

    [NativeName("aiMatrix3FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3FromRotationAroundAxis(
        Silk.NET.Maths.Matrix3X3<float>* mat,
        System.Numerics.Vector3* axis,
        float angle
    ) =>
        (
            (delegate* unmanaged<
                Silk.NET.Maths.Matrix3X3<float>*,
                System.Numerics.Vector3*,
                float,
                void>)(
                _slots[51] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[51] = nativeContext.LoadFunction(
                        "aiMatrix3FromRotationAroundAxis",
                        "assimp"
                    )
            )
        )(mat, axis, angle);

    [NativeName("aiMatrix3FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3FromRotationAroundAxis(
        Silk.NET.Maths.Matrix3X3<float>* mat,
        System.Numerics.Vector3* axis,
        float angle
    ) => DllImport.Matrix3FromRotationAroundAxis(mat, axis, angle);

    [NativeName("aiMatrix3FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3FromRotationAroundAxis(
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
        Ref<System.Numerics.Vector3> axis,
        float angle
    )
    {
        fixed (System.Numerics.Vector3* __dsl_axis = axis)
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix3FromRotationAroundAxis(__dsl_mat, __dsl_axis, angle);
        }
    }

    [NativeName("aiMatrix3FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3FromRotationAroundAxis(
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
        Ref<System.Numerics.Vector3> axis,
        float angle
    ) => DllImport.Matrix3FromRotationAroundAxis(mat, axis, angle);

    [NativeName("aiMatrix3FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3FromTo(
        Silk.NET.Maths.Matrix3X3<float>* mat,
        System.Numerics.Vector3* from,
        System.Numerics.Vector3* to
    ) =>
        (
            (delegate* unmanaged<
                Silk.NET.Maths.Matrix3X3<float>*,
                System.Numerics.Vector3*,
                System.Numerics.Vector3*,
                void>)(
                _slots[52] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[52] = nativeContext.LoadFunction("aiMatrix3FromTo", "assimp")
            )
        )(mat, from, to);

    [NativeName("aiMatrix3FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3FromTo(
        Silk.NET.Maths.Matrix3X3<float>* mat,
        System.Numerics.Vector3* from,
        System.Numerics.Vector3* to
    ) => DllImport.Matrix3FromTo(mat, from, to);

    [NativeName("aiMatrix3FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3FromTo(
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
        Ref<System.Numerics.Vector3> from,
        Ref<System.Numerics.Vector3> to
    )
    {
        fixed (System.Numerics.Vector3* __dsl_to = to)
        fixed (System.Numerics.Vector3* __dsl_from = from)
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix3FromTo(__dsl_mat, __dsl_from, __dsl_to);
        }
    }

    [NativeName("aiMatrix3FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3FromTo(
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
        Ref<System.Numerics.Vector3> from,
        Ref<System.Numerics.Vector3> to
    ) => DllImport.Matrix3FromTo(mat, from, to);

    [NativeName("aiMatrix3Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3Inverse(Silk.NET.Maths.Matrix3X3<float>* mat) =>
        (
            (delegate* unmanaged<Silk.NET.Maths.Matrix3X3<float>*, void>)(
                _slots[53] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[53] = nativeContext.LoadFunction("aiMatrix3Inverse", "assimp")
            )
        )(mat);

    [NativeName("aiMatrix3Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3Inverse(Silk.NET.Maths.Matrix3X3<float>* mat) =>
        DllImport.Matrix3Inverse(mat);

    [NativeName("aiMatrix3Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3Inverse(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix3Inverse(__dsl_mat);
        }
    }

    [NativeName("aiMatrix3Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3Inverse(Ref<Silk.NET.Maths.Matrix3X3<float>> mat) =>
        DllImport.Matrix3Inverse(mat);

    [NativeName("aiMatrix3RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3RotationZ(Silk.NET.Maths.Matrix3X3<float>* mat, float angle) =>
        (
            (delegate* unmanaged<Silk.NET.Maths.Matrix3X3<float>*, float, void>)(
                _slots[54] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[54] = nativeContext.LoadFunction("aiMatrix3RotationZ", "assimp")
            )
        )(mat, angle);

    [NativeName("aiMatrix3RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3RotationZ(Silk.NET.Maths.Matrix3X3<float>* mat, float angle) =>
        DllImport.Matrix3RotationZ(mat, angle);

    [NativeName("aiMatrix3RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3RotationZ(Ref<Silk.NET.Maths.Matrix3X3<float>> mat, float angle)
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix3RotationZ(__dsl_mat, angle);
        }
    }

    [NativeName("aiMatrix3RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3RotationZ(Ref<Silk.NET.Maths.Matrix3X3<float>> mat, float angle) =>
        DllImport.Matrix3RotationZ(mat, angle);

    [NativeName("aiMatrix3Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3Translation(
        Silk.NET.Maths.Matrix3X3<float>* mat,
        System.Numerics.Vector2* translation
    ) =>
        (
            (delegate* unmanaged<Silk.NET.Maths.Matrix3X3<float>*, System.Numerics.Vector2*, void>)(
                _slots[55] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[55] = nativeContext.LoadFunction("aiMatrix3Translation", "assimp")
            )
        )(mat, translation);

    [NativeName("aiMatrix3Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3Translation(
        Silk.NET.Maths.Matrix3X3<float>* mat,
        System.Numerics.Vector2* translation
    ) => DllImport.Matrix3Translation(mat, translation);

    [NativeName("aiMatrix3Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix3Translation(
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
        Ref<System.Numerics.Vector2> translation
    )
    {
        fixed (System.Numerics.Vector2* __dsl_translation = translation)
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix3Translation(__dsl_mat, __dsl_translation);
        }
    }

    [NativeName("aiMatrix3Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix3Translation(
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat,
        Ref<System.Numerics.Vector2> translation
    ) => DllImport.Matrix3Translation(mat, translation);

    [NativeName("aiMatrix4Add")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4Add(System.Numerics.Matrix4x4* dst, System.Numerics.Matrix4x4* src) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, System.Numerics.Matrix4x4*, void>)(
                _slots[56] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[56] = nativeContext.LoadFunction("aiMatrix4Add", "assimp")
            )
        )(dst, src);

    [NativeName("aiMatrix4Add")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4Add(System.Numerics.Matrix4x4* dst, System.Numerics.Matrix4x4* src) =>
        DllImport.Matrix4Add(dst, src);

    [NativeName("aiMatrix4Add")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4Add(Ref<System.Numerics.Matrix4x4> dst, Ref<System.Numerics.Matrix4x4> src)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_src = src)
        fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
        {
            ((IAssimp)this).Matrix4Add(__dsl_dst, __dsl_src);
        }
    }

    [NativeName("aiMatrix4Add")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4Add(
        Ref<System.Numerics.Matrix4x4> dst,
        Ref<System.Numerics.Matrix4x4> src
    ) => DllImport.Matrix4Add(dst, src);

    [NativeName("aiMatrix4AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix4AreEqual(System.Numerics.Matrix4x4* a, System.Numerics.Matrix4x4* b) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, System.Numerics.Matrix4x4*, int>)(
                _slots[57] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[57] = nativeContext.LoadFunction("aiMatrix4AreEqual", "assimp")
            )
        )(a, b);

    [NativeName("aiMatrix4AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix4AreEqual(System.Numerics.Matrix4x4* a, System.Numerics.Matrix4x4* b) =>
        DllImport.Matrix4AreEqual(a, b);

    [NativeName("aiMatrix4AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix4AreEqual(Ref<System.Numerics.Matrix4x4> a, Ref<System.Numerics.Matrix4x4> b)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_b = b)
        fixed (System.Numerics.Matrix4x4* __dsl_a = a)
        {
            return (int)((IAssimp)this).Matrix4AreEqual(__dsl_a, __dsl_b);
        }
    }

    [NativeName("aiMatrix4AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix4AreEqual(
        Ref<System.Numerics.Matrix4x4> a,
        Ref<System.Numerics.Matrix4x4> b
    ) => DllImport.Matrix4AreEqual(a, b);

    [NativeName("aiMatrix4AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix4AreEqualEpsilon(
        System.Numerics.Matrix4x4* a,
        System.Numerics.Matrix4x4* b,
        float epsilon
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                System.Numerics.Matrix4x4*,
                float,
                int>)(
                _slots[58] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[58] = nativeContext.LoadFunction("aiMatrix4AreEqualEpsilon", "assimp")
            )
        )(a, b, epsilon);

    [NativeName("aiMatrix4AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix4AreEqualEpsilon(
        System.Numerics.Matrix4x4* a,
        System.Numerics.Matrix4x4* b,
        float epsilon
    ) => DllImport.Matrix4AreEqualEpsilon(a, b, epsilon);

    [NativeName("aiMatrix4AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix4AreEqualEpsilon(
        Ref<System.Numerics.Matrix4x4> a,
        Ref<System.Numerics.Matrix4x4> b,
        float epsilon
    )
    {
        fixed (System.Numerics.Matrix4x4* __dsl_b = b)
        fixed (System.Numerics.Matrix4x4* __dsl_a = a)
        {
            return (int)((IAssimp)this).Matrix4AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
        }
    }

    [NativeName("aiMatrix4AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix4AreEqualEpsilon(
        Ref<System.Numerics.Matrix4x4> a,
        Ref<System.Numerics.Matrix4x4> b,
        float epsilon
    ) => DllImport.Matrix4AreEqualEpsilon(a, b, epsilon);

    [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4DecomposeIntoScalingAxisAnglePosition(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling,
        System.Numerics.Vector3* axis,
        float* angle,
        System.Numerics.Vector3* position
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                System.Numerics.Vector3*,
                System.Numerics.Vector3*,
                float*,
                System.Numerics.Vector3*,
                void>)(
                _slots[59] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[59] = nativeContext.LoadFunction(
                        "aiMatrix4DecomposeIntoScalingAxisAnglePosition",
                        "assimp"
                    )
            )
        )(mat, scaling, axis, angle, position);

    [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4DecomposeIntoScalingAxisAnglePosition(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling,
        System.Numerics.Vector3* axis,
        float* angle,
        System.Numerics.Vector3* position
    ) =>
        DllImport.Matrix4DecomposeIntoScalingAxisAnglePosition(mat, scaling, axis, angle, position);

    [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4DecomposeIntoScalingAxisAnglePosition(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<System.Numerics.Vector3> axis,
        Ref<float> angle,
        Ref<System.Numerics.Vector3> position
    )
    {
        fixed (System.Numerics.Vector3* __dsl_position = position)
        fixed (float* __dsl_angle = angle)
        fixed (System.Numerics.Vector3* __dsl_axis = axis)
        fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4DecomposeIntoScalingAxisAnglePosition(
                __dsl_mat,
                __dsl_scaling,
                __dsl_axis,
                __dsl_angle,
                __dsl_position
            );
        }
    }

    [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4DecomposeIntoScalingAxisAnglePosition(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<System.Numerics.Vector3> axis,
        Ref<float> angle,
        Ref<System.Numerics.Vector3> position
    ) =>
        DllImport.Matrix4DecomposeIntoScalingAxisAnglePosition(mat, scaling, axis, angle, position);

    [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4DecomposeIntoScalingEulerAnglesPosition(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling,
        System.Numerics.Vector3* rotation,
        System.Numerics.Vector3* position
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                System.Numerics.Vector3*,
                System.Numerics.Vector3*,
                System.Numerics.Vector3*,
                void>)(
                _slots[60] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[60] = nativeContext.LoadFunction(
                        "aiMatrix4DecomposeIntoScalingEulerAnglesPosition",
                        "assimp"
                    )
            )
        )(mat, scaling, rotation, position);

    [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4DecomposeIntoScalingEulerAnglesPosition(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling,
        System.Numerics.Vector3* rotation,
        System.Numerics.Vector3* position
    ) => DllImport.Matrix4DecomposeIntoScalingEulerAnglesPosition(mat, scaling, rotation, position);

    [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4DecomposeIntoScalingEulerAnglesPosition(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<System.Numerics.Vector3> rotation,
        Ref<System.Numerics.Vector3> position
    )
    {
        fixed (System.Numerics.Vector3* __dsl_position = position)
        fixed (System.Numerics.Vector3* __dsl_rotation = rotation)
        fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4DecomposeIntoScalingEulerAnglesPosition(
                __dsl_mat,
                __dsl_scaling,
                __dsl_rotation,
                __dsl_position
            );
        }
    }

    [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4DecomposeIntoScalingEulerAnglesPosition(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<System.Numerics.Vector3> rotation,
        Ref<System.Numerics.Vector3> position
    ) => DllImport.Matrix4DecomposeIntoScalingEulerAnglesPosition(mat, scaling, rotation, position);

    [NativeName("aiMatrix4DecomposeNoScaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4DecomposeNoScaling(
        System.Numerics.Matrix4x4* mat,
        AssimpQuaternion* rotation,
        System.Numerics.Vector3* position
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                AssimpQuaternion*,
                System.Numerics.Vector3*,
                void>)(
                _slots[61] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[61] = nativeContext.LoadFunction(
                        "aiMatrix4DecomposeNoScaling",
                        "assimp"
                    )
            )
        )(mat, rotation, position);

    [NativeName("aiMatrix4DecomposeNoScaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4DecomposeNoScaling(
        System.Numerics.Matrix4x4* mat,
        AssimpQuaternion* rotation,
        System.Numerics.Vector3* position
    ) => DllImport.Matrix4DecomposeNoScaling(mat, rotation, position);

    [NativeName("aiMatrix4DecomposeNoScaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4DecomposeNoScaling(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<AssimpQuaternion> rotation,
        Ref<System.Numerics.Vector3> position
    )
    {
        fixed (System.Numerics.Vector3* __dsl_position = position)
        fixed (AssimpQuaternion* __dsl_rotation = rotation)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4DecomposeNoScaling(__dsl_mat, __dsl_rotation, __dsl_position);
        }
    }

    [NativeName("aiMatrix4DecomposeNoScaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4DecomposeNoScaling(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<AssimpQuaternion> rotation,
        Ref<System.Numerics.Vector3> position
    ) => DllImport.Matrix4DecomposeNoScaling(mat, rotation, position);

    [NativeName("aiMatrix4Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Matrix4Determinant(System.Numerics.Matrix4x4* mat) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, float>)(
                _slots[62] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[62] = nativeContext.LoadFunction("aiMatrix4Determinant", "assimp")
            )
        )(mat);

    [NativeName("aiMatrix4Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Matrix4Determinant(System.Numerics.Matrix4x4* mat) =>
        DllImport.Matrix4Determinant(mat);

    [NativeName("aiMatrix4Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Matrix4Determinant(Ref<System.Numerics.Matrix4x4> mat)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            return (float)((IAssimp)this).Matrix4Determinant(__dsl_mat);
        }
    }

    [NativeName("aiMatrix4Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Matrix4Determinant(Ref<System.Numerics.Matrix4x4> mat) =>
        DllImport.Matrix4Determinant(mat);

    [NativeName("aiMatrix4FromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromEulerAngles(
        System.Numerics.Matrix4x4* mat,
        float x,
        float y,
        float z
    ) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, float, float, float, void>)(
                _slots[63] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[63] = nativeContext.LoadFunction("aiMatrix4FromEulerAngles", "assimp")
            )
        )(mat, x, y, z);

    [NativeName("aiMatrix4FromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromEulerAngles(
        System.Numerics.Matrix4x4* mat,
        float x,
        float y,
        float z
    ) => DllImport.Matrix4FromEulerAngles(mat, x, y, z);

    [NativeName("aiMatrix4FromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromEulerAngles(
        Ref<System.Numerics.Matrix4x4> mat,
        float x,
        float y,
        float z
    )
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4FromEulerAngles(__dsl_mat, x, y, z);
        }
    }

    [NativeName("aiMatrix4FromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromEulerAngles(
        Ref<System.Numerics.Matrix4x4> mat,
        float x,
        float y,
        float z
    ) => DllImport.Matrix4FromEulerAngles(mat, x, y, z);

    [NativeName("aiMatrix4FromMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromMatrix3(
        System.Numerics.Matrix4x4* dst,
        Silk.NET.Maths.Matrix3X3<float>* mat
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                Silk.NET.Maths.Matrix3X3<float>*,
                void>)(
                _slots[64] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[64] = nativeContext.LoadFunction("aiMatrix4FromMatrix3", "assimp")
            )
        )(dst, mat);

    [NativeName("aiMatrix4FromMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromMatrix3(
        System.Numerics.Matrix4x4* dst,
        Silk.NET.Maths.Matrix3X3<float>* mat
    ) => DllImport.Matrix4FromMatrix3(dst, mat);

    [NativeName("aiMatrix4FromMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromMatrix3(
        Ref<System.Numerics.Matrix4x4> dst,
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat
    )
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
        {
            ((IAssimp)this).Matrix4FromMatrix3(__dsl_dst, __dsl_mat);
        }
    }

    [NativeName("aiMatrix4FromMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromMatrix3(
        Ref<System.Numerics.Matrix4x4> dst,
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat
    ) => DllImport.Matrix4FromMatrix3(dst, mat);

    [NativeName("aiMatrix4FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromRotationAroundAxis(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* axis,
        float angle
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                System.Numerics.Vector3*,
                float,
                void>)(
                _slots[65] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[65] = nativeContext.LoadFunction(
                        "aiMatrix4FromRotationAroundAxis",
                        "assimp"
                    )
            )
        )(mat, axis, angle);

    [NativeName("aiMatrix4FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromRotationAroundAxis(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* axis,
        float angle
    ) => DllImport.Matrix4FromRotationAroundAxis(mat, axis, angle);

    [NativeName("aiMatrix4FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromRotationAroundAxis(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> axis,
        float angle
    )
    {
        fixed (System.Numerics.Vector3* __dsl_axis = axis)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4FromRotationAroundAxis(__dsl_mat, __dsl_axis, angle);
        }
    }

    [NativeName("aiMatrix4FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromRotationAroundAxis(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> axis,
        float angle
    ) => DllImport.Matrix4FromRotationAroundAxis(mat, axis, angle);

    [NativeName("aiMatrix4FromScalingQuaternionPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromScalingQuaternionPosition(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling,
        AssimpQuaternion* rotation,
        System.Numerics.Vector3* position
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                System.Numerics.Vector3*,
                AssimpQuaternion*,
                System.Numerics.Vector3*,
                void>)(
                _slots[66] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[66] = nativeContext.LoadFunction(
                        "aiMatrix4FromScalingQuaternionPosition",
                        "assimp"
                    )
            )
        )(mat, scaling, rotation, position);

    [NativeName("aiMatrix4FromScalingQuaternionPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromScalingQuaternionPosition(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling,
        AssimpQuaternion* rotation,
        System.Numerics.Vector3* position
    ) => DllImport.Matrix4FromScalingQuaternionPosition(mat, scaling, rotation, position);

    [NativeName("aiMatrix4FromScalingQuaternionPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromScalingQuaternionPosition(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<AssimpQuaternion> rotation,
        Ref<System.Numerics.Vector3> position
    )
    {
        fixed (System.Numerics.Vector3* __dsl_position = position)
        fixed (AssimpQuaternion* __dsl_rotation = rotation)
        fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4FromScalingQuaternionPosition(
                __dsl_mat,
                __dsl_scaling,
                __dsl_rotation,
                __dsl_position
            );
        }
    }

    [NativeName("aiMatrix4FromScalingQuaternionPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromScalingQuaternionPosition(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<AssimpQuaternion> rotation,
        Ref<System.Numerics.Vector3> position
    ) => DllImport.Matrix4FromScalingQuaternionPosition(mat, scaling, rotation, position);

    [NativeName("aiMatrix4FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromTo(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* from,
        System.Numerics.Vector3* to
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Matrix4x4*,
                System.Numerics.Vector3*,
                System.Numerics.Vector3*,
                void>)(
                _slots[67] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[67] = nativeContext.LoadFunction("aiMatrix4FromTo", "assimp")
            )
        )(mat, from, to);

    [NativeName("aiMatrix4FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromTo(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* from,
        System.Numerics.Vector3* to
    ) => DllImport.Matrix4FromTo(mat, from, to);

    [NativeName("aiMatrix4FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4FromTo(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> from,
        Ref<System.Numerics.Vector3> to
    )
    {
        fixed (System.Numerics.Vector3* __dsl_to = to)
        fixed (System.Numerics.Vector3* __dsl_from = from)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4FromTo(__dsl_mat, __dsl_from, __dsl_to);
        }
    }

    [NativeName("aiMatrix4FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4FromTo(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> from,
        Ref<System.Numerics.Vector3> to
    ) => DllImport.Matrix4FromTo(mat, from, to);

    [NativeName("aiMatrix4Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4Inverse(System.Numerics.Matrix4x4* mat) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, void>)(
                _slots[68] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[68] = nativeContext.LoadFunction("aiMatrix4Inverse", "assimp")
            )
        )(mat);

    [NativeName("aiMatrix4Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4Inverse(System.Numerics.Matrix4x4* mat) =>
        DllImport.Matrix4Inverse(mat);

    [NativeName("aiMatrix4Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4Inverse(Ref<System.Numerics.Matrix4x4> mat)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4Inverse(__dsl_mat);
        }
    }

    [NativeName("aiMatrix4Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4Inverse(Ref<System.Numerics.Matrix4x4> mat) =>
        DllImport.Matrix4Inverse(mat);

    [NativeName("aiMatrix4IsIdentity")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix4IsIdentity(System.Numerics.Matrix4x4* mat) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, int>)(
                _slots[69] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[69] = nativeContext.LoadFunction("aiMatrix4IsIdentity", "assimp")
            )
        )(mat);

    [NativeName("aiMatrix4IsIdentity")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix4IsIdentity(System.Numerics.Matrix4x4* mat) =>
        DllImport.Matrix4IsIdentity(mat);

    [NativeName("aiMatrix4IsIdentity")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Matrix4IsIdentity(Ref<System.Numerics.Matrix4x4> mat)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            return (int)((IAssimp)this).Matrix4IsIdentity(__dsl_mat);
        }
    }

    [NativeName("aiMatrix4IsIdentity")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Matrix4IsIdentity(Ref<System.Numerics.Matrix4x4> mat) =>
        DllImport.Matrix4IsIdentity(mat);

    [NativeName("aiMatrix4RotationX")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4RotationX(System.Numerics.Matrix4x4* mat, float angle) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, float, void>)(
                _slots[70] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[70] = nativeContext.LoadFunction("aiMatrix4RotationX", "assimp")
            )
        )(mat, angle);

    [NativeName("aiMatrix4RotationX")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4RotationX(System.Numerics.Matrix4x4* mat, float angle) =>
        DllImport.Matrix4RotationX(mat, angle);

    [NativeName("aiMatrix4RotationX")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4RotationX(Ref<System.Numerics.Matrix4x4> mat, float angle)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4RotationX(__dsl_mat, angle);
        }
    }

    [NativeName("aiMatrix4RotationX")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4RotationX(Ref<System.Numerics.Matrix4x4> mat, float angle) =>
        DllImport.Matrix4RotationX(mat, angle);

    [NativeName("aiMatrix4RotationY")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4RotationY(System.Numerics.Matrix4x4* mat, float angle) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, float, void>)(
                _slots[71] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[71] = nativeContext.LoadFunction("aiMatrix4RotationY", "assimp")
            )
        )(mat, angle);

    [NativeName("aiMatrix4RotationY")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4RotationY(System.Numerics.Matrix4x4* mat, float angle) =>
        DllImport.Matrix4RotationY(mat, angle);

    [NativeName("aiMatrix4RotationY")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4RotationY(Ref<System.Numerics.Matrix4x4> mat, float angle)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4RotationY(__dsl_mat, angle);
        }
    }

    [NativeName("aiMatrix4RotationY")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4RotationY(Ref<System.Numerics.Matrix4x4> mat, float angle) =>
        DllImport.Matrix4RotationY(mat, angle);

    [NativeName("aiMatrix4RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4RotationZ(System.Numerics.Matrix4x4* mat, float angle) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, float, void>)(
                _slots[72] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[72] = nativeContext.LoadFunction("aiMatrix4RotationZ", "assimp")
            )
        )(mat, angle);

    [NativeName("aiMatrix4RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4RotationZ(System.Numerics.Matrix4x4* mat, float angle) =>
        DllImport.Matrix4RotationZ(mat, angle);

    [NativeName("aiMatrix4RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4RotationZ(Ref<System.Numerics.Matrix4x4> mat, float angle)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4RotationZ(__dsl_mat, angle);
        }
    }

    [NativeName("aiMatrix4RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4RotationZ(Ref<System.Numerics.Matrix4x4> mat, float angle) =>
        DllImport.Matrix4RotationZ(mat, angle);

    [NativeName("aiMatrix4Scaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4Scaling(System.Numerics.Matrix4x4* mat, System.Numerics.Vector3* scaling) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, System.Numerics.Vector3*, void>)(
                _slots[73] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[73] = nativeContext.LoadFunction("aiMatrix4Scaling", "assimp")
            )
        )(mat, scaling);

    [NativeName("aiMatrix4Scaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4Scaling(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* scaling
    ) => DllImport.Matrix4Scaling(mat, scaling);

    [NativeName("aiMatrix4Scaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4Scaling(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling
    )
    {
        fixed (System.Numerics.Vector3* __dsl_scaling = scaling)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4Scaling(__dsl_mat, __dsl_scaling);
        }
    }

    [NativeName("aiMatrix4Scaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4Scaling(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> scaling
    ) => DllImport.Matrix4Scaling(mat, scaling);

    [NativeName("aiMatrix4Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4Translation(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* translation
    ) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, System.Numerics.Vector3*, void>)(
                _slots[74] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[74] = nativeContext.LoadFunction("aiMatrix4Translation", "assimp")
            )
        )(mat, translation);

    [NativeName("aiMatrix4Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4Translation(
        System.Numerics.Matrix4x4* mat,
        System.Numerics.Vector3* translation
    ) => DllImport.Matrix4Translation(mat, translation);

    [NativeName("aiMatrix4Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Matrix4Translation(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> translation
    )
    {
        fixed (System.Numerics.Vector3* __dsl_translation = translation)
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).Matrix4Translation(__dsl_mat, __dsl_translation);
        }
    }

    [NativeName("aiMatrix4Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Matrix4Translation(
        Ref<System.Numerics.Matrix4x4> mat,
        Ref<System.Numerics.Vector3> translation
    ) => DllImport.Matrix4Translation(mat, translation);

    [NativeName("aiMultiplyMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.MultiplyMatrix3(
        Silk.NET.Maths.Matrix3X3<float>* dst,
        Silk.NET.Maths.Matrix3X3<float>* src
    ) =>
        (
            (delegate* unmanaged<
                Silk.NET.Maths.Matrix3X3<float>*,
                Silk.NET.Maths.Matrix3X3<float>*,
                void>)(
                _slots[75] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[75] = nativeContext.LoadFunction("aiMultiplyMatrix3", "assimp")
            )
        )(dst, src);

    [NativeName("aiMultiplyMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MultiplyMatrix3(
        Silk.NET.Maths.Matrix3X3<float>* dst,
        Silk.NET.Maths.Matrix3X3<float>* src
    ) => DllImport.MultiplyMatrix3(dst, src);

    [NativeName("aiMultiplyMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.MultiplyMatrix3(
        Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
        Ref<Silk.NET.Maths.Matrix3X3<float>> src
    )
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_src = src)
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_dst = dst)
        {
            ((IAssimp)this).MultiplyMatrix3(__dsl_dst, __dsl_src);
        }
    }

    [NativeName("aiMultiplyMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MultiplyMatrix3(
        Ref<Silk.NET.Maths.Matrix3X3<float>> dst,
        Ref<Silk.NET.Maths.Matrix3X3<float>> src
    ) => DllImport.MultiplyMatrix3(dst, src);

    [NativeName("aiMultiplyMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.MultiplyMatrix4(System.Numerics.Matrix4x4* dst, System.Numerics.Matrix4x4* src) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, System.Numerics.Matrix4x4*, void>)(
                _slots[76] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[76] = nativeContext.LoadFunction("aiMultiplyMatrix4", "assimp")
            )
        )(dst, src);

    [NativeName("aiMultiplyMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MultiplyMatrix4(
        System.Numerics.Matrix4x4* dst,
        System.Numerics.Matrix4x4* src
    ) => DllImport.MultiplyMatrix4(dst, src);

    [NativeName("aiMultiplyMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.MultiplyMatrix4(
        Ref<System.Numerics.Matrix4x4> dst,
        Ref<System.Numerics.Matrix4x4> src
    )
    {
        fixed (System.Numerics.Matrix4x4* __dsl_src = src)
        fixed (System.Numerics.Matrix4x4* __dsl_dst = dst)
        {
            ((IAssimp)this).MultiplyMatrix4(__dsl_dst, __dsl_src);
        }
    }

    [NativeName("aiMultiplyMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MultiplyMatrix4(
        Ref<System.Numerics.Matrix4x4> dst,
        Ref<System.Numerics.Matrix4x4> src
    ) => DllImport.MultiplyMatrix4(dst, src);

    [NativeName("aiQuaternionAreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.QuaternionAreEqual(AssimpQuaternion* a, AssimpQuaternion* b) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, AssimpQuaternion*, int>)(
                _slots[77] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[77] = nativeContext.LoadFunction("aiQuaternionAreEqual", "assimp")
            )
        )(a, b);

    [NativeName("aiQuaternionAreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int QuaternionAreEqual(AssimpQuaternion* a, AssimpQuaternion* b) =>
        DllImport.QuaternionAreEqual(a, b);

    [NativeName("aiQuaternionAreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.QuaternionAreEqual(Ref<AssimpQuaternion> a, Ref<AssimpQuaternion> b)
    {
        fixed (AssimpQuaternion* __dsl_b = b)
        fixed (AssimpQuaternion* __dsl_a = a)
        {
            return (int)((IAssimp)this).QuaternionAreEqual(__dsl_a, __dsl_b);
        }
    }

    [NativeName("aiQuaternionAreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int QuaternionAreEqual(Ref<AssimpQuaternion> a, Ref<AssimpQuaternion> b) =>
        DllImport.QuaternionAreEqual(a, b);

    [NativeName("aiQuaternionAreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.QuaternionAreEqualEpsilon(
        AssimpQuaternion* a,
        AssimpQuaternion* b,
        float epsilon
    ) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, AssimpQuaternion*, float, int>)(
                _slots[78] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[78] = nativeContext.LoadFunction(
                        "aiQuaternionAreEqualEpsilon",
                        "assimp"
                    )
            )
        )(a, b, epsilon);

    [NativeName("aiQuaternionAreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int QuaternionAreEqualEpsilon(
        AssimpQuaternion* a,
        AssimpQuaternion* b,
        float epsilon
    ) => DllImport.QuaternionAreEqualEpsilon(a, b, epsilon);

    [NativeName("aiQuaternionAreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.QuaternionAreEqualEpsilon(
        Ref<AssimpQuaternion> a,
        Ref<AssimpQuaternion> b,
        float epsilon
    )
    {
        fixed (AssimpQuaternion* __dsl_b = b)
        fixed (AssimpQuaternion* __dsl_a = a)
        {
            return (int)((IAssimp)this).QuaternionAreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
        }
    }

    [NativeName("aiQuaternionAreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int QuaternionAreEqualEpsilon(
        Ref<AssimpQuaternion> a,
        Ref<AssimpQuaternion> b,
        float epsilon
    ) => DllImport.QuaternionAreEqualEpsilon(a, b, epsilon);

    [NativeName("aiQuaternionConjugate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionConjugate(AssimpQuaternion* q) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, void>)(
                _slots[79] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[79] = nativeContext.LoadFunction("aiQuaternionConjugate", "assimp")
            )
        )(q);

    [NativeName("aiQuaternionConjugate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionConjugate(AssimpQuaternion* q) => DllImport.QuaternionConjugate(q);

    [NativeName("aiQuaternionConjugate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionConjugate(Ref<AssimpQuaternion> q)
    {
        fixed (AssimpQuaternion* __dsl_q = q)
        {
            ((IAssimp)this).QuaternionConjugate(__dsl_q);
        }
    }

    [NativeName("aiQuaternionConjugate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionConjugate(Ref<AssimpQuaternion> q) =>
        DllImport.QuaternionConjugate(q);

    [NativeName("aiQuaternionFromAxisAngle")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionFromAxisAngle(
        AssimpQuaternion* q,
        System.Numerics.Vector3* axis,
        float angle
    ) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, System.Numerics.Vector3*, float, void>)(
                _slots[80] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[80] = nativeContext.LoadFunction("aiQuaternionFromAxisAngle", "assimp")
            )
        )(q, axis, angle);

    [NativeName("aiQuaternionFromAxisAngle")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionFromAxisAngle(
        AssimpQuaternion* q,
        System.Numerics.Vector3* axis,
        float angle
    ) => DllImport.QuaternionFromAxisAngle(q, axis, angle);

    [NativeName("aiQuaternionFromAxisAngle")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionFromAxisAngle(
        Ref<AssimpQuaternion> q,
        Ref<System.Numerics.Vector3> axis,
        float angle
    )
    {
        fixed (System.Numerics.Vector3* __dsl_axis = axis)
        fixed (AssimpQuaternion* __dsl_q = q)
        {
            ((IAssimp)this).QuaternionFromAxisAngle(__dsl_q, __dsl_axis, angle);
        }
    }

    [NativeName("aiQuaternionFromAxisAngle")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionFromAxisAngle(
        Ref<AssimpQuaternion> q,
        Ref<System.Numerics.Vector3> axis,
        float angle
    ) => DllImport.QuaternionFromAxisAngle(q, axis, angle);

    [NativeName("aiQuaternionFromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionFromEulerAngles(AssimpQuaternion* q, float x, float y, float z) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, float, float, float, void>)(
                _slots[81] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[81] = nativeContext.LoadFunction(
                        "aiQuaternionFromEulerAngles",
                        "assimp"
                    )
            )
        )(q, x, y, z);

    [NativeName("aiQuaternionFromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionFromEulerAngles(AssimpQuaternion* q, float x, float y, float z) =>
        DllImport.QuaternionFromEulerAngles(q, x, y, z);

    [NativeName("aiQuaternionFromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionFromEulerAngles(Ref<AssimpQuaternion> q, float x, float y, float z)
    {
        fixed (AssimpQuaternion* __dsl_q = q)
        {
            ((IAssimp)this).QuaternionFromEulerAngles(__dsl_q, x, y, z);
        }
    }

    [NativeName("aiQuaternionFromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionFromEulerAngles(
        Ref<AssimpQuaternion> q,
        float x,
        float y,
        float z
    ) => DllImport.QuaternionFromEulerAngles(q, x, y, z);

    [NativeName("aiQuaternionFromNormalizedQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionFromNormalizedQuaternion(
        AssimpQuaternion* q,
        System.Numerics.Vector3* normalized
    ) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, System.Numerics.Vector3*, void>)(
                _slots[82] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[82] = nativeContext.LoadFunction(
                        "aiQuaternionFromNormalizedQuaternion",
                        "assimp"
                    )
            )
        )(q, normalized);

    [NativeName("aiQuaternionFromNormalizedQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionFromNormalizedQuaternion(
        AssimpQuaternion* q,
        System.Numerics.Vector3* normalized
    ) => DllImport.QuaternionFromNormalizedQuaternion(q, normalized);

    [NativeName("aiQuaternionFromNormalizedQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionFromNormalizedQuaternion(
        Ref<AssimpQuaternion> q,
        Ref<System.Numerics.Vector3> normalized
    )
    {
        fixed (System.Numerics.Vector3* __dsl_normalized = normalized)
        fixed (AssimpQuaternion* __dsl_q = q)
        {
            ((IAssimp)this).QuaternionFromNormalizedQuaternion(__dsl_q, __dsl_normalized);
        }
    }

    [NativeName("aiQuaternionFromNormalizedQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionFromNormalizedQuaternion(
        Ref<AssimpQuaternion> q,
        Ref<System.Numerics.Vector3> normalized
    ) => DllImport.QuaternionFromNormalizedQuaternion(q, normalized);

    [NativeName("aiQuaternionInterpolate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionInterpolate(
        AssimpQuaternion* dst,
        AssimpQuaternion* start,
        AssimpQuaternion* end,
        float factor
    ) =>
        (
            (delegate* unmanaged<
                AssimpQuaternion*,
                AssimpQuaternion*,
                AssimpQuaternion*,
                float,
                void>)(
                _slots[83] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[83] = nativeContext.LoadFunction("aiQuaternionInterpolate", "assimp")
            )
        )(dst, start, end, factor);

    [NativeName("aiQuaternionInterpolate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionInterpolate(
        AssimpQuaternion* dst,
        AssimpQuaternion* start,
        AssimpQuaternion* end,
        float factor
    ) => DllImport.QuaternionInterpolate(dst, start, end, factor);

    [NativeName("aiQuaternionInterpolate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionInterpolate(
        Ref<AssimpQuaternion> dst,
        Ref<AssimpQuaternion> start,
        Ref<AssimpQuaternion> end,
        float factor
    )
    {
        fixed (AssimpQuaternion* __dsl_end = end)
        fixed (AssimpQuaternion* __dsl_start = start)
        fixed (AssimpQuaternion* __dsl_dst = dst)
        {
            ((IAssimp)this).QuaternionInterpolate(__dsl_dst, __dsl_start, __dsl_end, factor);
        }
    }

    [NativeName("aiQuaternionInterpolate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionInterpolate(
        Ref<AssimpQuaternion> dst,
        Ref<AssimpQuaternion> start,
        Ref<AssimpQuaternion> end,
        float factor
    ) => DllImport.QuaternionInterpolate(dst, start, end, factor);

    [NativeName("aiQuaternionMultiply")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionMultiply(AssimpQuaternion* dst, AssimpQuaternion* q) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, AssimpQuaternion*, void>)(
                _slots[84] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[84] = nativeContext.LoadFunction("aiQuaternionMultiply", "assimp")
            )
        )(dst, q);

    [NativeName("aiQuaternionMultiply")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionMultiply(AssimpQuaternion* dst, AssimpQuaternion* q) =>
        DllImport.QuaternionMultiply(dst, q);

    [NativeName("aiQuaternionMultiply")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionMultiply(Ref<AssimpQuaternion> dst, Ref<AssimpQuaternion> q)
    {
        fixed (AssimpQuaternion* __dsl_q = q)
        fixed (AssimpQuaternion* __dsl_dst = dst)
        {
            ((IAssimp)this).QuaternionMultiply(__dsl_dst, __dsl_q);
        }
    }

    [NativeName("aiQuaternionMultiply")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionMultiply(Ref<AssimpQuaternion> dst, Ref<AssimpQuaternion> q) =>
        DllImport.QuaternionMultiply(dst, q);

    [NativeName("aiQuaternionNormalize")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionNormalize(AssimpQuaternion* q) =>
        (
            (delegate* unmanaged<AssimpQuaternion*, void>)(
                _slots[85] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[85] = nativeContext.LoadFunction("aiQuaternionNormalize", "assimp")
            )
        )(q);

    [NativeName("aiQuaternionNormalize")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionNormalize(AssimpQuaternion* q) => DllImport.QuaternionNormalize(q);

    [NativeName("aiQuaternionNormalize")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.QuaternionNormalize(Ref<AssimpQuaternion> q)
    {
        fixed (AssimpQuaternion* __dsl_q = q)
        {
            ((IAssimp)this).QuaternionNormalize(__dsl_q);
        }
    }

    [NativeName("aiQuaternionNormalize")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void QuaternionNormalize(Ref<AssimpQuaternion> q) =>
        DllImport.QuaternionNormalize(q);

    [NativeName("aiReleaseExportBlob")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.ReleaseExportBlob(ExportDataBlob* pData) =>
        (
            (delegate* unmanaged<ExportDataBlob*, void>)(
                _slots[86] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[86] = nativeContext.LoadFunction("aiReleaseExportBlob", "assimp")
            )
        )(pData);

    [NativeName("aiReleaseExportBlob")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReleaseExportBlob(ExportDataBlob* pData) =>
        DllImport.ReleaseExportBlob(pData);

    [NativeName("aiReleaseExportBlob")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.ReleaseExportBlob(Ref<ExportDataBlob> pData)
    {
        fixed (ExportDataBlob* __dsl_pData = pData)
        {
            ((IAssimp)this).ReleaseExportBlob(__dsl_pData);
        }
    }

    [NativeName("aiReleaseExportBlob")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReleaseExportBlob(Ref<ExportDataBlob> pData) =>
        DllImport.ReleaseExportBlob(pData);

    [NativeName("aiReleaseExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.ReleaseExportFormatDescription(ExportFormatDesc* desc) =>
        (
            (delegate* unmanaged<ExportFormatDesc*, void>)(
                _slots[87] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[87] = nativeContext.LoadFunction(
                        "aiReleaseExportFormatDescription",
                        "assimp"
                    )
            )
        )(desc);

    [NativeName("aiReleaseExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReleaseExportFormatDescription(ExportFormatDesc* desc) =>
        DllImport.ReleaseExportFormatDescription(desc);

    [NativeName("aiReleaseExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.ReleaseExportFormatDescription(Ref<ExportFormatDesc> desc)
    {
        fixed (ExportFormatDesc* __dsl_desc = desc)
        {
            ((IAssimp)this).ReleaseExportFormatDescription(__dsl_desc);
        }
    }

    [NativeName("aiReleaseExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReleaseExportFormatDescription(Ref<ExportFormatDesc> desc) =>
        DllImport.ReleaseExportFormatDescription(desc);

    [NativeName("aiReleaseImport")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.ReleaseImport(Scene* pScene) =>
        (
            (delegate* unmanaged<Scene*, void>)(
                _slots[88] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[88] = nativeContext.LoadFunction("aiReleaseImport", "assimp")
            )
        )(pScene);

    [NativeName("aiReleaseImport")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReleaseImport(Scene* pScene) => DllImport.ReleaseImport(pScene);

    [NativeName("aiReleaseImport")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.ReleaseImport(Ref<Scene> pScene)
    {
        fixed (Scene* __dsl_pScene = pScene)
        {
            ((IAssimp)this).ReleaseImport(__dsl_pScene);
        }
    }

    [NativeName("aiReleaseImport")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReleaseImport(Ref<Scene> pScene) => DllImport.ReleaseImport(pScene);

    [NativeName("aiReleasePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.ReleasePropertyStore(PropertyStore* p) =>
        (
            (delegate* unmanaged<PropertyStore*, void>)(
                _slots[89] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[89] = nativeContext.LoadFunction("aiReleasePropertyStore", "assimp")
            )
        )(p);

    [NativeName("aiReleasePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReleasePropertyStore(PropertyStore* p) => DllImport.ReleasePropertyStore(p);

    [NativeName("aiReleasePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.ReleasePropertyStore(Ref<PropertyStore> p)
    {
        fixed (PropertyStore* __dsl_p = p)
        {
            ((IAssimp)this).ReleasePropertyStore(__dsl_p);
        }
    }

    [NativeName("aiReleasePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReleasePropertyStore(Ref<PropertyStore> p) =>
        DllImport.ReleasePropertyStore(p);

    [NativeName("aiSetImportPropertyFloat")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.SetImportPropertyFloat(PropertyStore* store, sbyte* szName, float value) =>
        (
            (delegate* unmanaged<PropertyStore*, sbyte*, float, void>)(
                _slots[90] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[90] = nativeContext.LoadFunction("aiSetImportPropertyFloat", "assimp")
            )
        )(store, szName, value);

    [NativeName("aiSetImportPropertyFloat")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetImportPropertyFloat(PropertyStore* store, sbyte* szName, float value) =>
        DllImport.SetImportPropertyFloat(store, szName, value);

    [NativeName("aiSetImportPropertyFloat")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.SetImportPropertyFloat(Ref<PropertyStore> store, Ref<sbyte> szName, float value)
    {
        fixed (sbyte* __dsl_szName = szName)
        fixed (PropertyStore* __dsl_store = store)
        {
            ((IAssimp)this).SetImportPropertyFloat(__dsl_store, __dsl_szName, value);
        }
    }

    [NativeName("aiSetImportPropertyFloat")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetImportPropertyFloat(
        Ref<PropertyStore> store,
        Ref<sbyte> szName,
        float value
    ) => DllImport.SetImportPropertyFloat(store, szName, value);

    [NativeName("aiSetImportPropertyInteger")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.SetImportPropertyInteger(PropertyStore* store, sbyte* szName, int value) =>
        (
            (delegate* unmanaged<PropertyStore*, sbyte*, int, void>)(
                _slots[91] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[91] = nativeContext.LoadFunction(
                        "aiSetImportPropertyInteger",
                        "assimp"
                    )
            )
        )(store, szName, value);

    [NativeName("aiSetImportPropertyInteger")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetImportPropertyInteger(PropertyStore* store, sbyte* szName, int value) =>
        DllImport.SetImportPropertyInteger(store, szName, value);

    [NativeName("aiSetImportPropertyInteger")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.SetImportPropertyInteger(Ref<PropertyStore> store, Ref<sbyte> szName, int value)
    {
        fixed (sbyte* __dsl_szName = szName)
        fixed (PropertyStore* __dsl_store = store)
        {
            ((IAssimp)this).SetImportPropertyInteger(__dsl_store, __dsl_szName, value);
        }
    }

    [NativeName("aiSetImportPropertyInteger")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetImportPropertyInteger(
        Ref<PropertyStore> store,
        Ref<sbyte> szName,
        int value
    ) => DllImport.SetImportPropertyInteger(store, szName, value);

    [NativeName("aiSetImportPropertyMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.SetImportPropertyMatrix(
        PropertyStore* store,
        sbyte* szName,
        System.Numerics.Matrix4x4* mat
    ) =>
        (
            (delegate* unmanaged<PropertyStore*, sbyte*, System.Numerics.Matrix4x4*, void>)(
                _slots[92] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[92] = nativeContext.LoadFunction("aiSetImportPropertyMatrix", "assimp")
            )
        )(store, szName, mat);

    [NativeName("aiSetImportPropertyMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetImportPropertyMatrix(
        PropertyStore* store,
        sbyte* szName,
        System.Numerics.Matrix4x4* mat
    ) => DllImport.SetImportPropertyMatrix(store, szName, mat);

    [NativeName("aiSetImportPropertyMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.SetImportPropertyMatrix(
        Ref<PropertyStore> store,
        Ref<sbyte> szName,
        Ref<System.Numerics.Matrix4x4> mat
    )
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        fixed (sbyte* __dsl_szName = szName)
        fixed (PropertyStore* __dsl_store = store)
        {
            ((IAssimp)this).SetImportPropertyMatrix(__dsl_store, __dsl_szName, __dsl_mat);
        }
    }

    [NativeName("aiSetImportPropertyMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetImportPropertyMatrix(
        Ref<PropertyStore> store,
        Ref<sbyte> szName,
        Ref<System.Numerics.Matrix4x4> mat
    ) => DllImport.SetImportPropertyMatrix(store, szName, mat);

    [NativeName("aiSetImportPropertyString")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.SetImportPropertyString(PropertyStore* store, sbyte* szName, String* st) =>
        (
            (delegate* unmanaged<PropertyStore*, sbyte*, String*, void>)(
                _slots[93] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[93] = nativeContext.LoadFunction("aiSetImportPropertyString", "assimp")
            )
        )(store, szName, st);

    [NativeName("aiSetImportPropertyString")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetImportPropertyString(PropertyStore* store, sbyte* szName, String* st) =>
        DllImport.SetImportPropertyString(store, szName, st);

    [NativeName("aiSetImportPropertyString")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.SetImportPropertyString(
        Ref<PropertyStore> store,
        Ref<sbyte> szName,
        Ref<String> st
    )
    {
        fixed (String* __dsl_st = st)
        fixed (sbyte* __dsl_szName = szName)
        fixed (PropertyStore* __dsl_store = store)
        {
            ((IAssimp)this).SetImportPropertyString(__dsl_store, __dsl_szName, __dsl_st);
        }
    }

    [NativeName("aiSetImportPropertyString")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetImportPropertyString(
        Ref<PropertyStore> store,
        Ref<sbyte> szName,
        Ref<String> st
    ) => DllImport.SetImportPropertyString(store, szName, st);

    [NativeName("aiTextureTypeToString")]
    [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> IAssimp.TextureTypeToString(TextureType @in) =>
        (sbyte*)((IAssimp)this).TextureTypeToStringRaw(@in);

    [NativeName("aiTextureTypeToString")]
    [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> TextureTypeToString(TextureType @in) =>
        DllImport.TextureTypeToString(@in);

    [NativeName("aiTextureTypeToString")]
    [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* IAssimp.TextureTypeToStringRaw(TextureType @in) =>
        (
            (delegate* unmanaged<TextureType, sbyte*>)(
                _slots[94] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[94] = nativeContext.LoadFunction("aiTextureTypeToString", "assimp")
            )
        )(@in);

    [NativeName("aiTextureTypeToString")]
    [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* TextureTypeToStringRaw(TextureType @in) =>
        DllImport.TextureTypeToStringRaw(@in);

    [NativeName("aiTransformVecByMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.TransformVecByMatrix3(
        System.Numerics.Vector3* vec,
        Silk.NET.Maths.Matrix3X3<float>* mat
    ) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, Silk.NET.Maths.Matrix3X3<float>*, void>)(
                _slots[95] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[95] = nativeContext.LoadFunction("aiTransformVecByMatrix3", "assimp")
            )
        )(vec, mat);

    [NativeName("aiTransformVecByMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TransformVecByMatrix3(
        System.Numerics.Vector3* vec,
        Silk.NET.Maths.Matrix3X3<float>* mat
    ) => DllImport.TransformVecByMatrix3(vec, mat);

    [NativeName("aiTransformVecByMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.TransformVecByMatrix3(
        Ref<System.Numerics.Vector3> vec,
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat
    )
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        fixed (System.Numerics.Vector3* __dsl_vec = vec)
        {
            ((IAssimp)this).TransformVecByMatrix3(__dsl_vec, __dsl_mat);
        }
    }

    [NativeName("aiTransformVecByMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TransformVecByMatrix3(
        Ref<System.Numerics.Vector3> vec,
        Ref<Silk.NET.Maths.Matrix3X3<float>> mat
    ) => DllImport.TransformVecByMatrix3(vec, mat);

    [NativeName("aiTransformVecByMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.TransformVecByMatrix4(
        System.Numerics.Vector3* vec,
        System.Numerics.Matrix4x4* mat
    ) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Matrix4x4*, void>)(
                _slots[96] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[96] = nativeContext.LoadFunction("aiTransformVecByMatrix4", "assimp")
            )
        )(vec, mat);

    [NativeName("aiTransformVecByMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TransformVecByMatrix4(
        System.Numerics.Vector3* vec,
        System.Numerics.Matrix4x4* mat
    ) => DllImport.TransformVecByMatrix4(vec, mat);

    [NativeName("aiTransformVecByMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.TransformVecByMatrix4(
        Ref<System.Numerics.Vector3> vec,
        Ref<System.Numerics.Matrix4x4> mat
    )
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        fixed (System.Numerics.Vector3* __dsl_vec = vec)
        {
            ((IAssimp)this).TransformVecByMatrix4(__dsl_vec, __dsl_mat);
        }
    }

    [NativeName("aiTransformVecByMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TransformVecByMatrix4(
        Ref<System.Numerics.Vector3> vec,
        Ref<System.Numerics.Matrix4x4> mat
    ) => DllImport.TransformVecByMatrix4(vec, mat);

    [NativeName("aiTransposeMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.TransposeMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat) =>
        (
            (delegate* unmanaged<Silk.NET.Maths.Matrix3X3<float>*, void>)(
                _slots[97] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[97] = nativeContext.LoadFunction("aiTransposeMatrix3", "assimp")
            )
        )(mat);

    [NativeName("aiTransposeMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TransposeMatrix3(Silk.NET.Maths.Matrix3X3<float>* mat) =>
        DllImport.TransposeMatrix3(mat);

    [NativeName("aiTransposeMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.TransposeMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat)
    {
        fixed (Silk.NET.Maths.Matrix3X3<float>* __dsl_mat = mat)
        {
            ((IAssimp)this).TransposeMatrix3(__dsl_mat);
        }
    }

    [NativeName("aiTransposeMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TransposeMatrix3(Ref<Silk.NET.Maths.Matrix3X3<float>> mat) =>
        DllImport.TransposeMatrix3(mat);

    [NativeName("aiTransposeMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.TransposeMatrix4(System.Numerics.Matrix4x4* mat) =>
        (
            (delegate* unmanaged<System.Numerics.Matrix4x4*, void>)(
                _slots[98] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[98] = nativeContext.LoadFunction("aiTransposeMatrix4", "assimp")
            )
        )(mat);

    [NativeName("aiTransposeMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TransposeMatrix4(System.Numerics.Matrix4x4* mat) =>
        DllImport.TransposeMatrix4(mat);

    [NativeName("aiTransposeMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.TransposeMatrix4(Ref<System.Numerics.Matrix4x4> mat)
    {
        fixed (System.Numerics.Matrix4x4* __dsl_mat = mat)
        {
            ((IAssimp)this).TransposeMatrix4(__dsl_mat);
        }
    }

    [NativeName("aiTransposeMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TransposeMatrix4(Ref<System.Numerics.Matrix4x4> mat) =>
        DllImport.TransposeMatrix4(mat);

    [NativeName("aiVector2Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Add(System.Numerics.Vector2* dst, System.Numerics.Vector2* src) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, System.Numerics.Vector2*, void>)(
                _slots[99] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[99] = nativeContext.LoadFunction("aiVector2Add", "assimp")
            )
        )(dst, src);

    [NativeName("aiVector2Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Add(System.Numerics.Vector2* dst, System.Numerics.Vector2* src) =>
        DllImport.Vector2Add(dst, src);

    [NativeName("aiVector2Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Add(Ref<System.Numerics.Vector2> dst, Ref<System.Numerics.Vector2> src)
    {
        fixed (System.Numerics.Vector2* __dsl_src = src)
        fixed (System.Numerics.Vector2* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector2Add(__dsl_dst, __dsl_src);
        }
    }

    [NativeName("aiVector2Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Add(
        Ref<System.Numerics.Vector2> dst,
        Ref<System.Numerics.Vector2> src
    ) => DllImport.Vector2Add(dst, src);

    [NativeName("aiVector2AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector2AreEqual(System.Numerics.Vector2* a, System.Numerics.Vector2* b) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, System.Numerics.Vector2*, int>)(
                _slots[100] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[100] = nativeContext.LoadFunction("aiVector2AreEqual", "assimp")
            )
        )(a, b);

    [NativeName("aiVector2AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector2AreEqual(System.Numerics.Vector2* a, System.Numerics.Vector2* b) =>
        DllImport.Vector2AreEqual(a, b);

    [NativeName("aiVector2AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector2AreEqual(Ref<System.Numerics.Vector2> a, Ref<System.Numerics.Vector2> b)
    {
        fixed (System.Numerics.Vector2* __dsl_b = b)
        fixed (System.Numerics.Vector2* __dsl_a = a)
        {
            return (int)((IAssimp)this).Vector2AreEqual(__dsl_a, __dsl_b);
        }
    }

    [NativeName("aiVector2AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector2AreEqual(
        Ref<System.Numerics.Vector2> a,
        Ref<System.Numerics.Vector2> b
    ) => DllImport.Vector2AreEqual(a, b);

    [NativeName("aiVector2AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector2AreEqualEpsilon(
        System.Numerics.Vector2* a,
        System.Numerics.Vector2* b,
        float epsilon
    ) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, System.Numerics.Vector2*, float, int>)(
                _slots[101] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[101] = nativeContext.LoadFunction("aiVector2AreEqualEpsilon", "assimp")
            )
        )(a, b, epsilon);

    [NativeName("aiVector2AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector2AreEqualEpsilon(
        System.Numerics.Vector2* a,
        System.Numerics.Vector2* b,
        float epsilon
    ) => DllImport.Vector2AreEqualEpsilon(a, b, epsilon);

    [NativeName("aiVector2AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector2AreEqualEpsilon(
        Ref<System.Numerics.Vector2> a,
        Ref<System.Numerics.Vector2> b,
        float epsilon
    )
    {
        fixed (System.Numerics.Vector2* __dsl_b = b)
        fixed (System.Numerics.Vector2* __dsl_a = a)
        {
            return (int)((IAssimp)this).Vector2AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
        }
    }

    [NativeName("aiVector2AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector2AreEqualEpsilon(
        Ref<System.Numerics.Vector2> a,
        Ref<System.Numerics.Vector2> b,
        float epsilon
    ) => DllImport.Vector2AreEqualEpsilon(a, b, epsilon);

    [NativeName("aiVector2DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2DivideByScalar(System.Numerics.Vector2* dst, float s) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, float, void>)(
                _slots[102] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[102] = nativeContext.LoadFunction("aiVector2DivideByScalar", "assimp")
            )
        )(dst, s);

    [NativeName("aiVector2DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2DivideByScalar(System.Numerics.Vector2* dst, float s) =>
        DllImport.Vector2DivideByScalar(dst, s);

    [NativeName("aiVector2DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2DivideByScalar(Ref<System.Numerics.Vector2> dst, float s)
    {
        fixed (System.Numerics.Vector2* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector2DivideByScalar(__dsl_dst, s);
        }
    }

    [NativeName("aiVector2DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2DivideByScalar(Ref<System.Numerics.Vector2> dst, float s) =>
        DllImport.Vector2DivideByScalar(dst, s);

    [NativeName("aiVector2DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2DivideByVector(System.Numerics.Vector2* dst, System.Numerics.Vector2* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, System.Numerics.Vector2*, void>)(
                _slots[103] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[103] = nativeContext.LoadFunction("aiVector2DivideByVector", "assimp")
            )
        )(dst, v);

    [NativeName("aiVector2DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2DivideByVector(
        System.Numerics.Vector2* dst,
        System.Numerics.Vector2* v
    ) => DllImport.Vector2DivideByVector(dst, v);

    [NativeName("aiVector2DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2DivideByVector(
        Ref<System.Numerics.Vector2> dst,
        Ref<System.Numerics.Vector2> v
    )
    {
        fixed (System.Numerics.Vector2* __dsl_v = v)
        fixed (System.Numerics.Vector2* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector2DivideByVector(__dsl_dst, __dsl_v);
        }
    }

    [NativeName("aiVector2DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2DivideByVector(
        Ref<System.Numerics.Vector2> dst,
        Ref<System.Numerics.Vector2> v
    ) => DllImport.Vector2DivideByVector(dst, v);

    [NativeName("aiVector2DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector2DotProduct(System.Numerics.Vector2* a, System.Numerics.Vector2* b) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, System.Numerics.Vector2*, float>)(
                _slots[104] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[104] = nativeContext.LoadFunction("aiVector2DotProduct", "assimp")
            )
        )(a, b);

    [NativeName("aiVector2DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector2DotProduct(System.Numerics.Vector2* a, System.Numerics.Vector2* b) =>
        DllImport.Vector2DotProduct(a, b);

    [NativeName("aiVector2DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector2DotProduct(Ref<System.Numerics.Vector2> a, Ref<System.Numerics.Vector2> b)
    {
        fixed (System.Numerics.Vector2* __dsl_b = b)
        fixed (System.Numerics.Vector2* __dsl_a = a)
        {
            return (float)((IAssimp)this).Vector2DotProduct(__dsl_a, __dsl_b);
        }
    }

    [NativeName("aiVector2DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector2DotProduct(
        Ref<System.Numerics.Vector2> a,
        Ref<System.Numerics.Vector2> b
    ) => DllImport.Vector2DotProduct(a, b);

    [NativeName("aiVector2Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector2Length(System.Numerics.Vector2* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, float>)(
                _slots[105] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[105] = nativeContext.LoadFunction("aiVector2Length", "assimp")
            )
        )(v);

    [NativeName("aiVector2Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector2Length(System.Numerics.Vector2* v) => DllImport.Vector2Length(v);

    [NativeName("aiVector2Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector2Length(Ref<System.Numerics.Vector2> v)
    {
        fixed (System.Numerics.Vector2* __dsl_v = v)
        {
            return (float)((IAssimp)this).Vector2Length(__dsl_v);
        }
    }

    [NativeName("aiVector2Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector2Length(Ref<System.Numerics.Vector2> v) => DllImport.Vector2Length(v);

    [NativeName("aiVector2Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Negate(System.Numerics.Vector2* dst) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, void>)(
                _slots[106] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[106] = nativeContext.LoadFunction("aiVector2Negate", "assimp")
            )
        )(dst);

    [NativeName("aiVector2Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Negate(System.Numerics.Vector2* dst) => DllImport.Vector2Negate(dst);

    [NativeName("aiVector2Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Negate(Ref<System.Numerics.Vector2> dst)
    {
        fixed (System.Numerics.Vector2* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector2Negate(__dsl_dst);
        }
    }

    [NativeName("aiVector2Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Negate(Ref<System.Numerics.Vector2> dst) =>
        DllImport.Vector2Negate(dst);

    [NativeName("aiVector2Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Normalize(System.Numerics.Vector2* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, void>)(
                _slots[107] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[107] = nativeContext.LoadFunction("aiVector2Normalize", "assimp")
            )
        )(v);

    [NativeName("aiVector2Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Normalize(System.Numerics.Vector2* v) =>
        DllImport.Vector2Normalize(v);

    [NativeName("aiVector2Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Normalize(Ref<System.Numerics.Vector2> v)
    {
        fixed (System.Numerics.Vector2* __dsl_v = v)
        {
            ((IAssimp)this).Vector2Normalize(__dsl_v);
        }
    }

    [NativeName("aiVector2Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Normalize(Ref<System.Numerics.Vector2> v) =>
        DllImport.Vector2Normalize(v);

    [NativeName("aiVector2Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Scale(System.Numerics.Vector2* dst, float s) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, float, void>)(
                _slots[108] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[108] = nativeContext.LoadFunction("aiVector2Scale", "assimp")
            )
        )(dst, s);

    [NativeName("aiVector2Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Scale(System.Numerics.Vector2* dst, float s) =>
        DllImport.Vector2Scale(dst, s);

    [NativeName("aiVector2Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Scale(Ref<System.Numerics.Vector2> dst, float s)
    {
        fixed (System.Numerics.Vector2* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector2Scale(__dsl_dst, s);
        }
    }

    [NativeName("aiVector2Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Scale(Ref<System.Numerics.Vector2> dst, float s) =>
        DllImport.Vector2Scale(dst, s);

    [NativeName("aiVector2SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector2SquareLength(System.Numerics.Vector2* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, float>)(
                _slots[109] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[109] = nativeContext.LoadFunction("aiVector2SquareLength", "assimp")
            )
        )(v);

    [NativeName("aiVector2SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector2SquareLength(System.Numerics.Vector2* v) =>
        DllImport.Vector2SquareLength(v);

    [NativeName("aiVector2SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector2SquareLength(Ref<System.Numerics.Vector2> v)
    {
        fixed (System.Numerics.Vector2* __dsl_v = v)
        {
            return (float)((IAssimp)this).Vector2SquareLength(__dsl_v);
        }
    }

    [NativeName("aiVector2SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector2SquareLength(Ref<System.Numerics.Vector2> v) =>
        DllImport.Vector2SquareLength(v);

    [NativeName("aiVector2Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Subtract(System.Numerics.Vector2* dst, System.Numerics.Vector2* src) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, System.Numerics.Vector2*, void>)(
                _slots[110] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[110] = nativeContext.LoadFunction("aiVector2Subtract", "assimp")
            )
        )(dst, src);

    [NativeName("aiVector2Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Subtract(
        System.Numerics.Vector2* dst,
        System.Numerics.Vector2* src
    ) => DllImport.Vector2Subtract(dst, src);

    [NativeName("aiVector2Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2Subtract(Ref<System.Numerics.Vector2> dst, Ref<System.Numerics.Vector2> src)
    {
        fixed (System.Numerics.Vector2* __dsl_src = src)
        fixed (System.Numerics.Vector2* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector2Subtract(__dsl_dst, __dsl_src);
        }
    }

    [NativeName("aiVector2Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2Subtract(
        Ref<System.Numerics.Vector2> dst,
        Ref<System.Numerics.Vector2> src
    ) => DllImport.Vector2Subtract(dst, src);

    [NativeName("aiVector2SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2SymMul(System.Numerics.Vector2* dst, System.Numerics.Vector2* other) =>
        (
            (delegate* unmanaged<System.Numerics.Vector2*, System.Numerics.Vector2*, void>)(
                _slots[111] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[111] = nativeContext.LoadFunction("aiVector2SymMul", "assimp")
            )
        )(dst, other);

    [NativeName("aiVector2SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2SymMul(
        System.Numerics.Vector2* dst,
        System.Numerics.Vector2* other
    ) => DllImport.Vector2SymMul(dst, other);

    [NativeName("aiVector2SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector2SymMul(Ref<System.Numerics.Vector2> dst, Ref<System.Numerics.Vector2> other)
    {
        fixed (System.Numerics.Vector2* __dsl_other = other)
        fixed (System.Numerics.Vector2* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector2SymMul(__dsl_dst, __dsl_other);
        }
    }

    [NativeName("aiVector2SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector2SymMul(
        Ref<System.Numerics.Vector2> dst,
        Ref<System.Numerics.Vector2> other
    ) => DllImport.Vector2SymMul(dst, other);

    [NativeName("aiVector3Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Add(System.Numerics.Vector3* dst, System.Numerics.Vector3* src) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Vector3*, void>)(
                _slots[112] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[112] = nativeContext.LoadFunction("aiVector3Add", "assimp")
            )
        )(dst, src);

    [NativeName("aiVector3Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Add(System.Numerics.Vector3* dst, System.Numerics.Vector3* src) =>
        DllImport.Vector3Add(dst, src);

    [NativeName("aiVector3Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Add(Ref<System.Numerics.Vector3> dst, Ref<System.Numerics.Vector3> src)
    {
        fixed (System.Numerics.Vector3* __dsl_src = src)
        fixed (System.Numerics.Vector3* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector3Add(__dsl_dst, __dsl_src);
        }
    }

    [NativeName("aiVector3Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Add(
        Ref<System.Numerics.Vector3> dst,
        Ref<System.Numerics.Vector3> src
    ) => DllImport.Vector3Add(dst, src);

    [NativeName("aiVector3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector3AreEqual(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Vector3*, int>)(
                _slots[113] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[113] = nativeContext.LoadFunction("aiVector3AreEqual", "assimp")
            )
        )(a, b);

    [NativeName("aiVector3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector3AreEqual(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
        DllImport.Vector3AreEqual(a, b);

    [NativeName("aiVector3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector3AreEqual(Ref<System.Numerics.Vector3> a, Ref<System.Numerics.Vector3> b)
    {
        fixed (System.Numerics.Vector3* __dsl_b = b)
        fixed (System.Numerics.Vector3* __dsl_a = a)
        {
            return (int)((IAssimp)this).Vector3AreEqual(__dsl_a, __dsl_b);
        }
    }

    [NativeName("aiVector3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector3AreEqual(
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b
    ) => DllImport.Vector3AreEqual(a, b);

    [NativeName("aiVector3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector3AreEqualEpsilon(
        System.Numerics.Vector3* a,
        System.Numerics.Vector3* b,
        float epsilon
    ) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Vector3*, float, int>)(
                _slots[114] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[114] = nativeContext.LoadFunction("aiVector3AreEqualEpsilon", "assimp")
            )
        )(a, b, epsilon);

    [NativeName("aiVector3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector3AreEqualEpsilon(
        System.Numerics.Vector3* a,
        System.Numerics.Vector3* b,
        float epsilon
    ) => DllImport.Vector3AreEqualEpsilon(a, b, epsilon);

    [NativeName("aiVector3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector3AreEqualEpsilon(
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b,
        float epsilon
    )
    {
        fixed (System.Numerics.Vector3* __dsl_b = b)
        fixed (System.Numerics.Vector3* __dsl_a = a)
        {
            return (int)((IAssimp)this).Vector3AreEqualEpsilon(__dsl_a, __dsl_b, epsilon);
        }
    }

    [NativeName("aiVector3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector3AreEqualEpsilon(
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b,
        float epsilon
    ) => DllImport.Vector3AreEqualEpsilon(a, b, epsilon);

    [NativeName("aiVector3CrossProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3CrossProduct(
        System.Numerics.Vector3* dst,
        System.Numerics.Vector3* a,
        System.Numerics.Vector3* b
    ) =>
        (
            (delegate* unmanaged<
                System.Numerics.Vector3*,
                System.Numerics.Vector3*,
                System.Numerics.Vector3*,
                void>)(
                _slots[115] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[115] = nativeContext.LoadFunction("aiVector3CrossProduct", "assimp")
            )
        )(dst, a, b);

    [NativeName("aiVector3CrossProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3CrossProduct(
        System.Numerics.Vector3* dst,
        System.Numerics.Vector3* a,
        System.Numerics.Vector3* b
    ) => DllImport.Vector3CrossProduct(dst, a, b);

    [NativeName("aiVector3CrossProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3CrossProduct(
        Ref<System.Numerics.Vector3> dst,
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b
    )
    {
        fixed (System.Numerics.Vector3* __dsl_b = b)
        fixed (System.Numerics.Vector3* __dsl_a = a)
        fixed (System.Numerics.Vector3* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector3CrossProduct(__dsl_dst, __dsl_a, __dsl_b);
        }
    }

    [NativeName("aiVector3CrossProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3CrossProduct(
        Ref<System.Numerics.Vector3> dst,
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b
    ) => DllImport.Vector3CrossProduct(dst, a, b);

    [NativeName("aiVector3DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3DivideByScalar(System.Numerics.Vector3* dst, float s) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, float, void>)(
                _slots[116] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[116] = nativeContext.LoadFunction("aiVector3DivideByScalar", "assimp")
            )
        )(dst, s);

    [NativeName("aiVector3DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3DivideByScalar(System.Numerics.Vector3* dst, float s) =>
        DllImport.Vector3DivideByScalar(dst, s);

    [NativeName("aiVector3DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3DivideByScalar(Ref<System.Numerics.Vector3> dst, float s)
    {
        fixed (System.Numerics.Vector3* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector3DivideByScalar(__dsl_dst, s);
        }
    }

    [NativeName("aiVector3DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3DivideByScalar(Ref<System.Numerics.Vector3> dst, float s) =>
        DllImport.Vector3DivideByScalar(dst, s);

    [NativeName("aiVector3DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3DivideByVector(System.Numerics.Vector3* dst, System.Numerics.Vector3* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Vector3*, void>)(
                _slots[117] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[117] = nativeContext.LoadFunction("aiVector3DivideByVector", "assimp")
            )
        )(dst, v);

    [NativeName("aiVector3DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3DivideByVector(
        System.Numerics.Vector3* dst,
        System.Numerics.Vector3* v
    ) => DllImport.Vector3DivideByVector(dst, v);

    [NativeName("aiVector3DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3DivideByVector(
        Ref<System.Numerics.Vector3> dst,
        Ref<System.Numerics.Vector3> v
    )
    {
        fixed (System.Numerics.Vector3* __dsl_v = v)
        fixed (System.Numerics.Vector3* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector3DivideByVector(__dsl_dst, __dsl_v);
        }
    }

    [NativeName("aiVector3DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3DivideByVector(
        Ref<System.Numerics.Vector3> dst,
        Ref<System.Numerics.Vector3> v
    ) => DllImport.Vector3DivideByVector(dst, v);

    [NativeName("aiVector3DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector3DotProduct(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Vector3*, float>)(
                _slots[118] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[118] = nativeContext.LoadFunction("aiVector3DotProduct", "assimp")
            )
        )(a, b);

    [NativeName("aiVector3DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector3DotProduct(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
        DllImport.Vector3DotProduct(a, b);

    [NativeName("aiVector3DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector3DotProduct(Ref<System.Numerics.Vector3> a, Ref<System.Numerics.Vector3> b)
    {
        fixed (System.Numerics.Vector3* __dsl_b = b)
        fixed (System.Numerics.Vector3* __dsl_a = a)
        {
            return (float)((IAssimp)this).Vector3DotProduct(__dsl_a, __dsl_b);
        }
    }

    [NativeName("aiVector3DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector3DotProduct(
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b
    ) => DllImport.Vector3DotProduct(a, b);

    [NativeName("aiVector3Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector3Length(System.Numerics.Vector3* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, float>)(
                _slots[119] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[119] = nativeContext.LoadFunction("aiVector3Length", "assimp")
            )
        )(v);

    [NativeName("aiVector3Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector3Length(System.Numerics.Vector3* v) => DllImport.Vector3Length(v);

    [NativeName("aiVector3Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector3Length(Ref<System.Numerics.Vector3> v)
    {
        fixed (System.Numerics.Vector3* __dsl_v = v)
        {
            return (float)((IAssimp)this).Vector3Length(__dsl_v);
        }
    }

    [NativeName("aiVector3Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector3Length(Ref<System.Numerics.Vector3> v) => DllImport.Vector3Length(v);

    [NativeName("aiVector3LessThan")]
    [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector3LessThan(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Vector3*, int>)(
                _slots[120] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[120] = nativeContext.LoadFunction("aiVector3LessThan", "assimp")
            )
        )(a, b);

    [NativeName("aiVector3LessThan")]
    [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector3LessThan(System.Numerics.Vector3* a, System.Numerics.Vector3* b) =>
        DllImport.Vector3LessThan(a, b);

    [NativeName("aiVector3LessThan")]
    [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int IAssimp.Vector3LessThan(Ref<System.Numerics.Vector3> a, Ref<System.Numerics.Vector3> b)
    {
        fixed (System.Numerics.Vector3* __dsl_b = b)
        fixed (System.Numerics.Vector3* __dsl_a = a)
        {
            return (int)((IAssimp)this).Vector3LessThan(__dsl_a, __dsl_b);
        }
    }

    [NativeName("aiVector3LessThan")]
    [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Vector3LessThan(
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b
    ) => DllImport.Vector3LessThan(a, b);

    [NativeName("aiVector3Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Negate(System.Numerics.Vector3* dst) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, void>)(
                _slots[121] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[121] = nativeContext.LoadFunction("aiVector3Negate", "assimp")
            )
        )(dst);

    [NativeName("aiVector3Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Negate(System.Numerics.Vector3* dst) => DllImport.Vector3Negate(dst);

    [NativeName("aiVector3Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Negate(Ref<System.Numerics.Vector3> dst)
    {
        fixed (System.Numerics.Vector3* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector3Negate(__dsl_dst);
        }
    }

    [NativeName("aiVector3Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Negate(Ref<System.Numerics.Vector3> dst) =>
        DllImport.Vector3Negate(dst);

    [NativeName("aiVector3Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Normalize(System.Numerics.Vector3* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, void>)(
                _slots[122] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[122] = nativeContext.LoadFunction("aiVector3Normalize", "assimp")
            )
        )(v);

    [NativeName("aiVector3Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Normalize(System.Numerics.Vector3* v) =>
        DllImport.Vector3Normalize(v);

    [NativeName("aiVector3Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Normalize(Ref<System.Numerics.Vector3> v)
    {
        fixed (System.Numerics.Vector3* __dsl_v = v)
        {
            ((IAssimp)this).Vector3Normalize(__dsl_v);
        }
    }

    [NativeName("aiVector3Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Normalize(Ref<System.Numerics.Vector3> v) =>
        DllImport.Vector3Normalize(v);

    [NativeName("aiVector3NormalizeSafe")]
    [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3NormalizeSafe(System.Numerics.Vector3* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, void>)(
                _slots[123] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[123] = nativeContext.LoadFunction("aiVector3NormalizeSafe", "assimp")
            )
        )(v);

    [NativeName("aiVector3NormalizeSafe")]
    [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3NormalizeSafe(System.Numerics.Vector3* v) =>
        DllImport.Vector3NormalizeSafe(v);

    [NativeName("aiVector3NormalizeSafe")]
    [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3NormalizeSafe(Ref<System.Numerics.Vector3> v)
    {
        fixed (System.Numerics.Vector3* __dsl_v = v)
        {
            ((IAssimp)this).Vector3NormalizeSafe(__dsl_v);
        }
    }

    [NativeName("aiVector3NormalizeSafe")]
    [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3NormalizeSafe(Ref<System.Numerics.Vector3> v) =>
        DllImport.Vector3NormalizeSafe(v);

    [NativeName("aiVector3RotateByQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3RotateByQuaternion(System.Numerics.Vector3* v, AssimpQuaternion* q) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, AssimpQuaternion*, void>)(
                _slots[124] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[124] = nativeContext.LoadFunction(
                        "aiVector3RotateByQuaternion",
                        "assimp"
                    )
            )
        )(v, q);

    [NativeName("aiVector3RotateByQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3RotateByQuaternion(System.Numerics.Vector3* v, AssimpQuaternion* q) =>
        DllImport.Vector3RotateByQuaternion(v, q);

    [NativeName("aiVector3RotateByQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3RotateByQuaternion(Ref<System.Numerics.Vector3> v, Ref<AssimpQuaternion> q)
    {
        fixed (AssimpQuaternion* __dsl_q = q)
        fixed (System.Numerics.Vector3* __dsl_v = v)
        {
            ((IAssimp)this).Vector3RotateByQuaternion(__dsl_v, __dsl_q);
        }
    }

    [NativeName("aiVector3RotateByQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3RotateByQuaternion(
        Ref<System.Numerics.Vector3> v,
        Ref<AssimpQuaternion> q
    ) => DllImport.Vector3RotateByQuaternion(v, q);

    [NativeName("aiVector3Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Scale(System.Numerics.Vector3* dst, float s) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, float, void>)(
                _slots[125] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[125] = nativeContext.LoadFunction("aiVector3Scale", "assimp")
            )
        )(dst, s);

    [NativeName("aiVector3Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Scale(System.Numerics.Vector3* dst, float s) =>
        DllImport.Vector3Scale(dst, s);

    [NativeName("aiVector3Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Scale(Ref<System.Numerics.Vector3> dst, float s)
    {
        fixed (System.Numerics.Vector3* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector3Scale(__dsl_dst, s);
        }
    }

    [NativeName("aiVector3Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Scale(Ref<System.Numerics.Vector3> dst, float s) =>
        DllImport.Vector3Scale(dst, s);

    [NativeName("aiVector3SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector3SquareLength(System.Numerics.Vector3* v) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, float>)(
                _slots[126] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[126] = nativeContext.LoadFunction("aiVector3SquareLength", "assimp")
            )
        )(v);

    [NativeName("aiVector3SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector3SquareLength(System.Numerics.Vector3* v) =>
        DllImport.Vector3SquareLength(v);

    [NativeName("aiVector3SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float IAssimp.Vector3SquareLength(Ref<System.Numerics.Vector3> v)
    {
        fixed (System.Numerics.Vector3* __dsl_v = v)
        {
            return (float)((IAssimp)this).Vector3SquareLength(__dsl_v);
        }
    }

    [NativeName("aiVector3SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float Vector3SquareLength(Ref<System.Numerics.Vector3> v) =>
        DllImport.Vector3SquareLength(v);

    [NativeName("aiVector3Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Subtract(System.Numerics.Vector3* dst, System.Numerics.Vector3* src) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Vector3*, void>)(
                _slots[127] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[127] = nativeContext.LoadFunction("aiVector3Subtract", "assimp")
            )
        )(dst, src);

    [NativeName("aiVector3Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Subtract(
        System.Numerics.Vector3* dst,
        System.Numerics.Vector3* src
    ) => DllImport.Vector3Subtract(dst, src);

    [NativeName("aiVector3Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3Subtract(Ref<System.Numerics.Vector3> dst, Ref<System.Numerics.Vector3> src)
    {
        fixed (System.Numerics.Vector3* __dsl_src = src)
        fixed (System.Numerics.Vector3* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector3Subtract(__dsl_dst, __dsl_src);
        }
    }

    [NativeName("aiVector3Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3Subtract(
        Ref<System.Numerics.Vector3> dst,
        Ref<System.Numerics.Vector3> src
    ) => DllImport.Vector3Subtract(dst, src);

    [NativeName("aiVector3SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3SymMul(System.Numerics.Vector3* dst, System.Numerics.Vector3* other) =>
        (
            (delegate* unmanaged<System.Numerics.Vector3*, System.Numerics.Vector3*, void>)(
                _slots[128] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[128] = nativeContext.LoadFunction("aiVector3SymMul", "assimp")
            )
        )(dst, other);

    [NativeName("aiVector3SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3SymMul(
        System.Numerics.Vector3* dst,
        System.Numerics.Vector3* other
    ) => DllImport.Vector3SymMul(dst, other);

    [NativeName("aiVector3SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IAssimp.Vector3SymMul(Ref<System.Numerics.Vector3> dst, Ref<System.Numerics.Vector3> other)
    {
        fixed (System.Numerics.Vector3* __dsl_other = other)
        fixed (System.Numerics.Vector3* __dsl_dst = dst)
        {
            ((IAssimp)this).Vector3SymMul(__dsl_dst, __dsl_other);
        }
    }

    [NativeName("aiVector3SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void Vector3SymMul(
        Ref<System.Numerics.Vector3> dst,
        Ref<System.Numerics.Vector3> other
    ) => DllImport.Vector3SymMul(dst, other);
}
