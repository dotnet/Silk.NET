// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvBuiltIn_")]
public enum VBuiltIn : uint
{
    [NativeName("SpvBuiltInPosition")]
    Position = 0,

    [NativeName("SpvBuiltInPointSize")]
    PointSize = 1,

    [NativeName("SpvBuiltInClipDistance")]
    ClipDistance = 3,

    [NativeName("SpvBuiltInCullDistance")]
    CullDistance = 4,

    [NativeName("SpvBuiltInVertexId")]
    VertexId = 5,

    [NativeName("SpvBuiltInInstanceId")]
    InstanceId = 6,

    [NativeName("SpvBuiltInPrimitiveId")]
    PrimitiveId = 7,

    [NativeName("SpvBuiltInInvocationId")]
    InvocationId = 8,

    [NativeName("SpvBuiltInLayer")]
    Layer = 9,

    [NativeName("SpvBuiltInViewportIndex")]
    ViewportIndex = 10,

    [NativeName("SpvBuiltInTessLevelOuter")]
    TessLevelOuter = 11,

    [NativeName("SpvBuiltInTessLevelInner")]
    TessLevelInner = 12,

    [NativeName("SpvBuiltInTessCoord")]
    TessCoord = 13,

    [NativeName("SpvBuiltInPatchVertices")]
    PatchVertices = 14,

    [NativeName("SpvBuiltInFragCoord")]
    FragCoord = 15,

    [NativeName("SpvBuiltInPointCoord")]
    PointCoord = 16,

    [NativeName("SpvBuiltInFrontFacing")]
    FrontFacing = 17,

    [NativeName("SpvBuiltInSampleId")]
    SampleId = 18,

    [NativeName("SpvBuiltInSamplePosition")]
    SamplePosition = 19,

    [NativeName("SpvBuiltInSampleMask")]
    SampleMask = 20,

    [NativeName("SpvBuiltInFragDepth")]
    FragDepth = 22,

    [NativeName("SpvBuiltInHelperInvocation")]
    HelperInvocation = 23,

    [NativeName("SpvBuiltInNumWorkgroups")]
    NumWorkgroups = 24,

    [NativeName("SpvBuiltInWorkgroupSize")]
    WorkgroupSize = 25,

    [NativeName("SpvBuiltInWorkgroupId")]
    WorkgroupId = 26,

    [NativeName("SpvBuiltInLocalInvocationId")]
    LocalInvocationId = 27,

    [NativeName("SpvBuiltInGlobalInvocationId")]
    GlobalInvocationId = 28,

    [NativeName("SpvBuiltInLocalInvocationIndex")]
    LocalInvocationIndex = 29,

    [NativeName("SpvBuiltInWorkDim")]
    WorkDim = 30,

    [NativeName("SpvBuiltInGlobalSize")]
    GlobalSize = 31,

    [NativeName("SpvBuiltInEnqueuedWorkgroupSize")]
    EnqueuedWorkgroupSize = 32,

    [NativeName("SpvBuiltInGlobalOffset")]
    GlobalOffset = 33,

    [NativeName("SpvBuiltInGlobalLinearId")]
    GlobalLinearId = 34,

    [NativeName("SpvBuiltInSubgroupSize")]
    SubgroupSize = 36,

    [NativeName("SpvBuiltInSubgroupMaxSize")]
    SubgroupMaxSize = 37,

    [NativeName("SpvBuiltInNumSubgroups")]
    NumSubgroups = 38,

    [NativeName("SpvBuiltInNumEnqueuedSubgroups")]
    NumEnqueuedSubgroups = 39,

    [NativeName("SpvBuiltInSubgroupId")]
    SubgroupId = 40,

    [NativeName("SpvBuiltInSubgroupLocalInvocationId")]
    SubgroupLocalInvocationId = 41,

    [NativeName("SpvBuiltInVertexIndex")]
    VertexIndex = 42,

    [NativeName("SpvBuiltInInstanceIndex")]
    InstanceIndex = 43,

    [NativeName("SpvBuiltInCoreIDARM")]
    CoreIdarm = 4160,

    [NativeName("SpvBuiltInCoreCountARM")]
    CoreCountArm = 4161,

