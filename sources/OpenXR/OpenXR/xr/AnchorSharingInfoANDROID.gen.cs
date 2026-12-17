// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.OpenXR;

[NativeName("XrAnchorSharingInfoANDROID")]
[SupportedApiProfile("openxr")]
public unsafe partial struct AnchorSharingInfoANDROID
{
    [NativeName("type")]
    [SupportedApiProfile("openxr", ["XR_ANDROID_anchor_sharing_export"])]
    public StructureType Type = StructureType.AnchorSharingInfoANDROID;

    [NativeName("next")]
    [SupportedApiProfile("openxr", ["XR_ANDROID_anchor_sharing_export"])]
    public void* Next;

    [NativeName("anchor")]
    [SupportedApiProfile("openxr", ["XR_ANDROID_anchor_sharing_export"])]
    public SpaceHandle Anchor;

    [SupportedApiProfile("openxr", ["XR_ANDROID_anchor_sharing_export"])]
    public AnchorSharingInfoANDROID() { }
}
