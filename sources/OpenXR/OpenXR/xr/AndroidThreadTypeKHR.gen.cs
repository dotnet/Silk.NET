// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.OpenXR;

[NativeName("XrAndroidThreadTypeKHR")]
[SupportedApiProfile("openxr")]
public enum AndroidThreadTypeKHR : uint
{
    [NativeName("XR_ANDROID_THREAD_TYPE_APPLICATION_MAIN_KHR")]
    [SupportedApiProfile("openxr", ["XR_KHR_android_thread_settings"])]
    ApplicationMain = 1,

    [NativeName("XR_ANDROID_THREAD_TYPE_APPLICATION_WORKER_KHR")]
    [SupportedApiProfile("openxr", ["XR_KHR_android_thread_settings"])]
    ApplicationWorker = 2,

    [NativeName("XR_ANDROID_THREAD_TYPE_RENDERER_MAIN_KHR")]
    [SupportedApiProfile("openxr", ["XR_KHR_android_thread_settings"])]
    RendererMain = 3,

    [NativeName("XR_ANDROID_THREAD_TYPE_RENDERER_WORKER_KHR")]
    [SupportedApiProfile("openxr", ["XR_KHR_android_thread_settings"])]
    RendererWorker = 4,
}