    [NativeName("SpvBuiltInCoreMaxIDARM")]
    CoreMaxIdarm = 4162,

    [NativeName("SpvBuiltInWarpIDARM")]
    WarpIdarm = 4163,

    [NativeName("SpvBuiltInWarpMaxIDARM")]
    WarpMaxIdarm = 4164,

    [NativeName("SpvBuiltInSubgroupEqMask")]
    SubgroupEqMask = 4416,

    [NativeName("SpvBuiltInSubgroupEqMaskKHR")]
    SubgroupEqMaskKhr = 4416,

    [NativeName("SpvBuiltInSubgroupGeMask")]
    SubgroupGeMask = 4417,

    [NativeName("SpvBuiltInSubgroupGeMaskKHR")]
    SubgroupGeMaskKhr = 4417,

    [NativeName("SpvBuiltInSubgroupGtMask")]
    SubgroupGtMask = 4418,

    [NativeName("SpvBuiltInSubgroupGtMaskKHR")]
    SubgroupGtMaskKhr = 4418,

    [NativeName("SpvBuiltInSubgroupLeMask")]
    SubgroupLeMask = 4419,

    [NativeName("SpvBuiltInSubgroupLeMaskKHR")]
    SubgroupLeMaskKhr = 4419,

    [NativeName("SpvBuiltInSubgroupLtMask")]
    SubgroupLtMask = 4420,

    [NativeName("SpvBuiltInSubgroupLtMaskKHR")]
    SubgroupLtMaskKhr = 4420,

    [NativeName("SpvBuiltInBaseVertex")]
    BaseVertex = 4424,

    [NativeName("SpvBuiltInBaseInstance")]
    BaseInstance = 4425,

    [NativeName("SpvBuiltInDrawIndex")]
    DrawIndex = 4426,

    [NativeName("SpvBuiltInPrimitiveShadingRateKHR")]
    PrimitiveShadingRateKhr = 4432,

    [NativeName("SpvBuiltInDeviceIndex")]
    DeviceIndex = 4438,

    [NativeName("SpvBuiltInViewIndex")]
    ViewIndex = 4440,

    [NativeName("SpvBuiltInShadingRateKHR")]
    ShadingRateKhr = 4444,

    [NativeName("SpvBuiltInTileOffsetQCOM")]
    TileOffsetQcom = 4492,

    [NativeName("SpvBuiltInTileDimensionQCOM")]
    TileDimensionQcom = 4493,

    [NativeName("SpvBuiltInTileApronSizeQCOM")]
    TileApronSizeQcom = 4494,

    [NativeName("SpvBuiltInBaryCoordNoPerspAMD")]
    BaryCoordNoPerspAmd = 4992,

    [NativeName("SpvBuiltInBaryCoordNoPerspCentroidAMD")]
    BaryCoordNoPerspCentroidAmd = 4993,

    [NativeName("SpvBuiltInBaryCoordNoPerspSampleAMD")]
    BaryCoordNoPerspSampleAmd = 4994,

    [NativeName("SpvBuiltInBaryCoordSmoothAMD")]
    BaryCoordSmoothAmd = 4995,

    [NativeName("SpvBuiltInBaryCoordSmoothCentroidAMD")]
    BaryCoordSmoothCentroidAmd = 4996,

    [NativeName("SpvBuiltInBaryCoordSmoothSampleAMD")]
    BaryCoordSmoothSampleAmd = 4997,

    [NativeName("SpvBuiltInBaryCoordPullModelAMD")]
    BaryCoordPullModelAmd = 4998,

    [NativeName("SpvBuiltInFragStencilRefEXT")]
    FragStencilRefExt = 5014,

    [NativeName("SpvBuiltInRemainingRecursionLevelsAMDX")]
    RemainingRecursionLevelsAmdx = 5021,

    [NativeName("SpvBuiltInShaderIndexAMDX")]
    ShaderIndexAmdx = 5073,

    [NativeName("SpvBuiltInSamplerHeapEXT")]
    SamplerHeapExt = 5122,

    [NativeName("SpvBuiltInResourceHeapEXT")]
    ResourceHeapExt = 5123,

    [NativeName("SpvBuiltInViewportMaskNV")]
    ViewportMaskNV = 5253,

