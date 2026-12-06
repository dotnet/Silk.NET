// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.OpenXR;

[NativeName("XrAndroidSurfaceSwapchainCreateInfoFB")]
[SupportedApiProfile("openxr")]
public unsafe partial struct AndroidSurfaceSwapchainCreateInfoFB
{
    [NativeName("type")]
    [SupportedApiProfile(
        "openxr",
        ["XR_FB_android_surface_swapchain_create"],
        ImpliesSets = ["XR_KHR_android_surface_swapchain", "XR_VERSION_1_0"]
    )]
    public StructureType Type = StructureType.AndroidSurfaceSwapchainCreateInfoFB;

    [NativeName("next")]
    [SupportedApiProfile(
        "openxr",
        ["XR_FB_android_surface_swapchain_create"],
        ImpliesSets = ["XR_KHR_android_surface_swapchain", "XR_VERSION_1_0"]
    )]
    public void* Next;

    [NativeName("createFlags")]
    [SupportedApiProfile(
        "openxr",
        ["XR_FB_android_surface_swapchain_create"],
        ImpliesSets = ["XR_KHR_android_surface_swapchain", "XR_VERSION_1_0"]
    )]
    public AndroidSurfaceSwapchainFlagsFB CreateFlags;

    [SupportedApiProfile(
        "openxr",
        ["XR_FB_android_surface_swapchain_create"],
        ImpliesSets = ["XR_KHR_android_surface_swapchain", "XR_VERSION_1_0"]
    )]
    public AndroidSurfaceSwapchainCreateInfoFB() { }
}
