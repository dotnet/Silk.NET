// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VmaVulkanFunctions_vkCmdCopyBuffer")]
public unsafe delegate void VulkanFunctionsVkCmdCopyBufferDelegate(
    Silk.NET.Vulkan.CommandBufferHandle arg0,
    Silk.NET.Vulkan.BufferHandle arg1,
    Silk.NET.Vulkan.BufferHandle arg2,
    uint arg3,
    Silk.NET.Vulkan.BufferCopy* arg4
);
