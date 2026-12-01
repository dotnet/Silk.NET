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

public unsafe partial interface IAssimp
{
    public partial interface Static
    {
        [NativeName("aiApplyPostProcessing")]
        [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
        static abstract Scene* ApplyPostProcessing(Scene* pScene, uint pFlags);

        [NativeName("aiApplyPostProcessing")]
        [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
        static abstract Ptr<Scene> ApplyPostProcessing(Ref<Scene> pScene, uint pFlags);

        [NativeName("aiAttachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
        static abstract void AttachLogStream(LogStream* stream);

        [NativeName("aiAttachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
        static abstract void AttachLogStream(Ref<LogStream> stream);

        [NativeName("aiCopyScene")]
        [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
        static abstract void CopyScene(Scene* pIn, Scene** pOut);

        [NativeName("aiCopyScene")]
        [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
        static abstract void CopyScene(Ref<Scene> pIn, Ref2D<Scene> pOut);

        [NativeName("aiCreatePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
        static abstract Ptr<PropertyStore> CreatePropertyStore();

        [NativeName("aiCreatePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
        static abstract PropertyStore* CreatePropertyStoreRaw();

        [NativeName("aiCreateQuaternionFromMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
        static abstract void CreateQuaternionFromMatrix(
            aiQuaterniont<float>* quat,
            aiMatrix3x3t<float>* mat
        );

        [NativeName("aiCreateQuaternionFromMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
        static abstract void CreateQuaternionFromMatrix(
            Ref<aiQuaterniont<float>> quat,
            Ref<aiMatrix3x3t<float>> mat
        );

        [NativeName("aiDecomposeMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
        static abstract void DecomposeMatrix(
            aiMatrix4x4t<float>* mat,
            System.Numerics.Vector3* scaling,
            aiQuaterniont<float>* rotation,
            System.Numerics.Vector3* position
        );

        [NativeName("aiDecomposeMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
        static abstract void DecomposeMatrix(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<aiQuaterniont<float>> rotation,
            Ref<System.Numerics.Vector3> position
        );

        [NativeName("aiDetachAllLogStreams")]
        [NativeFunction("assimp", EntryPoint = "aiDetachAllLogStreams")]
        static abstract void DetachAllLogStreams();

        [NativeName("aiDetachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
        static abstract Return DetachLogStream(LogStream* stream);

        [NativeName("aiDetachLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
        static abstract Return DetachLogStream(Ref<LogStream> stream);

        [NativeName("aiEnableVerboseLogging")]
        [NativeFunction("assimp", EntryPoint = "aiEnableVerboseLogging")]
        static abstract void EnableVerboseLogging(int d);

        [NativeName("aiExportScene")]
        [NativeFunction("assimp", EntryPoint = "aiExportScene")]
        static abstract Return ExportScene(
            Scene* pScene,
            sbyte* pFormatId,
            sbyte* pFileName,
            uint pPreprocessing
        );

        [NativeName("aiExportScene")]
        [NativeFunction("assimp", EntryPoint = "aiExportScene")]
        static abstract Return ExportScene(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            Ref<sbyte> pFileName,
            uint pPreprocessing
        );

        [NativeName("aiExportSceneEx")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
        static abstract Return ExportSceneEx(
            Scene* pScene,
            sbyte* pFormatId,
            sbyte* pFileName,
            FileIO* pIO,
            uint pPreprocessing
        );

        [NativeName("aiExportSceneEx")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
        static abstract Return ExportSceneEx(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            Ref<sbyte> pFileName,
            Ref<FileIO> pIO,
            uint pPreprocessing
        );

        [NativeName("aiExportSceneToBlob")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
        static abstract ExportDataBlob* ExportSceneToBlob(
            Scene* pScene,
            sbyte* pFormatId,
            uint pPreprocessing
        );

        [NativeName("aiExportSceneToBlob")]
        [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
        static abstract Ptr<ExportDataBlob> ExportSceneToBlob(
            Ref<Scene> pScene,
            Ref<sbyte> pFormatId,
            uint pPreprocessing
        );

        [NativeName("aiFreeScene")]
        [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
        static abstract void FreeScene(Scene* pIn);

        [NativeName("aiFreeScene")]
        [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
        static abstract void FreeScene(Ref<Scene> pIn);

        [NativeName("aiGetBranchName")]
        [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
        static abstract Ptr<sbyte> GetBranchName();

        [NativeName("aiGetBranchName")]
        [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
        static abstract sbyte* GetBranchNameRaw();

        [NativeName("aiGetCompileFlags")]
        [NativeFunction("assimp", EntryPoint = "aiGetCompileFlags")]
        static abstract uint GetCompileFlags();

        [NativeName("aiGetEmbeddedTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
        static abstract Texture* GetEmbeddedTexture(Scene* pIn, sbyte* filename);

        [NativeName("aiGetEmbeddedTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
        static abstract Ptr<Texture> GetEmbeddedTexture(Ref<Scene> pIn, Ref<sbyte> filename);

        [NativeName("aiGetErrorString")]
        [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
        static abstract Ptr<sbyte> GetErrorString();

        [NativeName("aiGetErrorString")]
        [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
        static abstract sbyte* GetErrorStringRaw();

        [NativeName("aiGetExportFormatCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatCount")]
        static abstract nuint GetExportFormatCount();

        [NativeName("aiGetExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
        static abstract Ptr<ExportFormatDesc> GetExportFormatDescription(nuint pIndex);

        [NativeName("aiGetExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
        static abstract ExportFormatDesc* GetExportFormatDescriptionRaw(nuint pIndex);

        [NativeName("aiGetExtensionList")]
        [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
        static abstract void GetExtensionList(String* szOut);

        [NativeName("aiGetExtensionList")]
        [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
        static abstract void GetExtensionList(Ref<String> szOut);

        [NativeName("aiGetImportFormatCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatCount")]
        static abstract nuint GetImportFormatCount();

        [NativeName("aiGetImportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
        static abstract Ptr<aiImporterDesc> GetImportFormatDescription(nuint pIndex);

        [NativeName("aiGetImportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
        static abstract aiImporterDesc* GetImportFormatDescriptionRaw(nuint pIndex);

        [NativeName("aiGetLegalString")]
        [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
        static abstract Ptr<sbyte> GetLegalString();

        [NativeName("aiGetLegalString")]
        [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
        static abstract sbyte* GetLegalStringRaw();

        [NativeName("aiGetMaterialColor")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
        static abstract Return GetMaterialColor(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            System.Numerics.Vector4* pOut
        );

        [NativeName("aiGetMaterialColor")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
        static abstract Return GetMaterialColor(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<System.Numerics.Vector4> pOut
        );

        [NativeName("aiGetMaterialFloatArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
        static abstract Return GetMaterialFloatArray(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            float* pOut,
            uint* pMax
        );

        [NativeName("aiGetMaterialFloatArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
        static abstract Return GetMaterialFloatArray(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<float> pOut,
            Ref<uint> pMax
        );

        [NativeName("aiGetMaterialIntegerArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
        static abstract Return GetMaterialIntegerArray(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            int* pOut,
            uint* pMax
        );

        [NativeName("aiGetMaterialIntegerArray")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
        static abstract Return GetMaterialIntegerArray(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<int> pOut,
            Ref<uint> pMax
        );

        [NativeName("aiGetMaterialProperty")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
        static abstract Return GetMaterialProperty(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            MaterialProperty** pPropOut
        );

        [NativeName("aiGetMaterialProperty")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
        static abstract Return GetMaterialProperty(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref2D<MaterialProperty> pPropOut
        );

        [NativeName("aiGetMaterialString")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
        static abstract Return GetMaterialString(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            String* pOut
        );

        [NativeName("aiGetMaterialString")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
        static abstract Return GetMaterialString(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<String> pOut
        );

        [NativeName("aiGetMaterialTexture")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
        static abstract Return GetMaterialTexture(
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
        static abstract Return GetMaterialTexture(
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
        );

        [NativeName("aiGetMaterialTextureCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
        static abstract uint GetMaterialTextureCount(Material* pMat, TextureType type);

        [NativeName("aiGetMaterialTextureCount")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
        static abstract uint GetMaterialTextureCount(Ref<Material> pMat, TextureType type);

        [NativeName("aiGetMaterialUVTransform")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
        static abstract Return GetMaterialUVTransform(
            Material* pMat,
            sbyte* pKey,
            uint type,
            uint index,
            UVTransform* pOut
        );

        [NativeName("aiGetMaterialUVTransform")]
        [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
        static abstract Return GetMaterialUVTransform(
            Ref<Material> pMat,
            Ref<sbyte> pKey,
            uint type,
            uint index,
            Ref<UVTransform> pOut
        );

        [NativeName("aiGetMemoryRequirements")]
        [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
        static abstract void GetMemoryRequirements(Scene* pIn, MemoryInfo* @in);

        [NativeName("aiGetMemoryRequirements")]
        [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
        static abstract void GetMemoryRequirements(Ref<Scene> pIn, Ref<MemoryInfo> @in);

        [NativeName("aiGetPredefinedLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
        static abstract LogStream GetPredefinedLogStream(DefaultLogStream pStreams, sbyte* file);

        [NativeName("aiGetPredefinedLogStream")]
        [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
        static abstract LogStream GetPredefinedLogStream(
            DefaultLogStream pStreams,
            Ref<sbyte> file
        );

        [NativeName("aiGetVersionMajor")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionMajor")]
        static abstract uint GetVersionMajor();

        [NativeName("aiGetVersionMinor")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionMinor")]
        static abstract uint GetVersionMinor();

        [NativeName("aiGetVersionPatch")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionPatch")]
        static abstract uint GetVersionPatch();

        [NativeName("aiGetVersionRevision")]
        [NativeFunction("assimp", EntryPoint = "aiGetVersionRevision")]
        static abstract uint GetVersionRevision();

        [NativeName("aiIdentityMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
        static abstract void IdentityMatrix3(aiMatrix3x3t<float>* mat);

        [NativeName("aiIdentityMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
        static abstract void IdentityMatrix3(Ref<aiMatrix3x3t<float>> mat);

        [NativeName("aiIdentityMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
        static abstract void IdentityMatrix4(aiMatrix4x4t<float>* mat);

        [NativeName("aiIdentityMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
        static abstract void IdentityMatrix4(Ref<aiMatrix4x4t<float>> mat);

        [NativeName("aiImportFile")]
        [NativeFunction("assimp", EntryPoint = "aiImportFile")]
        static abstract Scene* ImportFile(sbyte* pFile, uint pFlags);

        [NativeName("aiImportFile")]
        [NativeFunction("assimp", EntryPoint = "aiImportFile")]
        static abstract Ptr<Scene> ImportFile(Ref<sbyte> pFile, uint pFlags);

        [NativeName("aiImportFileEx")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
        static abstract Scene* ImportFileEx(sbyte* pFile, uint pFlags, FileIO* pFS);

        [NativeName("aiImportFileEx")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
        static abstract Ptr<Scene> ImportFileEx(Ref<sbyte> pFile, uint pFlags, Ref<FileIO> pFS);

        [NativeName("aiImportFileExWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
        static abstract Scene* ImportFileExWithProperties(
            sbyte* pFile,
            uint pFlags,
            FileIO* pFS,
            PropertyStore* pProps
        );

        [NativeName("aiImportFileExWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
        static abstract Ptr<Scene> ImportFileExWithProperties(
            Ref<sbyte> pFile,
            uint pFlags,
            Ref<FileIO> pFS,
            Ref<PropertyStore> pProps
        );

        [NativeName("aiImportFileFromMemory")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
        static abstract Scene* ImportFileFromMemory(
            sbyte* pBuffer,
            uint pLength,
            uint pFlags,
            sbyte* pHint
        );

        [NativeName("aiImportFileFromMemory")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
        static abstract Ptr<Scene> ImportFileFromMemory(
            Ref<sbyte> pBuffer,
            uint pLength,
            uint pFlags,
            Ref<sbyte> pHint
        );

        [NativeName("aiImportFileFromMemoryWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
        static abstract Scene* ImportFileFromMemoryWithProperties(
            sbyte* pBuffer,
            uint pLength,
            uint pFlags,
            sbyte* pHint,
            PropertyStore* pProps
        );

        [NativeName("aiImportFileFromMemoryWithProperties")]
        [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
        static abstract Ptr<Scene> ImportFileFromMemoryWithProperties(
            Ref<sbyte> pBuffer,
            uint pLength,
            uint pFlags,
            Ref<sbyte> pHint,
            Ref<PropertyStore> pProps
        );

        [NativeName("aiIsExtensionSupported")]
        [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
        static abstract int IsExtensionSupported(sbyte* szExtension);

        [NativeName("aiIsExtensionSupported")]
        [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
        static abstract int IsExtensionSupported(Ref<sbyte> szExtension);

        [NativeName("aiMatrix3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
        static abstract int Matrix3AreEqual(aiMatrix3x3t<float>* a, aiMatrix3x3t<float>* b);

        [NativeName("aiMatrix3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
        static abstract int Matrix3AreEqual(Ref<aiMatrix3x3t<float>> a, Ref<aiMatrix3x3t<float>> b);

        [NativeName("aiMatrix3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
        static abstract int Matrix3AreEqualEpsilon(
            aiMatrix3x3t<float>* a,
            aiMatrix3x3t<float>* b,
            float epsilon
        );

        [NativeName("aiMatrix3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
        static abstract int Matrix3AreEqualEpsilon(
            Ref<aiMatrix3x3t<float>> a,
            Ref<aiMatrix3x3t<float>> b,
            float epsilon
        );

        [NativeName("aiMatrix3Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
        static abstract float Matrix3Determinant(aiMatrix3x3t<float>* mat);

        [NativeName("aiMatrix3Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
        static abstract float Matrix3Determinant(Ref<aiMatrix3x3t<float>> mat);

        [NativeName("aiMatrix3FromMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
        static abstract void Matrix3FromMatrix4(aiMatrix3x3t<float>* dst, aiMatrix4x4t<float>* mat);

        [NativeName("aiMatrix3FromMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
        static abstract void Matrix3FromMatrix4(
            Ref<aiMatrix3x3t<float>> dst,
            Ref<aiMatrix4x4t<float>> mat
        );

        [NativeName("aiMatrix3FromQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
        static abstract void Matrix3FromQuaternion(
            aiMatrix3x3t<float>* mat,
            aiQuaterniont<float>* q
        );

        [NativeName("aiMatrix3FromQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
        static abstract void Matrix3FromQuaternion(
            Ref<aiMatrix3x3t<float>> mat,
            Ref<aiQuaterniont<float>> q
        );

        [NativeName("aiMatrix3FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
        static abstract void Matrix3FromRotationAroundAxis(
            aiMatrix3x3t<float>* mat,
            System.Numerics.Vector3* axis,
            float angle
        );

        [NativeName("aiMatrix3FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
        static abstract void Matrix3FromRotationAroundAxis(
            Ref<aiMatrix3x3t<float>> mat,
            Ref<System.Numerics.Vector3> axis,
            float angle
        );

        [NativeName("aiMatrix3FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
        static abstract void Matrix3FromTo(
            aiMatrix3x3t<float>* mat,
            System.Numerics.Vector3* from,
            System.Numerics.Vector3* to
        );

        [NativeName("aiMatrix3FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
        static abstract void Matrix3FromTo(
            Ref<aiMatrix3x3t<float>> mat,
            Ref<System.Numerics.Vector3> from,
            Ref<System.Numerics.Vector3> to
        );

        [NativeName("aiMatrix3Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
        static abstract void Matrix3Inverse(aiMatrix3x3t<float>* mat);

        [NativeName("aiMatrix3Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
        static abstract void Matrix3Inverse(Ref<aiMatrix3x3t<float>> mat);

        [NativeName("aiMatrix3RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
        static abstract void Matrix3RotationZ(aiMatrix3x3t<float>* mat, float angle);

        [NativeName("aiMatrix3RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
        static abstract void Matrix3RotationZ(Ref<aiMatrix3x3t<float>> mat, float angle);

        [NativeName("aiMatrix3Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
        static abstract void Matrix3Translation(
            aiMatrix3x3t<float>* mat,
            System.Numerics.Vector2* translation
        );

        [NativeName("aiMatrix3Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
        static abstract void Matrix3Translation(
            Ref<aiMatrix3x3t<float>> mat,
            Ref<System.Numerics.Vector2> translation
        );

        [NativeName("aiMatrix4Add")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
        static abstract void Matrix4Add(aiMatrix4x4t<float>* dst, aiMatrix4x4t<float>* src);

        [NativeName("aiMatrix4Add")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
        static abstract void Matrix4Add(Ref<aiMatrix4x4t<float>> dst, Ref<aiMatrix4x4t<float>> src);

        [NativeName("aiMatrix4AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
        static abstract int Matrix4AreEqual(aiMatrix4x4t<float>* a, aiMatrix4x4t<float>* b);

        [NativeName("aiMatrix4AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
        static abstract int Matrix4AreEqual(Ref<aiMatrix4x4t<float>> a, Ref<aiMatrix4x4t<float>> b);

        [NativeName("aiMatrix4AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
        static abstract int Matrix4AreEqualEpsilon(
            aiMatrix4x4t<float>* a,
            aiMatrix4x4t<float>* b,
            float epsilon
        );

        [NativeName("aiMatrix4AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
        static abstract int Matrix4AreEqualEpsilon(
            Ref<aiMatrix4x4t<float>> a,
            Ref<aiMatrix4x4t<float>> b,
            float epsilon
        );

        [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        static abstract void Matrix4DecomposeIntoScalingAxisAnglePosition(
            aiMatrix4x4t<float>* mat,
            System.Numerics.Vector3* scaling,
            System.Numerics.Vector3* axis,
            float* angle,
            System.Numerics.Vector3* position
        );

        [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
        static abstract void Matrix4DecomposeIntoScalingAxisAnglePosition(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<System.Numerics.Vector3> axis,
            Ref<float> angle,
            Ref<System.Numerics.Vector3> position
        );

        [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        static abstract void Matrix4DecomposeIntoScalingEulerAnglesPosition(
            aiMatrix4x4t<float>* mat,
            System.Numerics.Vector3* scaling,
            System.Numerics.Vector3* rotation,
            System.Numerics.Vector3* position
        );

        [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
        static abstract void Matrix4DecomposeIntoScalingEulerAnglesPosition(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<System.Numerics.Vector3> rotation,
            Ref<System.Numerics.Vector3> position
        );

        [NativeName("aiMatrix4DecomposeNoScaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
        static abstract void Matrix4DecomposeNoScaling(
            aiMatrix4x4t<float>* mat,
            aiQuaterniont<float>* rotation,
            System.Numerics.Vector3* position
        );

        [NativeName("aiMatrix4DecomposeNoScaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
        static abstract void Matrix4DecomposeNoScaling(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<aiQuaterniont<float>> rotation,
            Ref<System.Numerics.Vector3> position
        );

        [NativeName("aiMatrix4Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
        static abstract float Matrix4Determinant(aiMatrix4x4t<float>* mat);

        [NativeName("aiMatrix4Determinant")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
        static abstract float Matrix4Determinant(Ref<aiMatrix4x4t<float>> mat);

        [NativeName("aiMatrix4FromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
        static abstract void Matrix4FromEulerAngles(
            aiMatrix4x4t<float>* mat,
            float x,
            float y,
            float z
        );

        [NativeName("aiMatrix4FromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
        static abstract void Matrix4FromEulerAngles(
            Ref<aiMatrix4x4t<float>> mat,
            float x,
            float y,
            float z
        );

        [NativeName("aiMatrix4FromMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
        static abstract void Matrix4FromMatrix3(aiMatrix4x4t<float>* dst, aiMatrix3x3t<float>* mat);

        [NativeName("aiMatrix4FromMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
        static abstract void Matrix4FromMatrix3(
            Ref<aiMatrix4x4t<float>> dst,
            Ref<aiMatrix3x3t<float>> mat
        );

        [NativeName("aiMatrix4FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
        static abstract void Matrix4FromRotationAroundAxis(
            aiMatrix4x4t<float>* mat,
            System.Numerics.Vector3* axis,
            float angle
        );

        [NativeName("aiMatrix4FromRotationAroundAxis")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
        static abstract void Matrix4FromRotationAroundAxis(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<System.Numerics.Vector3> axis,
            float angle
        );

        [NativeName("aiMatrix4FromScalingQuaternionPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
        static abstract void Matrix4FromScalingQuaternionPosition(
            aiMatrix4x4t<float>* mat,
            System.Numerics.Vector3* scaling,
            aiQuaterniont<float>* rotation,
            System.Numerics.Vector3* position
        );

        [NativeName("aiMatrix4FromScalingQuaternionPosition")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
        static abstract void Matrix4FromScalingQuaternionPosition(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<System.Numerics.Vector3> scaling,
            Ref<aiQuaterniont<float>> rotation,
            Ref<System.Numerics.Vector3> position
        );

        [NativeName("aiMatrix4FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
        static abstract void Matrix4FromTo(
            aiMatrix4x4t<float>* mat,
            System.Numerics.Vector3* from,
            System.Numerics.Vector3* to
        );

        [NativeName("aiMatrix4FromTo")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
        static abstract void Matrix4FromTo(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<System.Numerics.Vector3> from,
            Ref<System.Numerics.Vector3> to
        );

        [NativeName("aiMatrix4Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
        static abstract void Matrix4Inverse(aiMatrix4x4t<float>* mat);

        [NativeName("aiMatrix4Inverse")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
        static abstract void Matrix4Inverse(Ref<aiMatrix4x4t<float>> mat);

        [NativeName("aiMatrix4IsIdentity")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
        static abstract int Matrix4IsIdentity(aiMatrix4x4t<float>* mat);

        [NativeName("aiMatrix4IsIdentity")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
        static abstract int Matrix4IsIdentity(Ref<aiMatrix4x4t<float>> mat);

        [NativeName("aiMatrix4RotationX")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
        static abstract void Matrix4RotationX(aiMatrix4x4t<float>* mat, float angle);

        [NativeName("aiMatrix4RotationX")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
        static abstract void Matrix4RotationX(Ref<aiMatrix4x4t<float>> mat, float angle);

        [NativeName("aiMatrix4RotationY")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
        static abstract void Matrix4RotationY(aiMatrix4x4t<float>* mat, float angle);

        [NativeName("aiMatrix4RotationY")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
        static abstract void Matrix4RotationY(Ref<aiMatrix4x4t<float>> mat, float angle);

        [NativeName("aiMatrix4RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
        static abstract void Matrix4RotationZ(aiMatrix4x4t<float>* mat, float angle);

        [NativeName("aiMatrix4RotationZ")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
        static abstract void Matrix4RotationZ(Ref<aiMatrix4x4t<float>> mat, float angle);

        [NativeName("aiMatrix4Scaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
        static abstract void Matrix4Scaling(
            aiMatrix4x4t<float>* mat,
            System.Numerics.Vector3* scaling
        );

        [NativeName("aiMatrix4Scaling")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
        static abstract void Matrix4Scaling(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<System.Numerics.Vector3> scaling
        );

        [NativeName("aiMatrix4Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
        static abstract void Matrix4Translation(
            aiMatrix4x4t<float>* mat,
            System.Numerics.Vector3* translation
        );

        [NativeName("aiMatrix4Translation")]
        [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
        static abstract void Matrix4Translation(
            Ref<aiMatrix4x4t<float>> mat,
            Ref<System.Numerics.Vector3> translation
        );

        [NativeName("aiMultiplyMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
        static abstract void MultiplyMatrix3(aiMatrix3x3t<float>* dst, aiMatrix3x3t<float>* src);

        [NativeName("aiMultiplyMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
        static abstract void MultiplyMatrix3(
            Ref<aiMatrix3x3t<float>> dst,
            Ref<aiMatrix3x3t<float>> src
        );

        [NativeName("aiMultiplyMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
        static abstract void MultiplyMatrix4(aiMatrix4x4t<float>* dst, aiMatrix4x4t<float>* src);

        [NativeName("aiMultiplyMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
        static abstract void MultiplyMatrix4(
            Ref<aiMatrix4x4t<float>> dst,
            Ref<aiMatrix4x4t<float>> src
        );

        [NativeName("aiQuaternionAreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
        static abstract int QuaternionAreEqual(aiQuaterniont<float>* a, aiQuaterniont<float>* b);

        [NativeName("aiQuaternionAreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
        static abstract int QuaternionAreEqual(
            Ref<aiQuaterniont<float>> a,
            Ref<aiQuaterniont<float>> b
        );

        [NativeName("aiQuaternionAreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
        static abstract int QuaternionAreEqualEpsilon(
            aiQuaterniont<float>* a,
            aiQuaterniont<float>* b,
            float epsilon
        );

        [NativeName("aiQuaternionAreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
        static abstract int QuaternionAreEqualEpsilon(
            Ref<aiQuaterniont<float>> a,
            Ref<aiQuaterniont<float>> b,
            float epsilon
        );

        [NativeName("aiQuaternionConjugate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
        static abstract void QuaternionConjugate(aiQuaterniont<float>* q);

        [NativeName("aiQuaternionConjugate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
        static abstract void QuaternionConjugate(Ref<aiQuaterniont<float>> q);

        [NativeName("aiQuaternionFromAxisAngle")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
        static abstract void QuaternionFromAxisAngle(
            aiQuaterniont<float>* q,
            System.Numerics.Vector3* axis,
            float angle
        );

        [NativeName("aiQuaternionFromAxisAngle")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
        static abstract void QuaternionFromAxisAngle(
            Ref<aiQuaterniont<float>> q,
            Ref<System.Numerics.Vector3> axis,
            float angle
        );

        [NativeName("aiQuaternionFromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
        static abstract void QuaternionFromEulerAngles(
            aiQuaterniont<float>* q,
            float x,
            float y,
            float z
        );

        [NativeName("aiQuaternionFromEulerAngles")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
        static abstract void QuaternionFromEulerAngles(
            Ref<aiQuaterniont<float>> q,
            float x,
            float y,
            float z
        );

        [NativeName("aiQuaternionFromNormalizedQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
        static abstract void QuaternionFromNormalizedQuaternion(
            aiQuaterniont<float>* q,
            System.Numerics.Vector3* normalized
        );

        [NativeName("aiQuaternionFromNormalizedQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
        static abstract void QuaternionFromNormalizedQuaternion(
            Ref<aiQuaterniont<float>> q,
            Ref<System.Numerics.Vector3> normalized
        );

        [NativeName("aiQuaternionInterpolate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
        static abstract void QuaternionInterpolate(
            aiQuaterniont<float>* dst,
            aiQuaterniont<float>* start,
            aiQuaterniont<float>* end,
            float factor
        );

        [NativeName("aiQuaternionInterpolate")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
        static abstract void QuaternionInterpolate(
            Ref<aiQuaterniont<float>> dst,
            Ref<aiQuaterniont<float>> start,
            Ref<aiQuaterniont<float>> end,
            float factor
        );

        [NativeName("aiQuaternionMultiply")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
        static abstract void QuaternionMultiply(aiQuaterniont<float>* dst, aiQuaterniont<float>* q);

        [NativeName("aiQuaternionMultiply")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
        static abstract void QuaternionMultiply(
            Ref<aiQuaterniont<float>> dst,
            Ref<aiQuaterniont<float>> q
        );

        [NativeName("aiQuaternionNormalize")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
        static abstract void QuaternionNormalize(aiQuaterniont<float>* q);

        [NativeName("aiQuaternionNormalize")]
        [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
        static abstract void QuaternionNormalize(Ref<aiQuaterniont<float>> q);

        [NativeName("aiReleaseExportBlob")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
        static abstract void ReleaseExportBlob(ExportDataBlob* pData);

        [NativeName("aiReleaseExportBlob")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
        static abstract void ReleaseExportBlob(Ref<ExportDataBlob> pData);

        [NativeName("aiReleaseExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
        static abstract void ReleaseExportFormatDescription(ExportFormatDesc* desc);

        [NativeName("aiReleaseExportFormatDescription")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
        static abstract void ReleaseExportFormatDescription(Ref<ExportFormatDesc> desc);

        [NativeName("aiReleaseImport")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
        static abstract void ReleaseImport(Scene* pScene);

        [NativeName("aiReleaseImport")]
        [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
        static abstract void ReleaseImport(Ref<Scene> pScene);

        [NativeName("aiReleasePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
        static abstract void ReleasePropertyStore(PropertyStore* p);

        [NativeName("aiReleasePropertyStore")]
        [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
        static abstract void ReleasePropertyStore(Ref<PropertyStore> p);

        [NativeName("aiSetImportPropertyFloat")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
        static abstract void SetImportPropertyFloat(
            PropertyStore* store,
            sbyte* szName,
            float value
        );

        [NativeName("aiSetImportPropertyFloat")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
        static abstract void SetImportPropertyFloat(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            float value
        );

        [NativeName("aiSetImportPropertyInteger")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
        static abstract void SetImportPropertyInteger(
            PropertyStore* store,
            sbyte* szName,
            int value
        );

        [NativeName("aiSetImportPropertyInteger")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
        static abstract void SetImportPropertyInteger(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            int value
        );

        [NativeName("aiSetImportPropertyMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
        static abstract void SetImportPropertyMatrix(
            PropertyStore* store,
            sbyte* szName,
            aiMatrix4x4t<float>* mat
        );

        [NativeName("aiSetImportPropertyMatrix")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
        static abstract void SetImportPropertyMatrix(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            Ref<aiMatrix4x4t<float>> mat
        );

        [NativeName("aiSetImportPropertyString")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
        static abstract void SetImportPropertyString(
            PropertyStore* store,
            sbyte* szName,
            String* st
        );

        [NativeName("aiSetImportPropertyString")]
        [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
        static abstract void SetImportPropertyString(
            Ref<PropertyStore> store,
            Ref<sbyte> szName,
            Ref<String> st
        );

        [NativeName("aiTextureTypeToString")]
        [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
        static abstract Ptr<sbyte> TextureTypeToString(TextureType @in);

        [NativeName("aiTextureTypeToString")]
        [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
        static abstract sbyte* TextureTypeToStringRaw(TextureType @in);

        [NativeName("aiTransformVecByMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
        static abstract void TransformVecByMatrix3(
            System.Numerics.Vector3* vec,
            aiMatrix3x3t<float>* mat
        );

        [NativeName("aiTransformVecByMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
        static abstract void TransformVecByMatrix3(
            Ref<System.Numerics.Vector3> vec,
            Ref<aiMatrix3x3t<float>> mat
        );

        [NativeName("aiTransformVecByMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
        static abstract void TransformVecByMatrix4(
            System.Numerics.Vector3* vec,
            aiMatrix4x4t<float>* mat
        );

        [NativeName("aiTransformVecByMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
        static abstract void TransformVecByMatrix4(
            Ref<System.Numerics.Vector3> vec,
            Ref<aiMatrix4x4t<float>> mat
        );

        [NativeName("aiTransposeMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
        static abstract void TransposeMatrix3(aiMatrix3x3t<float>* mat);

        [NativeName("aiTransposeMatrix3")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
        static abstract void TransposeMatrix3(Ref<aiMatrix3x3t<float>> mat);

        [NativeName("aiTransposeMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
        static abstract void TransposeMatrix4(aiMatrix4x4t<float>* mat);

        [NativeName("aiTransposeMatrix4")]
        [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
        static abstract void TransposeMatrix4(Ref<aiMatrix4x4t<float>> mat);

        [NativeName("aiVector2Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
        static abstract void Vector2Add(System.Numerics.Vector2* dst, System.Numerics.Vector2* src);

        [NativeName("aiVector2Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
        static abstract void Vector2Add(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> src
        );

        [NativeName("aiVector2AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
        static abstract int Vector2AreEqual(System.Numerics.Vector2* a, System.Numerics.Vector2* b);

        [NativeName("aiVector2AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
        static abstract int Vector2AreEqual(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b
        );

        [NativeName("aiVector2AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
        static abstract int Vector2AreEqualEpsilon(
            System.Numerics.Vector2* a,
            System.Numerics.Vector2* b,
            float epsilon
        );

        [NativeName("aiVector2AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
        static abstract int Vector2AreEqualEpsilon(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b,
            float epsilon
        );

        [NativeName("aiVector2DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
        static abstract void Vector2DivideByScalar(System.Numerics.Vector2* dst, float s);

        [NativeName("aiVector2DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
        static abstract void Vector2DivideByScalar(Ref<System.Numerics.Vector2> dst, float s);

        [NativeName("aiVector2DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
        static abstract void Vector2DivideByVector(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* v
        );

        [NativeName("aiVector2DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
        static abstract void Vector2DivideByVector(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> v
        );

        [NativeName("aiVector2DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
        static abstract float Vector2DotProduct(
            System.Numerics.Vector2* a,
            System.Numerics.Vector2* b
        );

        [NativeName("aiVector2DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
        static abstract float Vector2DotProduct(
            Ref<System.Numerics.Vector2> a,
            Ref<System.Numerics.Vector2> b
        );

        [NativeName("aiVector2Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
        static abstract float Vector2Length(System.Numerics.Vector2* v);

        [NativeName("aiVector2Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
        static abstract float Vector2Length(Ref<System.Numerics.Vector2> v);

        [NativeName("aiVector2Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
        static abstract void Vector2Negate(System.Numerics.Vector2* dst);

        [NativeName("aiVector2Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
        static abstract void Vector2Negate(Ref<System.Numerics.Vector2> dst);

        [NativeName("aiVector2Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
        static abstract void Vector2Normalize(System.Numerics.Vector2* v);

        [NativeName("aiVector2Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
        static abstract void Vector2Normalize(Ref<System.Numerics.Vector2> v);

        [NativeName("aiVector2Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
        static abstract void Vector2Scale(System.Numerics.Vector2* dst, float s);

        [NativeName("aiVector2Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
        static abstract void Vector2Scale(Ref<System.Numerics.Vector2> dst, float s);

        [NativeName("aiVector2SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
        static abstract float Vector2SquareLength(System.Numerics.Vector2* v);

        [NativeName("aiVector2SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
        static abstract float Vector2SquareLength(Ref<System.Numerics.Vector2> v);

        [NativeName("aiVector2Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
        static abstract void Vector2Subtract(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* src
        );

        [NativeName("aiVector2Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
        static abstract void Vector2Subtract(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> src
        );

        [NativeName("aiVector2SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
        static abstract void Vector2SymMul(
            System.Numerics.Vector2* dst,
            System.Numerics.Vector2* other
        );

        [NativeName("aiVector2SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
        static abstract void Vector2SymMul(
            Ref<System.Numerics.Vector2> dst,
            Ref<System.Numerics.Vector2> other
        );

        [NativeName("aiVector3Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
        static abstract void Vector3Add(System.Numerics.Vector3* dst, System.Numerics.Vector3* src);

        [NativeName("aiVector3Add")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
        static abstract void Vector3Add(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> src
        );

        [NativeName("aiVector3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
        static abstract int Vector3AreEqual(System.Numerics.Vector3* a, System.Numerics.Vector3* b);

        [NativeName("aiVector3AreEqual")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
        static abstract int Vector3AreEqual(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        );

        [NativeName("aiVector3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
        static abstract int Vector3AreEqualEpsilon(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b,
            float epsilon
        );

        [NativeName("aiVector3AreEqualEpsilon")]
        [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
        static abstract int Vector3AreEqualEpsilon(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b,
            float epsilon
        );

        [NativeName("aiVector3CrossProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
        static abstract void Vector3CrossProduct(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        );

        [NativeName("aiVector3CrossProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
        static abstract void Vector3CrossProduct(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        );

        [NativeName("aiVector3DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
        static abstract void Vector3DivideByScalar(System.Numerics.Vector3* dst, float s);

        [NativeName("aiVector3DivideByScalar")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
        static abstract void Vector3DivideByScalar(Ref<System.Numerics.Vector3> dst, float s);

        [NativeName("aiVector3DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
        static abstract void Vector3DivideByVector(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* v
        );

        [NativeName("aiVector3DivideByVector")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
        static abstract void Vector3DivideByVector(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> v
        );

        [NativeName("aiVector3DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
        static abstract float Vector3DotProduct(
            System.Numerics.Vector3* a,
            System.Numerics.Vector3* b
        );

        [NativeName("aiVector3DotProduct")]
        [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
        static abstract float Vector3DotProduct(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        );

        [NativeName("aiVector3Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
        static abstract float Vector3Length(System.Numerics.Vector3* v);

        [NativeName("aiVector3Length")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
        static abstract float Vector3Length(Ref<System.Numerics.Vector3> v);

        [NativeName("aiVector3LessThan")]
        [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
        static abstract int Vector3LessThan(System.Numerics.Vector3* a, System.Numerics.Vector3* b);

        [NativeName("aiVector3LessThan")]
        [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
        static abstract int Vector3LessThan(
            Ref<System.Numerics.Vector3> a,
            Ref<System.Numerics.Vector3> b
        );

        [NativeName("aiVector3Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
        static abstract void Vector3Negate(System.Numerics.Vector3* dst);

        [NativeName("aiVector3Negate")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
        static abstract void Vector3Negate(Ref<System.Numerics.Vector3> dst);

        [NativeName("aiVector3Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
        static abstract void Vector3Normalize(System.Numerics.Vector3* v);

        [NativeName("aiVector3Normalize")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
        static abstract void Vector3Normalize(Ref<System.Numerics.Vector3> v);

        [NativeName("aiVector3NormalizeSafe")]
        [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
        static abstract void Vector3NormalizeSafe(System.Numerics.Vector3* v);

        [NativeName("aiVector3NormalizeSafe")]
        [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
        static abstract void Vector3NormalizeSafe(Ref<System.Numerics.Vector3> v);

        [NativeName("aiVector3RotateByQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
        static abstract void Vector3RotateByQuaternion(
            System.Numerics.Vector3* v,
            aiQuaterniont<float>* q
        );

        [NativeName("aiVector3RotateByQuaternion")]
        [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
        static abstract void Vector3RotateByQuaternion(
            Ref<System.Numerics.Vector3> v,
            Ref<aiQuaterniont<float>> q
        );

        [NativeName("aiVector3Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
        static abstract void Vector3Scale(System.Numerics.Vector3* dst, float s);

        [NativeName("aiVector3Scale")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
        static abstract void Vector3Scale(Ref<System.Numerics.Vector3> dst, float s);

        [NativeName("aiVector3SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
        static abstract float Vector3SquareLength(System.Numerics.Vector3* v);

        [NativeName("aiVector3SquareLength")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
        static abstract float Vector3SquareLength(Ref<System.Numerics.Vector3> v);

        [NativeName("aiVector3Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
        static abstract void Vector3Subtract(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* src
        );

        [NativeName("aiVector3Subtract")]
        [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
        static abstract void Vector3Subtract(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> src
        );

        [NativeName("aiVector3SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
        static abstract void Vector3SymMul(
            System.Numerics.Vector3* dst,
            System.Numerics.Vector3* other
        );

        [NativeName("aiVector3SymMul")]
        [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
        static abstract void Vector3SymMul(
            Ref<System.Numerics.Vector3> dst,
            Ref<System.Numerics.Vector3> other
        );
    }

    [NativeName("aiApplyPostProcessing")]
    [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
    Scene* ApplyPostProcessing(Scene* pScene, uint pFlags);

    [NativeName("aiApplyPostProcessing")]
    [NativeFunction("assimp", EntryPoint = "aiApplyPostProcessing")]
    Ptr<Scene> ApplyPostProcessing(Ref<Scene> pScene, uint pFlags);

    [NativeName("aiAttachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
    void AttachLogStream(LogStream* stream);

    [NativeName("aiAttachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiAttachLogStream")]
    void AttachLogStream(Ref<LogStream> stream);

    [NativeName("aiCopyScene")]
    [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
    void CopyScene(Scene* pIn, Scene** pOut);

    [NativeName("aiCopyScene")]
    [NativeFunction("assimp", EntryPoint = "aiCopyScene")]
    void CopyScene(Ref<Scene> pIn, Ref2D<Scene> pOut);

    [NativeName("aiCreatePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
    Ptr<PropertyStore> CreatePropertyStore();

    [NativeName("aiCreatePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiCreatePropertyStore")]
    PropertyStore* CreatePropertyStoreRaw();

    [NativeName("aiCreateQuaternionFromMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
    void CreateQuaternionFromMatrix(aiQuaterniont<float>* quat, aiMatrix3x3t<float>* mat);

    [NativeName("aiCreateQuaternionFromMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiCreateQuaternionFromMatrix")]
    void CreateQuaternionFromMatrix(Ref<aiQuaterniont<float>> quat, Ref<aiMatrix3x3t<float>> mat);

    [NativeName("aiDecomposeMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
    void DecomposeMatrix(
        aiMatrix4x4t<float>* mat,
        System.Numerics.Vector3* scaling,
        aiQuaterniont<float>* rotation,
        System.Numerics.Vector3* position
    );

    [NativeName("aiDecomposeMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiDecomposeMatrix")]
    void DecomposeMatrix(
        Ref<aiMatrix4x4t<float>> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<aiQuaterniont<float>> rotation,
        Ref<System.Numerics.Vector3> position
    );

    [NativeName("aiDetachAllLogStreams")]
    [NativeFunction("assimp", EntryPoint = "aiDetachAllLogStreams")]
    void DetachAllLogStreams();

    [NativeName("aiDetachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
    Return DetachLogStream(LogStream* stream);

    [NativeName("aiDetachLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiDetachLogStream")]
    Return DetachLogStream(Ref<LogStream> stream);

    [NativeName("aiEnableVerboseLogging")]
    [NativeFunction("assimp", EntryPoint = "aiEnableVerboseLogging")]
    void EnableVerboseLogging(int d);

    [NativeName("aiExportScene")]
    [NativeFunction("assimp", EntryPoint = "aiExportScene")]
    Return ExportScene(Scene* pScene, sbyte* pFormatId, sbyte* pFileName, uint pPreprocessing);

    [NativeName("aiExportScene")]
    [NativeFunction("assimp", EntryPoint = "aiExportScene")]
    Return ExportScene(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        Ref<sbyte> pFileName,
        uint pPreprocessing
    );

    [NativeName("aiExportSceneEx")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
    Return ExportSceneEx(
        Scene* pScene,
        sbyte* pFormatId,
        sbyte* pFileName,
        FileIO* pIO,
        uint pPreprocessing
    );

    [NativeName("aiExportSceneEx")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneEx")]
    Return ExportSceneEx(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        Ref<sbyte> pFileName,
        Ref<FileIO> pIO,
        uint pPreprocessing
    );

    [NativeName("aiExportSceneToBlob")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
    ExportDataBlob* ExportSceneToBlob(Scene* pScene, sbyte* pFormatId, uint pPreprocessing);

    [NativeName("aiExportSceneToBlob")]
    [NativeFunction("assimp", EntryPoint = "aiExportSceneToBlob")]
    Ptr<ExportDataBlob> ExportSceneToBlob(
        Ref<Scene> pScene,
        Ref<sbyte> pFormatId,
        uint pPreprocessing
    );

    [NativeName("aiFreeScene")]
    [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
    void FreeScene(Scene* pIn);

    [NativeName("aiFreeScene")]
    [NativeFunction("assimp", EntryPoint = "aiFreeScene")]
    void FreeScene(Ref<Scene> pIn);

    [NativeName("aiGetBranchName")]
    [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
    Ptr<sbyte> GetBranchName();

    [NativeName("aiGetBranchName")]
    [NativeFunction("assimp", EntryPoint = "aiGetBranchName")]
    sbyte* GetBranchNameRaw();

    [NativeName("aiGetCompileFlags")]
    [NativeFunction("assimp", EntryPoint = "aiGetCompileFlags")]
    uint GetCompileFlags();

    [NativeName("aiGetEmbeddedTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
    Texture* GetEmbeddedTexture(Scene* pIn, sbyte* filename);

    [NativeName("aiGetEmbeddedTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetEmbeddedTexture")]
    Ptr<Texture> GetEmbeddedTexture(Ref<Scene> pIn, Ref<sbyte> filename);

    [NativeName("aiGetErrorString")]
    [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
    Ptr<sbyte> GetErrorString();

    [NativeName("aiGetErrorString")]
    [NativeFunction("assimp", EntryPoint = "aiGetErrorString")]
    sbyte* GetErrorStringRaw();

    [NativeName("aiGetExportFormatCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatCount")]
    nuint GetExportFormatCount();

    [NativeName("aiGetExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
    Ptr<ExportFormatDesc> GetExportFormatDescription(nuint pIndex);

    [NativeName("aiGetExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetExportFormatDescription")]
    ExportFormatDesc* GetExportFormatDescriptionRaw(nuint pIndex);

    [NativeName("aiGetExtensionList")]
    [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
    void GetExtensionList(String* szOut);

    [NativeName("aiGetExtensionList")]
    [NativeFunction("assimp", EntryPoint = "aiGetExtensionList")]
    void GetExtensionList(Ref<String> szOut);

    [NativeName("aiGetImportFormatCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatCount")]
    nuint GetImportFormatCount();

    [NativeName("aiGetImportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
    Ptr<aiImporterDesc> GetImportFormatDescription(nuint pIndex);

    [NativeName("aiGetImportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiGetImportFormatDescription")]
    aiImporterDesc* GetImportFormatDescriptionRaw(nuint pIndex);

    [NativeName("aiGetLegalString")]
    [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
    Ptr<sbyte> GetLegalString();

    [NativeName("aiGetLegalString")]
    [NativeFunction("assimp", EntryPoint = "aiGetLegalString")]
    sbyte* GetLegalStringRaw();

    [NativeName("aiGetMaterialColor")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
    Return GetMaterialColor(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        System.Numerics.Vector4* pOut
    );

    [NativeName("aiGetMaterialColor")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialColor")]
    Return GetMaterialColor(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<System.Numerics.Vector4> pOut
    );

    [NativeName("aiGetMaterialFloatArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
    Return GetMaterialFloatArray(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        float* pOut,
        uint* pMax
    );

    [NativeName("aiGetMaterialFloatArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialFloatArray")]
    Return GetMaterialFloatArray(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<float> pOut,
        Ref<uint> pMax
    );

    [NativeName("aiGetMaterialIntegerArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
    Return GetMaterialIntegerArray(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        int* pOut,
        uint* pMax
    );

    [NativeName("aiGetMaterialIntegerArray")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialIntegerArray")]
    Return GetMaterialIntegerArray(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<int> pOut,
        Ref<uint> pMax
    );

    [NativeName("aiGetMaterialProperty")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
    Return GetMaterialProperty(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        MaterialProperty** pPropOut
    );

    [NativeName("aiGetMaterialProperty")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialProperty")]
    Return GetMaterialProperty(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref2D<MaterialProperty> pPropOut
    );

    [NativeName("aiGetMaterialString")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
    Return GetMaterialString(Material* pMat, sbyte* pKey, uint type, uint index, String* pOut);

    [NativeName("aiGetMaterialString")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialString")]
    Return GetMaterialString(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<String> pOut
    );

    [NativeName("aiGetMaterialTexture")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTexture")]
    Return GetMaterialTexture(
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
    Return GetMaterialTexture(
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
    );

    [NativeName("aiGetMaterialTextureCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
    uint GetMaterialTextureCount(Material* pMat, TextureType type);

    [NativeName("aiGetMaterialTextureCount")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialTextureCount")]
    uint GetMaterialTextureCount(Ref<Material> pMat, TextureType type);

    [NativeName("aiGetMaterialUVTransform")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
    Return GetMaterialUVTransform(
        Material* pMat,
        sbyte* pKey,
        uint type,
        uint index,
        UVTransform* pOut
    );

    [NativeName("aiGetMaterialUVTransform")]
    [NativeFunction("assimp", EntryPoint = "aiGetMaterialUVTransform")]
    Return GetMaterialUVTransform(
        Ref<Material> pMat,
        Ref<sbyte> pKey,
        uint type,
        uint index,
        Ref<UVTransform> pOut
    );

    [NativeName("aiGetMemoryRequirements")]
    [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
    void GetMemoryRequirements(Scene* pIn, MemoryInfo* @in);

    [NativeName("aiGetMemoryRequirements")]
    [NativeFunction("assimp", EntryPoint = "aiGetMemoryRequirements")]
    void GetMemoryRequirements(Ref<Scene> pIn, Ref<MemoryInfo> @in);

    [NativeName("aiGetPredefinedLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
    LogStream GetPredefinedLogStream(DefaultLogStream pStreams, sbyte* file);

    [NativeName("aiGetPredefinedLogStream")]
    [NativeFunction("assimp", EntryPoint = "aiGetPredefinedLogStream")]
    LogStream GetPredefinedLogStream(DefaultLogStream pStreams, Ref<sbyte> file);

    [NativeName("aiGetVersionMajor")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionMajor")]
    uint GetVersionMajor();

    [NativeName("aiGetVersionMinor")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionMinor")]
    uint GetVersionMinor();

    [NativeName("aiGetVersionPatch")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionPatch")]
    uint GetVersionPatch();

    [NativeName("aiGetVersionRevision")]
    [NativeFunction("assimp", EntryPoint = "aiGetVersionRevision")]
    uint GetVersionRevision();

    [NativeName("aiIdentityMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
    void IdentityMatrix3(aiMatrix3x3t<float>* mat);

    [NativeName("aiIdentityMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix3")]
    void IdentityMatrix3(Ref<aiMatrix3x3t<float>> mat);

    [NativeName("aiIdentityMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
    void IdentityMatrix4(aiMatrix4x4t<float>* mat);

    [NativeName("aiIdentityMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiIdentityMatrix4")]
    void IdentityMatrix4(Ref<aiMatrix4x4t<float>> mat);

    [NativeName("aiImportFile")]
    [NativeFunction("assimp", EntryPoint = "aiImportFile")]
    Scene* ImportFile(sbyte* pFile, uint pFlags);

    [NativeName("aiImportFile")]
    [NativeFunction("assimp", EntryPoint = "aiImportFile")]
    Ptr<Scene> ImportFile(Ref<sbyte> pFile, uint pFlags);

    [NativeName("aiImportFileEx")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
    Scene* ImportFileEx(sbyte* pFile, uint pFlags, FileIO* pFS);

    [NativeName("aiImportFileEx")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileEx")]
    Ptr<Scene> ImportFileEx(Ref<sbyte> pFile, uint pFlags, Ref<FileIO> pFS);

    [NativeName("aiImportFileExWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
    Scene* ImportFileExWithProperties(
        sbyte* pFile,
        uint pFlags,
        FileIO* pFS,
        PropertyStore* pProps
    );

    [NativeName("aiImportFileExWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileExWithProperties")]
    Ptr<Scene> ImportFileExWithProperties(
        Ref<sbyte> pFile,
        uint pFlags,
        Ref<FileIO> pFS,
        Ref<PropertyStore> pProps
    );

    [NativeName("aiImportFileFromMemory")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
    Scene* ImportFileFromMemory(sbyte* pBuffer, uint pLength, uint pFlags, sbyte* pHint);

    [NativeName("aiImportFileFromMemory")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemory")]
    Ptr<Scene> ImportFileFromMemory(
        Ref<sbyte> pBuffer,
        uint pLength,
        uint pFlags,
        Ref<sbyte> pHint
    );

    [NativeName("aiImportFileFromMemoryWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
    Scene* ImportFileFromMemoryWithProperties(
        sbyte* pBuffer,
        uint pLength,
        uint pFlags,
        sbyte* pHint,
        PropertyStore* pProps
    );

    [NativeName("aiImportFileFromMemoryWithProperties")]
    [NativeFunction("assimp", EntryPoint = "aiImportFileFromMemoryWithProperties")]
    Ptr<Scene> ImportFileFromMemoryWithProperties(
        Ref<sbyte> pBuffer,
        uint pLength,
        uint pFlags,
        Ref<sbyte> pHint,
        Ref<PropertyStore> pProps
    );

    [NativeName("aiIsExtensionSupported")]
    [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
    int IsExtensionSupported(sbyte* szExtension);

    [NativeName("aiIsExtensionSupported")]
    [NativeFunction("assimp", EntryPoint = "aiIsExtensionSupported")]
    int IsExtensionSupported(Ref<sbyte> szExtension);

    [NativeName("aiMatrix3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
    int Matrix3AreEqual(aiMatrix3x3t<float>* a, aiMatrix3x3t<float>* b);

    [NativeName("aiMatrix3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqual")]
    int Matrix3AreEqual(Ref<aiMatrix3x3t<float>> a, Ref<aiMatrix3x3t<float>> b);

    [NativeName("aiMatrix3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
    int Matrix3AreEqualEpsilon(aiMatrix3x3t<float>* a, aiMatrix3x3t<float>* b, float epsilon);

    [NativeName("aiMatrix3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3AreEqualEpsilon")]
    int Matrix3AreEqualEpsilon(
        Ref<aiMatrix3x3t<float>> a,
        Ref<aiMatrix3x3t<float>> b,
        float epsilon
    );

    [NativeName("aiMatrix3Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
    float Matrix3Determinant(aiMatrix3x3t<float>* mat);

    [NativeName("aiMatrix3Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Determinant")]
    float Matrix3Determinant(Ref<aiMatrix3x3t<float>> mat);

    [NativeName("aiMatrix3FromMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
    void Matrix3FromMatrix4(aiMatrix3x3t<float>* dst, aiMatrix4x4t<float>* mat);

    [NativeName("aiMatrix3FromMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromMatrix4")]
    void Matrix3FromMatrix4(Ref<aiMatrix3x3t<float>> dst, Ref<aiMatrix4x4t<float>> mat);

    [NativeName("aiMatrix3FromQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
    void Matrix3FromQuaternion(aiMatrix3x3t<float>* mat, aiQuaterniont<float>* q);

    [NativeName("aiMatrix3FromQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromQuaternion")]
    void Matrix3FromQuaternion(Ref<aiMatrix3x3t<float>> mat, Ref<aiQuaterniont<float>> q);

    [NativeName("aiMatrix3FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
    void Matrix3FromRotationAroundAxis(
        aiMatrix3x3t<float>* mat,
        System.Numerics.Vector3* axis,
        float angle
    );

    [NativeName("aiMatrix3FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromRotationAroundAxis")]
    void Matrix3FromRotationAroundAxis(
        Ref<aiMatrix3x3t<float>> mat,
        Ref<System.Numerics.Vector3> axis,
        float angle
    );

    [NativeName("aiMatrix3FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
    void Matrix3FromTo(
        aiMatrix3x3t<float>* mat,
        System.Numerics.Vector3* from,
        System.Numerics.Vector3* to
    );

    [NativeName("aiMatrix3FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3FromTo")]
    void Matrix3FromTo(
        Ref<aiMatrix3x3t<float>> mat,
        Ref<System.Numerics.Vector3> from,
        Ref<System.Numerics.Vector3> to
    );

    [NativeName("aiMatrix3Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
    void Matrix3Inverse(aiMatrix3x3t<float>* mat);

    [NativeName("aiMatrix3Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Inverse")]
    void Matrix3Inverse(Ref<aiMatrix3x3t<float>> mat);

    [NativeName("aiMatrix3RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
    void Matrix3RotationZ(aiMatrix3x3t<float>* mat, float angle);

    [NativeName("aiMatrix3RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3RotationZ")]
    void Matrix3RotationZ(Ref<aiMatrix3x3t<float>> mat, float angle);

    [NativeName("aiMatrix3Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
    void Matrix3Translation(aiMatrix3x3t<float>* mat, System.Numerics.Vector2* translation);

    [NativeName("aiMatrix3Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix3Translation")]
    void Matrix3Translation(Ref<aiMatrix3x3t<float>> mat, Ref<System.Numerics.Vector2> translation);

    [NativeName("aiMatrix4Add")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
    void Matrix4Add(aiMatrix4x4t<float>* dst, aiMatrix4x4t<float>* src);

    [NativeName("aiMatrix4Add")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Add")]
    void Matrix4Add(Ref<aiMatrix4x4t<float>> dst, Ref<aiMatrix4x4t<float>> src);

    [NativeName("aiMatrix4AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
    int Matrix4AreEqual(aiMatrix4x4t<float>* a, aiMatrix4x4t<float>* b);

    [NativeName("aiMatrix4AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqual")]
    int Matrix4AreEqual(Ref<aiMatrix4x4t<float>> a, Ref<aiMatrix4x4t<float>> b);

    [NativeName("aiMatrix4AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
    int Matrix4AreEqualEpsilon(aiMatrix4x4t<float>* a, aiMatrix4x4t<float>* b, float epsilon);

    [NativeName("aiMatrix4AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4AreEqualEpsilon")]
    int Matrix4AreEqualEpsilon(
        Ref<aiMatrix4x4t<float>> a,
        Ref<aiMatrix4x4t<float>> b,
        float epsilon
    );

    [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    void Matrix4DecomposeIntoScalingAxisAnglePosition(
        aiMatrix4x4t<float>* mat,
        System.Numerics.Vector3* scaling,
        System.Numerics.Vector3* axis,
        float* angle,
        System.Numerics.Vector3* position
    );

    [NativeName("aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingAxisAnglePosition")]
    void Matrix4DecomposeIntoScalingAxisAnglePosition(
        Ref<aiMatrix4x4t<float>> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<System.Numerics.Vector3> axis,
        Ref<float> angle,
        Ref<System.Numerics.Vector3> position
    );

    [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    void Matrix4DecomposeIntoScalingEulerAnglesPosition(
        aiMatrix4x4t<float>* mat,
        System.Numerics.Vector3* scaling,
        System.Numerics.Vector3* rotation,
        System.Numerics.Vector3* position
    );

    [NativeName("aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeIntoScalingEulerAnglesPosition")]
    void Matrix4DecomposeIntoScalingEulerAnglesPosition(
        Ref<aiMatrix4x4t<float>> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<System.Numerics.Vector3> rotation,
        Ref<System.Numerics.Vector3> position
    );

    [NativeName("aiMatrix4DecomposeNoScaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
    void Matrix4DecomposeNoScaling(
        aiMatrix4x4t<float>* mat,
        aiQuaterniont<float>* rotation,
        System.Numerics.Vector3* position
    );

    [NativeName("aiMatrix4DecomposeNoScaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4DecomposeNoScaling")]
    void Matrix4DecomposeNoScaling(
        Ref<aiMatrix4x4t<float>> mat,
        Ref<aiQuaterniont<float>> rotation,
        Ref<System.Numerics.Vector3> position
    );

    [NativeName("aiMatrix4Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
    float Matrix4Determinant(aiMatrix4x4t<float>* mat);

    [NativeName("aiMatrix4Determinant")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Determinant")]
    float Matrix4Determinant(Ref<aiMatrix4x4t<float>> mat);

    [NativeName("aiMatrix4FromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
    void Matrix4FromEulerAngles(aiMatrix4x4t<float>* mat, float x, float y, float z);

    [NativeName("aiMatrix4FromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromEulerAngles")]
    void Matrix4FromEulerAngles(Ref<aiMatrix4x4t<float>> mat, float x, float y, float z);

    [NativeName("aiMatrix4FromMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
    void Matrix4FromMatrix3(aiMatrix4x4t<float>* dst, aiMatrix3x3t<float>* mat);

    [NativeName("aiMatrix4FromMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromMatrix3")]
    void Matrix4FromMatrix3(Ref<aiMatrix4x4t<float>> dst, Ref<aiMatrix3x3t<float>> mat);

    [NativeName("aiMatrix4FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
    void Matrix4FromRotationAroundAxis(
        aiMatrix4x4t<float>* mat,
        System.Numerics.Vector3* axis,
        float angle
    );

    [NativeName("aiMatrix4FromRotationAroundAxis")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromRotationAroundAxis")]
    void Matrix4FromRotationAroundAxis(
        Ref<aiMatrix4x4t<float>> mat,
        Ref<System.Numerics.Vector3> axis,
        float angle
    );

    [NativeName("aiMatrix4FromScalingQuaternionPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
    void Matrix4FromScalingQuaternionPosition(
        aiMatrix4x4t<float>* mat,
        System.Numerics.Vector3* scaling,
        aiQuaterniont<float>* rotation,
        System.Numerics.Vector3* position
    );

    [NativeName("aiMatrix4FromScalingQuaternionPosition")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromScalingQuaternionPosition")]
    void Matrix4FromScalingQuaternionPosition(
        Ref<aiMatrix4x4t<float>> mat,
        Ref<System.Numerics.Vector3> scaling,
        Ref<aiQuaterniont<float>> rotation,
        Ref<System.Numerics.Vector3> position
    );

    [NativeName("aiMatrix4FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
    void Matrix4FromTo(
        aiMatrix4x4t<float>* mat,
        System.Numerics.Vector3* from,
        System.Numerics.Vector3* to
    );

    [NativeName("aiMatrix4FromTo")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4FromTo")]
    void Matrix4FromTo(
        Ref<aiMatrix4x4t<float>> mat,
        Ref<System.Numerics.Vector3> from,
        Ref<System.Numerics.Vector3> to
    );

    [NativeName("aiMatrix4Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
    void Matrix4Inverse(aiMatrix4x4t<float>* mat);

    [NativeName("aiMatrix4Inverse")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Inverse")]
    void Matrix4Inverse(Ref<aiMatrix4x4t<float>> mat);

    [NativeName("aiMatrix4IsIdentity")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
    int Matrix4IsIdentity(aiMatrix4x4t<float>* mat);

    [NativeName("aiMatrix4IsIdentity")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4IsIdentity")]
    int Matrix4IsIdentity(Ref<aiMatrix4x4t<float>> mat);

    [NativeName("aiMatrix4RotationX")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
    void Matrix4RotationX(aiMatrix4x4t<float>* mat, float angle);

    [NativeName("aiMatrix4RotationX")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationX")]
    void Matrix4RotationX(Ref<aiMatrix4x4t<float>> mat, float angle);

    [NativeName("aiMatrix4RotationY")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
    void Matrix4RotationY(aiMatrix4x4t<float>* mat, float angle);

    [NativeName("aiMatrix4RotationY")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationY")]
    void Matrix4RotationY(Ref<aiMatrix4x4t<float>> mat, float angle);

    [NativeName("aiMatrix4RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
    void Matrix4RotationZ(aiMatrix4x4t<float>* mat, float angle);

    [NativeName("aiMatrix4RotationZ")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4RotationZ")]
    void Matrix4RotationZ(Ref<aiMatrix4x4t<float>> mat, float angle);

    [NativeName("aiMatrix4Scaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
    void Matrix4Scaling(aiMatrix4x4t<float>* mat, System.Numerics.Vector3* scaling);

    [NativeName("aiMatrix4Scaling")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Scaling")]
    void Matrix4Scaling(Ref<aiMatrix4x4t<float>> mat, Ref<System.Numerics.Vector3> scaling);

    [NativeName("aiMatrix4Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
    void Matrix4Translation(aiMatrix4x4t<float>* mat, System.Numerics.Vector3* translation);

    [NativeName("aiMatrix4Translation")]
    [NativeFunction("assimp", EntryPoint = "aiMatrix4Translation")]
    void Matrix4Translation(Ref<aiMatrix4x4t<float>> mat, Ref<System.Numerics.Vector3> translation);

    [NativeName("aiMultiplyMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
    void MultiplyMatrix3(aiMatrix3x3t<float>* dst, aiMatrix3x3t<float>* src);

    [NativeName("aiMultiplyMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix3")]
    void MultiplyMatrix3(Ref<aiMatrix3x3t<float>> dst, Ref<aiMatrix3x3t<float>> src);

    [NativeName("aiMultiplyMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
    void MultiplyMatrix4(aiMatrix4x4t<float>* dst, aiMatrix4x4t<float>* src);

    [NativeName("aiMultiplyMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiMultiplyMatrix4")]
    void MultiplyMatrix4(Ref<aiMatrix4x4t<float>> dst, Ref<aiMatrix4x4t<float>> src);

    [NativeName("aiQuaternionAreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
    int QuaternionAreEqual(aiQuaterniont<float>* a, aiQuaterniont<float>* b);

    [NativeName("aiQuaternionAreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqual")]
    int QuaternionAreEqual(Ref<aiQuaterniont<float>> a, Ref<aiQuaterniont<float>> b);

    [NativeName("aiQuaternionAreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
    int QuaternionAreEqualEpsilon(aiQuaterniont<float>* a, aiQuaterniont<float>* b, float epsilon);

    [NativeName("aiQuaternionAreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionAreEqualEpsilon")]
    int QuaternionAreEqualEpsilon(
        Ref<aiQuaterniont<float>> a,
        Ref<aiQuaterniont<float>> b,
        float epsilon
    );

    [NativeName("aiQuaternionConjugate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
    void QuaternionConjugate(aiQuaterniont<float>* q);

    [NativeName("aiQuaternionConjugate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionConjugate")]
    void QuaternionConjugate(Ref<aiQuaterniont<float>> q);

    [NativeName("aiQuaternionFromAxisAngle")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
    void QuaternionFromAxisAngle(
        aiQuaterniont<float>* q,
        System.Numerics.Vector3* axis,
        float angle
    );

    [NativeName("aiQuaternionFromAxisAngle")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromAxisAngle")]
    void QuaternionFromAxisAngle(
        Ref<aiQuaterniont<float>> q,
        Ref<System.Numerics.Vector3> axis,
        float angle
    );

    [NativeName("aiQuaternionFromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
    void QuaternionFromEulerAngles(aiQuaterniont<float>* q, float x, float y, float z);

    [NativeName("aiQuaternionFromEulerAngles")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromEulerAngles")]
    void QuaternionFromEulerAngles(Ref<aiQuaterniont<float>> q, float x, float y, float z);

    [NativeName("aiQuaternionFromNormalizedQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
    void QuaternionFromNormalizedQuaternion(
        aiQuaterniont<float>* q,
        System.Numerics.Vector3* normalized
    );

    [NativeName("aiQuaternionFromNormalizedQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionFromNormalizedQuaternion")]
    void QuaternionFromNormalizedQuaternion(
        Ref<aiQuaterniont<float>> q,
        Ref<System.Numerics.Vector3> normalized
    );

    [NativeName("aiQuaternionInterpolate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
    void QuaternionInterpolate(
        aiQuaterniont<float>* dst,
        aiQuaterniont<float>* start,
        aiQuaterniont<float>* end,
        float factor
    );

    [NativeName("aiQuaternionInterpolate")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionInterpolate")]
    void QuaternionInterpolate(
        Ref<aiQuaterniont<float>> dst,
        Ref<aiQuaterniont<float>> start,
        Ref<aiQuaterniont<float>> end,
        float factor
    );

    [NativeName("aiQuaternionMultiply")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
    void QuaternionMultiply(aiQuaterniont<float>* dst, aiQuaterniont<float>* q);

    [NativeName("aiQuaternionMultiply")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionMultiply")]
    void QuaternionMultiply(Ref<aiQuaterniont<float>> dst, Ref<aiQuaterniont<float>> q);

    [NativeName("aiQuaternionNormalize")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
    void QuaternionNormalize(aiQuaterniont<float>* q);

    [NativeName("aiQuaternionNormalize")]
    [NativeFunction("assimp", EntryPoint = "aiQuaternionNormalize")]
    void QuaternionNormalize(Ref<aiQuaterniont<float>> q);

    [NativeName("aiReleaseExportBlob")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
    void ReleaseExportBlob(ExportDataBlob* pData);

    [NativeName("aiReleaseExportBlob")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportBlob")]
    void ReleaseExportBlob(Ref<ExportDataBlob> pData);

    [NativeName("aiReleaseExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
    void ReleaseExportFormatDescription(ExportFormatDesc* desc);

    [NativeName("aiReleaseExportFormatDescription")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseExportFormatDescription")]
    void ReleaseExportFormatDescription(Ref<ExportFormatDesc> desc);

    [NativeName("aiReleaseImport")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
    void ReleaseImport(Scene* pScene);

    [NativeName("aiReleaseImport")]
    [NativeFunction("assimp", EntryPoint = "aiReleaseImport")]
    void ReleaseImport(Ref<Scene> pScene);

    [NativeName("aiReleasePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
    void ReleasePropertyStore(PropertyStore* p);

    [NativeName("aiReleasePropertyStore")]
    [NativeFunction("assimp", EntryPoint = "aiReleasePropertyStore")]
    void ReleasePropertyStore(Ref<PropertyStore> p);

    [NativeName("aiSetImportPropertyFloat")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
    void SetImportPropertyFloat(PropertyStore* store, sbyte* szName, float value);

    [NativeName("aiSetImportPropertyFloat")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyFloat")]
    void SetImportPropertyFloat(Ref<PropertyStore> store, Ref<sbyte> szName, float value);

    [NativeName("aiSetImportPropertyInteger")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
    void SetImportPropertyInteger(PropertyStore* store, sbyte* szName, int value);

    [NativeName("aiSetImportPropertyInteger")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyInteger")]
    void SetImportPropertyInteger(Ref<PropertyStore> store, Ref<sbyte> szName, int value);

    [NativeName("aiSetImportPropertyMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
    void SetImportPropertyMatrix(PropertyStore* store, sbyte* szName, aiMatrix4x4t<float>* mat);

    [NativeName("aiSetImportPropertyMatrix")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyMatrix")]
    void SetImportPropertyMatrix(
        Ref<PropertyStore> store,
        Ref<sbyte> szName,
        Ref<aiMatrix4x4t<float>> mat
    );

    [NativeName("aiSetImportPropertyString")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
    void SetImportPropertyString(PropertyStore* store, sbyte* szName, String* st);

    [NativeName("aiSetImportPropertyString")]
    [NativeFunction("assimp", EntryPoint = "aiSetImportPropertyString")]
    void SetImportPropertyString(Ref<PropertyStore> store, Ref<sbyte> szName, Ref<String> st);

    [NativeName("aiTextureTypeToString")]
    [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
    Ptr<sbyte> TextureTypeToString(TextureType @in);

    [NativeName("aiTextureTypeToString")]
    [NativeFunction("assimp", EntryPoint = "aiTextureTypeToString")]
    sbyte* TextureTypeToStringRaw(TextureType @in);

    [NativeName("aiTransformVecByMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
    void TransformVecByMatrix3(System.Numerics.Vector3* vec, aiMatrix3x3t<float>* mat);

    [NativeName("aiTransformVecByMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix3")]
    void TransformVecByMatrix3(Ref<System.Numerics.Vector3> vec, Ref<aiMatrix3x3t<float>> mat);

    [NativeName("aiTransformVecByMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
    void TransformVecByMatrix4(System.Numerics.Vector3* vec, aiMatrix4x4t<float>* mat);

    [NativeName("aiTransformVecByMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransformVecByMatrix4")]
    void TransformVecByMatrix4(Ref<System.Numerics.Vector3> vec, Ref<aiMatrix4x4t<float>> mat);

    [NativeName("aiTransposeMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
    void TransposeMatrix3(aiMatrix3x3t<float>* mat);

    [NativeName("aiTransposeMatrix3")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix3")]
    void TransposeMatrix3(Ref<aiMatrix3x3t<float>> mat);

    [NativeName("aiTransposeMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
    void TransposeMatrix4(aiMatrix4x4t<float>* mat);

    [NativeName("aiTransposeMatrix4")]
    [NativeFunction("assimp", EntryPoint = "aiTransposeMatrix4")]
    void TransposeMatrix4(Ref<aiMatrix4x4t<float>> mat);

    [NativeName("aiVector2Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
    void Vector2Add(System.Numerics.Vector2* dst, System.Numerics.Vector2* src);

    [NativeName("aiVector2Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Add")]
    void Vector2Add(Ref<System.Numerics.Vector2> dst, Ref<System.Numerics.Vector2> src);

    [NativeName("aiVector2AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
    int Vector2AreEqual(System.Numerics.Vector2* a, System.Numerics.Vector2* b);

    [NativeName("aiVector2AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqual")]
    int Vector2AreEqual(Ref<System.Numerics.Vector2> a, Ref<System.Numerics.Vector2> b);

    [NativeName("aiVector2AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
    int Vector2AreEqualEpsilon(
        System.Numerics.Vector2* a,
        System.Numerics.Vector2* b,
        float epsilon
    );

    [NativeName("aiVector2AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector2AreEqualEpsilon")]
    int Vector2AreEqualEpsilon(
        Ref<System.Numerics.Vector2> a,
        Ref<System.Numerics.Vector2> b,
        float epsilon
    );

    [NativeName("aiVector2DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
    void Vector2DivideByScalar(System.Numerics.Vector2* dst, float s);

    [NativeName("aiVector2DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByScalar")]
    void Vector2DivideByScalar(Ref<System.Numerics.Vector2> dst, float s);

    [NativeName("aiVector2DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
    void Vector2DivideByVector(System.Numerics.Vector2* dst, System.Numerics.Vector2* v);

    [NativeName("aiVector2DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DivideByVector")]
    void Vector2DivideByVector(Ref<System.Numerics.Vector2> dst, Ref<System.Numerics.Vector2> v);

    [NativeName("aiVector2DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
    float Vector2DotProduct(System.Numerics.Vector2* a, System.Numerics.Vector2* b);

    [NativeName("aiVector2DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector2DotProduct")]
    float Vector2DotProduct(Ref<System.Numerics.Vector2> a, Ref<System.Numerics.Vector2> b);

    [NativeName("aiVector2Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
    float Vector2Length(System.Numerics.Vector2* v);

    [NativeName("aiVector2Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Length")]
    float Vector2Length(Ref<System.Numerics.Vector2> v);

    [NativeName("aiVector2Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
    void Vector2Negate(System.Numerics.Vector2* dst);

    [NativeName("aiVector2Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Negate")]
    void Vector2Negate(Ref<System.Numerics.Vector2> dst);

    [NativeName("aiVector2Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
    void Vector2Normalize(System.Numerics.Vector2* v);

    [NativeName("aiVector2Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Normalize")]
    void Vector2Normalize(Ref<System.Numerics.Vector2> v);

    [NativeName("aiVector2Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
    void Vector2Scale(System.Numerics.Vector2* dst, float s);

    [NativeName("aiVector2Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Scale")]
    void Vector2Scale(Ref<System.Numerics.Vector2> dst, float s);

    [NativeName("aiVector2SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
    float Vector2SquareLength(System.Numerics.Vector2* v);

    [NativeName("aiVector2SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SquareLength")]
    float Vector2SquareLength(Ref<System.Numerics.Vector2> v);

    [NativeName("aiVector2Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
    void Vector2Subtract(System.Numerics.Vector2* dst, System.Numerics.Vector2* src);

    [NativeName("aiVector2Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector2Subtract")]
    void Vector2Subtract(Ref<System.Numerics.Vector2> dst, Ref<System.Numerics.Vector2> src);

    [NativeName("aiVector2SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
    void Vector2SymMul(System.Numerics.Vector2* dst, System.Numerics.Vector2* other);

    [NativeName("aiVector2SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector2SymMul")]
    void Vector2SymMul(Ref<System.Numerics.Vector2> dst, Ref<System.Numerics.Vector2> other);

    [NativeName("aiVector3Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
    void Vector3Add(System.Numerics.Vector3* dst, System.Numerics.Vector3* src);

    [NativeName("aiVector3Add")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Add")]
    void Vector3Add(Ref<System.Numerics.Vector3> dst, Ref<System.Numerics.Vector3> src);

    [NativeName("aiVector3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
    int Vector3AreEqual(System.Numerics.Vector3* a, System.Numerics.Vector3* b);

    [NativeName("aiVector3AreEqual")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqual")]
    int Vector3AreEqual(Ref<System.Numerics.Vector3> a, Ref<System.Numerics.Vector3> b);

    [NativeName("aiVector3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
    int Vector3AreEqualEpsilon(
        System.Numerics.Vector3* a,
        System.Numerics.Vector3* b,
        float epsilon
    );

    [NativeName("aiVector3AreEqualEpsilon")]
    [NativeFunction("assimp", EntryPoint = "aiVector3AreEqualEpsilon")]
    int Vector3AreEqualEpsilon(
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b,
        float epsilon
    );

    [NativeName("aiVector3CrossProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
    void Vector3CrossProduct(
        System.Numerics.Vector3* dst,
        System.Numerics.Vector3* a,
        System.Numerics.Vector3* b
    );

    [NativeName("aiVector3CrossProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3CrossProduct")]
    void Vector3CrossProduct(
        Ref<System.Numerics.Vector3> dst,
        Ref<System.Numerics.Vector3> a,
        Ref<System.Numerics.Vector3> b
    );

    [NativeName("aiVector3DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
    void Vector3DivideByScalar(System.Numerics.Vector3* dst, float s);

    [NativeName("aiVector3DivideByScalar")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByScalar")]
    void Vector3DivideByScalar(Ref<System.Numerics.Vector3> dst, float s);

    [NativeName("aiVector3DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
    void Vector3DivideByVector(System.Numerics.Vector3* dst, System.Numerics.Vector3* v);

    [NativeName("aiVector3DivideByVector")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DivideByVector")]
    void Vector3DivideByVector(Ref<System.Numerics.Vector3> dst, Ref<System.Numerics.Vector3> v);

    [NativeName("aiVector3DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
    float Vector3DotProduct(System.Numerics.Vector3* a, System.Numerics.Vector3* b);

    [NativeName("aiVector3DotProduct")]
    [NativeFunction("assimp", EntryPoint = "aiVector3DotProduct")]
    float Vector3DotProduct(Ref<System.Numerics.Vector3> a, Ref<System.Numerics.Vector3> b);

    [NativeName("aiVector3Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
    float Vector3Length(System.Numerics.Vector3* v);

    [NativeName("aiVector3Length")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Length")]
    float Vector3Length(Ref<System.Numerics.Vector3> v);

    [NativeName("aiVector3LessThan")]
    [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
    int Vector3LessThan(System.Numerics.Vector3* a, System.Numerics.Vector3* b);

    [NativeName("aiVector3LessThan")]
    [NativeFunction("assimp", EntryPoint = "aiVector3LessThan")]
    int Vector3LessThan(Ref<System.Numerics.Vector3> a, Ref<System.Numerics.Vector3> b);

    [NativeName("aiVector3Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
    void Vector3Negate(System.Numerics.Vector3* dst);

    [NativeName("aiVector3Negate")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Negate")]
    void Vector3Negate(Ref<System.Numerics.Vector3> dst);

    [NativeName("aiVector3Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
    void Vector3Normalize(System.Numerics.Vector3* v);

    [NativeName("aiVector3Normalize")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Normalize")]
    void Vector3Normalize(Ref<System.Numerics.Vector3> v);

    [NativeName("aiVector3NormalizeSafe")]
    [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
    void Vector3NormalizeSafe(System.Numerics.Vector3* v);

    [NativeName("aiVector3NormalizeSafe")]
    [NativeFunction("assimp", EntryPoint = "aiVector3NormalizeSafe")]
    void Vector3NormalizeSafe(Ref<System.Numerics.Vector3> v);

    [NativeName("aiVector3RotateByQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
    void Vector3RotateByQuaternion(System.Numerics.Vector3* v, aiQuaterniont<float>* q);

    [NativeName("aiVector3RotateByQuaternion")]
    [NativeFunction("assimp", EntryPoint = "aiVector3RotateByQuaternion")]
    void Vector3RotateByQuaternion(Ref<System.Numerics.Vector3> v, Ref<aiQuaterniont<float>> q);

    [NativeName("aiVector3Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
    void Vector3Scale(System.Numerics.Vector3* dst, float s);

    [NativeName("aiVector3Scale")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Scale")]
    void Vector3Scale(Ref<System.Numerics.Vector3> dst, float s);

    [NativeName("aiVector3SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
    float Vector3SquareLength(System.Numerics.Vector3* v);

    [NativeName("aiVector3SquareLength")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SquareLength")]
    float Vector3SquareLength(Ref<System.Numerics.Vector3> v);

    [NativeName("aiVector3Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
    void Vector3Subtract(System.Numerics.Vector3* dst, System.Numerics.Vector3* src);

    [NativeName("aiVector3Subtract")]
    [NativeFunction("assimp", EntryPoint = "aiVector3Subtract")]
    void Vector3Subtract(Ref<System.Numerics.Vector3> dst, Ref<System.Numerics.Vector3> src);

    [NativeName("aiVector3SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
    void Vector3SymMul(System.Numerics.Vector3* dst, System.Numerics.Vector3* other);

    [NativeName("aiVector3SymMul")]
    [NativeFunction("assimp", EntryPoint = "aiVector3SymMul")]
    void Vector3SymMul(Ref<System.Numerics.Vector3> dst, Ref<System.Numerics.Vector3> other);
}