    [NativeName("SpvBuiltInSecondaryPositionNV")]
    SecondaryPositionNV = 5257,

    [NativeName("SpvBuiltInSecondaryViewportMaskNV")]
    SecondaryViewportMaskNV = 5258,

    [NativeName("SpvBuiltInPositionPerViewNV")]
    PositionPerViewNV = 5261,

    [NativeName("SpvBuiltInViewportMaskPerViewNV")]
    ViewportMaskPerViewNV = 5262,

    [NativeName("SpvBuiltInFullyCoveredEXT")]
    FullyCoveredExt = 5264,

    [NativeName("SpvBuiltInTaskCountNV")]
    TaskCountNV = 5274,

    [NativeName("SpvBuiltInPrimitiveCountNV")]
    PrimitiveCountNV = 5275,

    [NativeName("SpvBuiltInPrimitiveIndicesNV")]
    PrimitiveIndicesNV = 5276,

    [NativeName("SpvBuiltInClipDistancePerViewNV")]
    ClipDistancePerViewNV = 5277,

    [NativeName("SpvBuiltInCullDistancePerViewNV")]
    CullDistancePerViewNV = 5278,

    [NativeName("SpvBuiltInLayerPerViewNV")]
    LayerPerViewNV = 5279,

    [NativeName("SpvBuiltInMeshViewCountNV")]
    MeshViewCountNV = 5280,

    [NativeName("SpvBuiltInMeshViewIndicesNV")]
    MeshViewIndicesNV = 5281,

    [NativeName("SpvBuiltInBaryCoordKHR")]
    BaryCoordKhr = 5286,

    [NativeName("SpvBuiltInBaryCoordNV")]
    BaryCoordNV = 5286,

    [NativeName("SpvBuiltInBaryCoordNoPerspKHR")]
    BaryCoordNoPerspKhr = 5287,

    [NativeName("SpvBuiltInBaryCoordNoPerspNV")]
    BaryCoordNoPerspNV = 5287,

    [NativeName("SpvBuiltInFragSizeEXT")]
    FragSizeExt = 5292,

    [NativeName("SpvBuiltInFragmentSizeNV")]
    FragmentSizeNV = 5292,

    [NativeName("SpvBuiltInFragInvocationCountEXT")]
    FragInvocationCountExt = 5293,

    [NativeName("SpvBuiltInInvocationsPerPixelNV")]
    InvocationsPerPixelNV = 5293,

    [NativeName("SpvBuiltInPrimitivePointIndicesEXT")]
    PrimitivePointIndicesExt = 5294,

    [NativeName("SpvBuiltInPrimitiveLineIndicesEXT")]
    PrimitiveLineIndicesExt = 5295,

    [NativeName("SpvBuiltInPrimitiveTriangleIndicesEXT")]
    PrimitiveTriangleIndicesExt = 5296,

    [NativeName("SpvBuiltInCullPrimitiveEXT")]
    CullPrimitiveExt = 5299,

    [NativeName("SpvBuiltInLaunchIdKHR")]
    LaunchIdKhr = 5319,

    [NativeName("SpvBuiltInLaunchIdNV")]
    LaunchIdNV = 5319,

    [NativeName("SpvBuiltInLaunchSizeKHR")]
    LaunchSizeKhr = 5320,

    [NativeName("SpvBuiltInLaunchSizeNV")]
    LaunchSizeNV = 5320,

    [NativeName("SpvBuiltInWorldRayOriginKHR")]
    WorldRayOriginKhr = 5321,

    [NativeName("SpvBuiltInWorldRayOriginNV")]
    WorldRayOriginNV = 5321,

    [NativeName("SpvBuiltInWorldRayDirectionKHR")]
    WorldRayDirectionKhr = 5322,

    [NativeName("SpvBuiltInWorldRayDirectionNV")]
    WorldRayDirectionNV = 5322,

    [NativeName("SpvBuiltInObjectRayOriginKHR")]
    ObjectRayOriginKhr = 5323,

    [NativeName("SpvBuiltInObjectRayOriginNV")]
    ObjectRayOriginNV = 5323,

    [NativeName("SpvBuiltInObjectRayDirectionKHR")]
    ObjectRayDirectionKhr = 5324,

