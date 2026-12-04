// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "TypeDescription"/> struct.</summary>
public static unsafe partial class SpvReflectTypeDescriptionTests
{
    /// <summary>Validates that the <see cref = "TypeDescription"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<TypeDescription>(), Is.EqualTo(sizeof(TypeDescription)));
    }

    /// <summary>Validates that the <see cref = "TypeDescription"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(TypeDescription).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "TypeDescription"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(TypeDescription), Is.EqualTo(376));
        }
        else
        {
            Assert.That(sizeof(TypeDescription), Is.EqualTo(356));
        }
    }

    /// <summary>Provides validation of the <see cref = "Traits"/> struct.</summary>

    public static unsafe partial class TraitsTests
    {
        /// <summary>Validates that the <see cref = "Traits"/> struct is blittable.</summary>

        [Test]
        public static void IsBlittableTest()
        {
            Assert.That(Marshal.SizeOf<Traits>(), Is.EqualTo(sizeof(Traits)));
        }

        /// <summary>Validates that the <see cref = "Traits"/> struct has the right <see cref = "LayoutKind"/>.</summary>

        [Test]
        public static void IsLayoutSequentialTest()
        {
            Assert.That(typeof(Traits).IsLayoutSequential, Is.True);
        }

        /// <summary>Validates that the <see cref = "Traits"/> struct has the correct size.</summary>

        [Test]
        public static void SizeOfTest()
        {
            Assert.That(sizeof(Traits), Is.EqualTo(312));
        }
    }
}
