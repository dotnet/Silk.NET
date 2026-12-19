// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvStorageClass_")]
public enum StorageClass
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
    TileImageEXT = 4172,

    [NativeName("SpvStorageClassTileAttachmentQCOM")]
    TileAttachmentQCOM = 4491,

    [NativeName("SpvStorageClassNodePayloadAMDX")]
    NodePayloadAMDX = 5068,

    [NativeName("SpvStorageClassCallableDataKHR")]
    CallableDataKHR = 5328,

    [NativeName("SpvStorageClassCallableDataNV")]
    CallableDataNV = 5328,

    [NativeName("SpvStorageClassIncomingCallableDataKHR")]
    IncomingCallableDataKHR = 5329,

    [NativeName("SpvStorageClassIncomingCallableDataNV")]
    IncomingCallableDataNV = 5329,

    [NativeName("SpvStorageClassRayPayloadKHR")]
    RayPayloadKHR = 5338,

    [NativeName("SpvStorageClassRayPayloadNV")]
    RayPayloadNV = 5338,

    [NativeName("SpvStorageClassHitAttributeKHR")]
    HitAttributeKHR = 5339,

    [NativeName("SpvStorageClassHitAttributeNV")]
    HitAttributeNV = 5339,

    [NativeName("SpvStorageClassIncomingRayPayloadKHR")]
    IncomingRayPayloadKHR = 5342,

    [NativeName("SpvStorageClassIncomingRayPayloadNV")]
    IncomingRayPayloadNV = 5342,

    [NativeName("SpvStorageClassShaderRecordBufferKHR")]
    ShaderRecordBufferKHR = 5343,

    [NativeName("SpvStorageClassShaderRecordBufferNV")]
    ShaderRecordBufferNV = 5343,

    [NativeName("SpvStorageClassPhysicalStorageBuffer")]
    PhysicalStorageBuffer = 5349,

    [NativeName("SpvStorageClassPhysicalStorageBufferEXT")]
    PhysicalStorageBufferEXT = 5349,

    [NativeName("SpvStorageClassHitObjectAttributeNV")]
    HitObjectAttributeNV = 5385,

    [NativeName("SpvStorageClassTaskPayloadWorkgroupEXT")]
    TaskPayloadWorkgroupEXT = 5402,

    [NativeName("SpvStorageClassHitObjectAttributeEXT")]
    HitObjectAttributeEXT = 5411,

    [NativeName("SpvStorageClassCodeSectionINTEL")]
    CodeSectionINTEL = 5605,

    [NativeName("SpvStorageClassDeviceOnlyALTERA")]
    DeviceOnlyALTERA = 5936,

    [NativeName("SpvStorageClassDeviceOnlyINTEL")]
    DeviceOnlyINTEL = 5936,

    [NativeName("SpvStorageClassHostOnlyALTERA")]
    HostOnlyALTERA = 5937,

    [NativeName("SpvStorageClassHostOnlyINTEL")]
    HostOnlyINTEL = 5937,
}
