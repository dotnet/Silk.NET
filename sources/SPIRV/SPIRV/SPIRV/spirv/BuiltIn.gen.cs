// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvBuiltIn_")]
public enum BuiltIn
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
    Sample = 20,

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
    CoreIDARM = 4160,

    [NativeName("SpvBuiltInCoreCountARM")]
    CoreCountARM = 4161,

    [NativeName("SpvBuiltInCoreMaxIDARM")]
    CoreMaxIDARM = 4162,

    [NativeName("SpvBuiltInWarpIDARM")]
    WarpIDARM = 4163,

    [NativeName("SpvBuiltInWarpMaxIDARM")]
    WarpMaxIDARM = 4164,

    [NativeName("SpvBuiltInSubgroupEqMask")]
    SubgroupEq = 4416,

    [NativeName("SpvBuiltInSubgroupEqMaskKHR")]
    SubgroupEqKHR = 4416,

    [NativeName("SpvBuiltInSubgroupGeMask")]
    SubgroupGe = 4417,

    [NativeName("SpvBuiltInSubgroupGeMaskKHR")]
    SubgroupGeKHR = 4417,

    [NativeName("SpvBuiltInSubgroupGtMask")]
    SubgroupGt = 4418,

    [NativeName("SpvBuiltInSubgroupGtMaskKHR")]
    SubgroupGtKHR = 4418,

    [NativeName("SpvBuiltInSubgroupLeMask")]
    SubgroupLe = 4419,

    [NativeName("SpvBuiltInSubgroupLeMaskKHR")]
    SubgroupLeKHR = 4419,

    [NativeName("SpvBuiltInSubgroupLtMask")]
    SubgroupLt = 4420,

    [NativeName("SpvBuiltInSubgroupLtMaskKHR")]
    SubgroupLtKHR = 4420,

    [NativeName("SpvBuiltInBaseVertex")]
    BaseVertex = 4424,

    [NativeName("SpvBuiltInBaseInstance")]
    BaseInstance = 4425,

    [NativeName("SpvBuiltInDrawIndex")]
    DrawIndex = 4426,

    [NativeName("SpvBuiltInPrimitiveShadingRateKHR")]
    PrimitiveShadingRateKHR = 4432,

    [NativeName("SpvBuiltInDeviceIndex")]
    DeviceIndex = 4438,

    [NativeName("SpvBuiltInViewIndex")]
    ViewIndex = 4440,

    [NativeName("SpvBuiltInShadingRateKHR")]
    ShadingRateKHR = 4444,

    [NativeName("SpvBuiltInTileOffsetQCOM")]
    TileOffsetQCOM = 4492,

    [NativeName("SpvBuiltInTileDimensionQCOM")]
    TileDimensionQCOM = 4493,

    [NativeName("SpvBuiltInTileApronSizeQCOM")]
    TileApronSizeQCOM = 4494,

    [NativeName("SpvBuiltInBaryCoordNoPerspAMD")]
    BaryCoordNoPerspAMD = 4992,

    [NativeName("SpvBuiltInBaryCoordNoPerspCentroidAMD")]
    BaryCoordNoPerspCentroidAMD = 4993,

    [NativeName("SpvBuiltInBaryCoordNoPerspSampleAMD")]
    BaryCoordNoPerspSampleAMD = 4994,

    [NativeName("SpvBuiltInBaryCoordSmoothAMD")]
    BaryCoordSmoothAMD = 4995,

    [NativeName("SpvBuiltInBaryCoordSmoothCentroidAMD")]
    BaryCoordSmoothCentroidAMD = 4996,

    [NativeName("SpvBuiltInBaryCoordSmoothSampleAMD")]
    BaryCoordSmoothSampleAMD = 4997,

    [NativeName("SpvBuiltInBaryCoordPullModelAMD")]
    BaryCoordPullModelAMD = 4998,

    [NativeName("SpvBuiltInFragStencilRefEXT")]
    FragStencilRefEXT = 5014,

    [NativeName("SpvBuiltInRemainingRecursionLevelsAMDX")]
    RemainingRecursionLevelsAMDX = 5021,

    [NativeName("SpvBuiltInShaderIndexAMDX")]
    ShaderIndexAMDX = 5073,

    [NativeName("SpvBuiltInSamplerHeapEXT")]
    SamplerHeapEXT = 5122,

    [NativeName("SpvBuiltInResourceHeapEXT")]
    ResourceHeapEXT = 5123,

    [NativeName("SpvBuiltInHitInstanceLevelAMDX")]
    HitInstanceLevelAMDX = 5190,

    [NativeName("SpvBuiltInViewportMaskNV")]
    ViewportNV = 5253,

    [NativeName("SpvBuiltInSecondaryPositionNV")]
    SecondaryPositionNV = 5257,

    [NativeName("SpvBuiltInSecondaryViewportMaskNV")]
    SecondaryViewportNV = 5258,

    [NativeName("SpvBuiltInPositionPerViewNV")]
    PositionPerViewNV = 5261,

    [NativeName("SpvBuiltInViewportMaskPerViewNV")]
    ViewportMaskPerViewNV = 5262,

    [NativeName("SpvBuiltInFullyCoveredEXT")]
    FullyCoveredEXT = 5264,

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
    BaryCoordKHR = 5286,

    [NativeName("SpvBuiltInBaryCoordNV")]
    BaryCoordNV = 5286,

    [NativeName("SpvBuiltInBaryCoordNoPerspKHR")]
    BaryCoordNoPerspKHR = 5287,

    [NativeName("SpvBuiltInBaryCoordNoPerspNV")]
    BaryCoordNoPerspNV = 5287,

    [NativeName("SpvBuiltInFragSizeEXT")]
    FragSizeEXT = 5292,

    [NativeName("SpvBuiltInFragmentSizeNV")]
    FragmentSizeNV = 5292,

    [NativeName("SpvBuiltInFragInvocationCountEXT")]
    FragInvocationCountEXT = 5293,

    [NativeName("SpvBuiltInInvocationsPerPixelNV")]
    InvocationsPerPixelNV = 5293,

    [NativeName("SpvBuiltInPrimitivePointIndicesEXT")]
    PrimitivePointIndicesEXT = 5294,

    [NativeName("SpvBuiltInPrimitiveLineIndicesEXT")]
    PrimitiveLineIndicesEXT = 5295,

    [NativeName("SpvBuiltInPrimitiveTriangleIndicesEXT")]
    PrimitiveTriangleIndicesEXT = 5296,

    [NativeName("SpvBuiltInCullPrimitiveEXT")]
    CullPrimitiveEXT = 5299,

    [NativeName("SpvBuiltInLaunchIdKHR")]
    LaunchIdKHR = 5319,

    [NativeName("SpvBuiltInLaunchIdNV")]
    LaunchIdNV = 5319,

    [NativeName("SpvBuiltInLaunchSizeKHR")]
    LaunchSizeKHR = 5320,

    [NativeName("SpvBuiltInLaunchSizeNV")]
    LaunchSizeNV = 5320,

    [NativeName("SpvBuiltInWorldRayOriginKHR")]
    WorldRayOriginKHR = 5321,

    [NativeName("SpvBuiltInWorldRayOriginNV")]
    WorldRayOriginNV = 5321,

    [NativeName("SpvBuiltInWorldRayDirectionKHR")]
    WorldRayDirectionKHR = 5322,

    [NativeName("SpvBuiltInWorldRayDirectionNV")]
    WorldRayDirectionNV = 5322,

    [NativeName("SpvBuiltInObjectRayOriginKHR")]
    ObjectRayOriginKHR = 5323,

    [NativeName("SpvBuiltInObjectRayOriginNV")]
    ObjectRayOriginNV = 5323,

    [NativeName("SpvBuiltInObjectRayDirectionKHR")]
    ObjectRayDirectionKHR = 5324,

    [NativeName("SpvBuiltInObjectRayDirectionNV")]
    ObjectRayDirectionNV = 5324,

    [NativeName("SpvBuiltInRayTminKHR")]
    RayTminKHR = 5325,

    [NativeName("SpvBuiltInRayTminNV")]
    RayTminNV = 5325,

    [NativeName("SpvBuiltInRayTmaxKHR")]
    RayTmaxKHR = 5326,

    [NativeName("SpvBuiltInRayTmaxNV")]
    RayTmaxNV = 5326,

    [NativeName("SpvBuiltInInstanceCustomIndexKHR")]
    InstanceCustomIndexKHR = 5327,

    [NativeName("SpvBuiltInInstanceCustomIndexNV")]
    InstanceCustomIndexNV = 5327,

    [NativeName("SpvBuiltInObjectToWorldKHR")]
    ObjectToWorldKHR = 5330,

    [NativeName("SpvBuiltInObjectToWorldNV")]
    ObjectToWorldNV = 5330,

    [NativeName("SpvBuiltInWorldToObjectKHR")]
    WorldToObjectKHR = 5331,

    [NativeName("SpvBuiltInWorldToObjectNV")]
    WorldToObjectNV = 5331,

    [NativeName("SpvBuiltInHitTNV")]
    HitTNV = 5332,

    [NativeName("SpvBuiltInHitKindKHR")]
    HitKindKHR = 5333,

    [NativeName("SpvBuiltInHitKindNV")]
    HitKindNV = 5333,

    [NativeName("SpvBuiltInCurrentRayTimeNV")]
    CurrentRayTimeNV = 5334,

    [NativeName("SpvBuiltInHitTriangleVertexPositionsKHR")]
    HitTriangleVertexPositionsKHR = 5335,

    [NativeName("SpvBuiltInHitMicroTriangleVertexPositionsNV")]
    HitMicroTriangleVertexPositionsNV = 5337,

    [NativeName("SpvBuiltInHitMicroTriangleVertexBarycentricsNV")]
    HitMicroTriangleVertexBarycentricsNV = 5344,

    [NativeName("SpvBuiltInIncomingRayFlagsKHR")]
    IncomingRayFlagsKHR = 5351,

    [NativeName("SpvBuiltInIncomingRayFlagsNV")]
    IncomingRayFlagsNV = 5351,

    [NativeName("SpvBuiltInRayGeometryIndexKHR")]
    RayGeometryIndexKHR = 5352,

    [NativeName("SpvBuiltInHitIsSphereNV")]
    HitIsSphereNV = 5359,

    [NativeName("SpvBuiltInHitIsLSSNV")]
    HitIsLssNV = 5360,

    [NativeName("SpvBuiltInHitSpherePositionNV")]
    HitSpherePositionNV = 5361,

    [NativeName("SpvBuiltInWarpsPerSMNV")]
    WarpsPerSMNV = 5374,

    [NativeName("SpvBuiltInSMCountNV")]
    SMCountNV = 5375,

    [NativeName("SpvBuiltInWarpIDNV")]
    WarpIDNV = 5376,

    [NativeName("SpvBuiltInSMIDNV")]
    SmidNV = 5377,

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
    ClusterIDNV = 5436,

    [NativeName("SpvBuiltInCullMaskKHR")]
    CullKHR = 6021,

    [NativeName("SpvBuiltInDeviceBarrierExecutionValidINTEL")]
    DeviceBarrierExecutionValidINTEL = 6186,

    [NativeName("SpvBuiltInDeviceBarrierValidINTEL")]
    DeviceBarrierValidINTEL = 6186,
}
