// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvStorageClass_")]
public enum VStorageClass : uint
{
    [NativeName("SpvStorageClassUniformConstant")]
    UniformConstant = 0,

    [NativeName("SpvStorageClassInput")]
    Input = 1,

    [NativeName("SpvStorageClassUniform")]
    Uniform = 2,

    [NativeName("SpvStorageClassOutput")]
    Output = 3,

    [NativeName("SpvStorageClassWorkgroup")]
    Workgroup = 4,

    [NativeName("SpvStorageClassCrossWorkgroup")]
    CrossWorkgroup = 5,

    [NativeName("SpvStorageClassPrivate")]
    Private = 6,

    [NativeName("SpvStorageClassFunction")]
    Function = 7,

    [NativeName("SpvStorageClassGeneric")]
    Generic = 8,

    [NativeName("SpvStorageClassPushConstant")]
    PushConstant = 9,

    [NativeName("SpvStorageClassAtomicCounter")]
    AtomicCounter = 10,

    [NativeName("SpvStorageClassImage")]
    Image = 11,

    [NativeName("SpvStorageClassStorageBuffer")]
    StorageBuffer = 12,

    [NativeName("SpvStorageClassTileImageEXT")]
    TileImageExt = 4172,

    [NativeName("SpvStorageClassTileAttachmentQCOM")]
    TileAttachmentQcom = 4491,

    [NativeName("SpvStorageClassNodePayloadAMDX")]
    NodePayloadAmdx = 5068,

    [NativeName("SpvStorageClassCallableDataKHR")]
    CallableDataKhr = 5328,

    [NativeName("SpvStorageClassCallableDataNV")]
    CallableDataNV = 5328,

    [NativeName("SpvStorageClassIncomingCallableDataKHR")]
    IncomingCallableDataKhr = 5329,

    [NativeName("SpvStorageClassIncomingCallableDataNV")]
    IncomingCallableDataNV = 5329,

    [NativeName("SpvStorageClassRayPayloadKHR")]
    RayPayloadKhr = 5338,

    [NativeName("SpvStorageClassRayPayloadNV")]
    RayPayloadNV = 5338,

    [NativeName("SpvStorageClassHitAttributeKHR")]
    HitAttributeKhr = 5339,

    [NativeName("SpvStorageClassHitAttributeNV")]
    HitAttributeNV = 5339,

    [NativeName("SpvStorageClassIncomingRayPayloadKHR")]
    IncomingRayPayloadKhr = 5342,

    [NativeName("SpvStorageClassIncomingRayPayloadNV")]
    IncomingRayPayloadNV = 5342,

    [NativeName("SpvStorageClassShaderRecordBufferKHR")]
    ShaderRecordBufferKhr = 5343,

    [NativeName("SpvStorageClassShaderRecordBufferNV")]
    ShaderRecordBufferNV = 5343,

    [NativeName("SpvStorageClassPhysicalStorageBuffer")]
    PhysicalStorageBuffer = 5349,

    [NativeName("SpvStorageClassPhysicalStorageBufferEXT")]
    PhysicalStorageBufferExt = 5349,

    [NativeName("SpvStorageClassHitObjectAttributeNV")]
    HitObjectAttributeNV = 5385,

    [NativeName("SpvStorageClassTaskPayloadWorkgroupEXT")]
    TaskPayloadWorkgroupExt = 5402,

    [NativeName("SpvStorageClassHitObjectAttributeEXT")]
    HitObjectAttributeExt = 5411,

    [NativeName("SpvStorageClassCodeSectionINTEL")]
    CodeSectionIntel = 5605,

    [NativeName("SpvStorageClassDeviceOnlyALTERA")]
    DeviceOnlyAltera = 5936,

    [NativeName("SpvStorageClassDeviceOnlyINTEL")]
    DeviceOnlyIntel = 5936,

    [NativeName("SpvStorageClassHostOnlyALTERA")]
    HostOnlyAltera = 5937,

    [NativeName("SpvStorageClassHostOnlyINTEL")]
    HostOnlyIntel = 5937,

    [NativeName("SpvStorageClassMax")]
    Max = 2147483647,
}
