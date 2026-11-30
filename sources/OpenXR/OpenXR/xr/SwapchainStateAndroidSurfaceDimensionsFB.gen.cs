// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.OpenXR;

[NativeName("XrSwapchainStateAndroidSurfaceDimensionsFB")]
[SupportedApiProfile("openxr")]
public unsafe partial struct SwapchainStateAndroidSurfaceDimensionsFB
{
    [NativeName("type")]
    [SupportedApiProfile(
        "openxr",
        ["XR_FB_swapchain_update_state_android_surface"],
        ImpliesSets = [
            "XR_FB_swapchain_update_state",
            "XR_KHR_android_surface_swapchain",
            "XR_VERSION_1_0",
        ]
    )]
    public StructureType Type = StructureType.SwapchainStateAndroidSurfaceDimensionsFB;

    [NativeName("next")]
    [SupportedApiProfile(
        "openxr",
        ["XR_FB_swapchain_update_state_android_surface"],
        ImpliesSets = [
            "XR_FB_swapchain_update_state",
            "XR_KHR_android_surface_swapchain",
            "XR_VERSION_1_0",
        ]
    )]
    public void* Next;

    [NativeName("width")]
    [SupportedApiProfile(
        "openxr",
        ["XR_FB_swapchain_update_state_android_surface"],
        ImpliesSets = [
            "XR_FB_swapchain_update_state",
            "XR_KHR_android_surface_swapchain",
            "XR_VERSION_1_0",
        ]
    )]
    public uint Width;

    [NativeName("height")]
    [SupportedApiProfile(
        "openxr",
        ["XR_FB_swapchain_update_state_android_surface"],
        ImpliesSets = [
            "XR_FB_swapchain_update_state",
            "XR_KHR_android_surface_swapchain",
            "XR_VERSION_1_0",
        ]
    )]
    public uint Height;

    [SupportedApiProfile(
        "openxr",
        ["XR_FB_swapchain_update_state_android_surface"],
        ImpliesSets = [
            "XR_FB_swapchain_update_state",
            "XR_KHR_android_surface_swapchain",
            "XR_VERSION_1_0",
        ]
    )]
    public SwapchainStateAndroidSurfaceDimensionsFB() { }
}
