// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.OpenXR;

[NativeName("XrAnchorSharingTokenANDROID")]
[SupportedApiProfile("openxr")]
public unsafe partial struct AnchorSharingTokenANDROID
{
    [NativeName("type")]
    [SupportedApiProfile("openxr", ["XR_ANDROID_anchor_sharing_export"])]
    public StructureType Type = StructureType.AnchorSharingTokenANDROID;

    [NativeName("next")]
    [SupportedApiProfile("openxr", ["XR_ANDROID_anchor_sharing_export"])]
    public void* Next;

    [NativeName("token")]
    [SupportedApiProfile("openxr", ["XR_ANDROID_anchor_sharing_export"])]
    public AIBinderHandle Token;

    [SupportedApiProfile("openxr", ["XR_ANDROID_anchor_sharing_export"])]
    public AnchorSharingTokenANDROID() { }
}
