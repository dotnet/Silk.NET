// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "EntryPoint"/> struct.</summary>
public static unsafe partial class SpvReflectEntryPointTests
{
    /// <summary>Validates that the <see cref = "EntryPoint"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<EntryPoint>(), Is.EqualTo(sizeof(EntryPoint)));
    }

    /// <summary>Validates that the <see cref = "EntryPoint"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(EntryPoint).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "EntryPoint"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(EntryPoint), Is.EqualTo(152));
        }
        else
        {
            Assert.That(sizeof(EntryPoint), Is.EqualTo(92));
        }
    }

    /// <summary>Provides validation of the <see cref = "LocalSize"/> struct.</summary>

    public static unsafe partial class LocalSizeTests
    {
        /// <summary>Validates that the <see cref = "LocalSize"/> struct is blittable.</summary>

        [Test]
        public static void IsBlittableTest()
        {
            Assert.That(Marshal.SizeOf<LocalSize>(), Is.EqualTo(sizeof(LocalSize)));
        }

        /// <summary>Validates that the <see cref = "LocalSize"/> struct has the right <see cref = "LayoutKind"/>.</summary>

        [Test]
        public static void IsLayoutSequentialTest()
        {
            Assert.That(typeof(LocalSize).IsLayoutSequential, Is.True);
        }

        /// <summary>Validates that the <see cref = "LocalSize"/> struct has the correct size.</summary>

        [Test]
        public static void SizeOfTest()
        {
            Assert.That(sizeof(LocalSize), Is.EqualTo(12));
        }
    }
}
