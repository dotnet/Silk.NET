// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.OpenXR;

[NativeName("XrLoaderInitInfoAndroidKHR")]
[SupportedApiProfile("openxr")]
public unsafe partial struct LoaderInitInfoAndroidKHR
{
    [NativeName("type")]
    [SupportedApiProfile(
        "openxr",
        ["XR_KHR_loader_init_android"],
        ImpliesSets = ["XR_KHR_loader_init", "XR_VERSION_1_0"]
    )]
    public StructureType Type = StructureType.LoaderInitInfoAndroidKHR;

    [NativeName("next")]
    [SupportedApiProfile(
        "openxr",
        ["XR_KHR_loader_init_android"],
        ImpliesSets = ["XR_KHR_loader_init", "XR_VERSION_1_0"]
    )]
    public void* Next;

    [NativeName("applicationVM")]
    [SupportedApiProfile(
        "openxr",
        ["XR_KHR_loader_init_android"],
        ImpliesSets = ["XR_KHR_loader_init", "XR_VERSION_1_0"]
    )]
    public void* ApplicationVM;

    [NativeName("applicationContext")]
    [SupportedApiProfile(
        "openxr",
        ["XR_KHR_loader_init_android"],
        ImpliesSets = ["XR_KHR_loader_init", "XR_VERSION_1_0"]
    )]
    public void* ApplicationContext;

    [SupportedApiProfile(
        "openxr",
        ["XR_KHR_loader_init_android"],
        ImpliesSets = ["XR_KHR_loader_init", "XR_VERSION_1_0"]
    )]
    public LoaderInitInfoAndroidKHR() { }
}
