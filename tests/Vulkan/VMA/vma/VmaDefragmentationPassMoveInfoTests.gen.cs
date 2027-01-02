// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.Vulkan.VMA.UnitTests;

/// <summary>Provides validation of the <see cref = "DefragmentationPassMoveInfo"/> struct.</summary>
public static unsafe partial class VmaDefragmentationPassMoveInfoTests
{
    /// <summary>Validates that the <see cref = "DefragmentationPassMoveInfo"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(
            Marshal.SizeOf<DefragmentationPassMoveInfo>(),
            Is.EqualTo(sizeof(DefragmentationPassMoveInfo))
        );
    }

    /// <summary>Validates that the <see cref = "DefragmentationPassMoveInfo"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(DefragmentationPassMoveInfo).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "DefragmentationPassMoveInfo"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(DefragmentationPassMoveInfo), Is.EqualTo(16));
        }
        else
        {
            Assert.That(sizeof(DefragmentationPassMoveInfo), Is.EqualTo(8));
        }
    }
}
