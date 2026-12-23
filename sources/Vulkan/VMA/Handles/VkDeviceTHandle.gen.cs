// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Vulkan.VMA;

[NativeName("VkDevice_T")]
public readonly unsafe partial struct VkDeviceTHandle : IEquatable<VkDeviceTHandle>
{
    public readonly void* Handle;

    public VkDeviceTHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(VkDeviceTHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is VkDeviceTHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(VkDeviceTHandle left, VkDeviceTHandle right) =>
        left.Equals(right);

    public static bool operator !=(VkDeviceTHandle left, VkDeviceTHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(VkDeviceTHandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(VkDeviceTHandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator VkDeviceTHandle(NullPtr _) => default;
}