    [NativeName("SpvBuiltInObjectRayDirectionNV")]
    ObjectRayDirectionNV = 5324,

    [NativeName("SpvBuiltInRayTminKHR")]
    RayTminKhr = 5325,

    [NativeName("SpvBuiltInRayTminNV")]
    RayTminNV = 5325,

    [NativeName("SpvBuiltInRayTmaxKHR")]
    RayTmaxKhr = 5326,

    [NativeName("SpvBuiltInRayTmaxNV")]
    RayTmaxNV = 5326,

    [NativeName("SpvBuiltInInstanceCustomIndexKHR")]
    InstanceCustomIndexKhr = 5327,

    [NativeName("SpvBuiltInInstanceCustomIndexNV")]
    InstanceCustomIndexNV = 5327,

    [NativeName("SpvBuiltInObjectToWorldKHR")]
    ObjectToWorldKhr = 5330,

    [NativeName("SpvBuiltInObjectToWorldNV")]
    ObjectToWorldNV = 5330,

    [NativeName("SpvBuiltInWorldToObjectKHR")]
    WorldToObjectKhr = 5331,

    [NativeName("SpvBuiltInWorldToObjectNV")]
    WorldToObjectNV = 5331,

    [NativeName("SpvBuiltInHitTNV")]
    HitTnv = 5332,

    [NativeName("SpvBuiltInHitKindKHR")]
    HitKindKhr = 5333,

    [NativeName("SpvBuiltInHitKindNV")]
    HitKindNV = 5333,

    [NativeName("SpvBuiltInCurrentRayTimeNV")]
    CurrentRayTimeNV = 5334,

    [NativeName("SpvBuiltInHitTriangleVertexPositionsKHR")]
    HitTriangleVertexPositionsKhr = 5335,

    [NativeName("SpvBuiltInHitMicroTriangleVertexPositionsNV")]
    HitMicroTriangleVertexPositionsNV = 5337,

    [NativeName("SpvBuiltInHitMicroTriangleVertexBarycentricsNV")]
    HitMicroTriangleVertexBarycentricsNV = 5344,

    [NativeName("SpvBuiltInIncomingRayFlagsKHR")]
    IncomingRayFlagsKhr = 5351,

    [NativeName("SpvBuiltInIncomingRayFlagsNV")]
    IncomingRayFlagsNV = 5351,

    [NativeName("SpvBuiltInRayGeometryIndexKHR")]
    RayGeometryIndexKhr = 5352,

    [NativeName("SpvBuiltInHitIsSphereNV")]
    HitIsSphereNV = 5359,

    [NativeName("SpvBuiltInHitIsLSSNV")]
    HitIsLssnv = 5360,

    [NativeName("SpvBuiltInHitSpherePositionNV")]
    HitSpherePositionNV = 5361,

    [NativeName("SpvBuiltInWarpsPerSMNV")]
    WarpsPerSmnv = 5374,

    [NativeName("SpvBuiltInSMCountNV")]
    SMCountNV = 5375,

    [NativeName("SpvBuiltInWarpIDNV")]
    WarpIdnv = 5376,

    [NativeName("SpvBuiltInSMIDNV")]
    Smidnv = 5377,

    [NativeName("SpvBuiltInHitLSSPositionsNV")]
    HitLssPositionsNV = 5396,

    [NativeName("SpvBuiltInHitKindFrontFacingMicroTriangleNV")]
    HitKindFrontFacingMicroTriangleNV = 5405,

    [NativeName("SpvBuiltInHitKindBackFacingMicroTriangleNV")]
    HitKindBackFacingMicroTriangleNV = 5406,

    [NativeName("SpvBuiltInHitSphereRadiusNV")]
    HitSphereRadiusNV = 5420,

    [NativeName("SpvBuiltInHitLSSRadiiNV")]
    HitLssRadiiNV = 5421,

    [NativeName("SpvBuiltInClusterIDNV")]
    ClusterIdnv = 5436,

    [NativeName("SpvBuiltInCullMaskKHR")]
    CullMaskKhr = 6021,

    [NativeName("SpvBuiltInMax")]
    Max = 2147483647,
}
