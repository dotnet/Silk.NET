// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "ReflectShaderModule"/> struct.</summary>
public static unsafe partial class SpvReflectShaderModuleTests
{
    /// <summary>Validates that the <see cref = "ReflectShaderModule"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<ReflectShaderModule>(), Is.EqualTo(sizeof(ReflectShaderModule)));
    }

    /// <summary>Validates that the <see cref = "ReflectShaderModule"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(ReflectShaderModule).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "ReflectShaderModule"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(ReflectShaderModule), Is.EqualTo(1216));
        }
        else
        {
            Assert.That(sizeof(ReflectShaderModule), Is.EqualTo(876));
        }
    }

    /// <summary>Provides validation of the <see cref = "Internal"/> struct.</summary>

    public static unsafe partial class InternalTests
    {
        /// <summary>Validates that the <see cref = "Internal"/> struct is blittable.</summary>

        [Test]
        public static void IsBlittableTest()
        {
            Assert.That(Marshal.SizeOf<Internal>(), Is.EqualTo(sizeof(Internal)));
        }

        /// <summary>Validates that the <see cref = "Internal"/> struct has the right <see cref = "LayoutKind"/>.</summary>

        [Test]
        public static void IsLayoutSequentialTest()
        {
            Assert.That(typeof(Internal).IsLayoutSequential, Is.True);
        }

        /// <summary>Validates that the <see cref = "Internal"/> struct has the correct size.</summary>

        [Test]
        public static void SizeOfTest()
        {
            if (Environment.Is64BitProcess)
            {
                Assert.That(sizeof(Internal), Is.EqualTo(48));
            }
            else
            {
                Assert.That(sizeof(Internal), Is.EqualTo(24));
            }
        }
    }
}
