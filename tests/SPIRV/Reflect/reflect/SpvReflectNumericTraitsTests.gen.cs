// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "NumericTraits"/> struct.</summary>
public static unsafe partial class SpvReflectNumericTraitsTests
{
    /// <summary>Validates that the <see cref = "NumericTraits"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<NumericTraits>(), Is.EqualTo(sizeof(NumericTraits)));
    }

    /// <summary>Validates that the <see cref = "NumericTraits"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(NumericTraits).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "NumericTraits"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        Assert.That(sizeof(NumericTraits), Is.EqualTo(24));
    }

    /// <summary>Provides validation of the <see cref = "Scalar"/> struct.</summary>

    public static unsafe partial class ScalarTests
    {
        /// <summary>Validates that the <see cref = "Scalar"/> struct is blittable.</summary>

        [Test]
        public static void IsBlittableTest()
        {
            Assert.That(Marshal.SizeOf<Scalar>(), Is.EqualTo(sizeof(Scalar)));
        }

        /// <summary>Validates that the <see cref = "Scalar"/> struct has the right <see cref = "LayoutKind"/>.</summary>

        [Test]
        public static void IsLayoutSequentialTest()
        {
            Assert.That(typeof(Scalar).IsLayoutSequential, Is.True);
        }

        /// <summary>Validates that the <see cref = "Scalar"/> struct has the correct size.</summary>

        [Test]
        public static void SizeOfTest()
        {
            Assert.That(sizeof(Scalar), Is.EqualTo(8));
        }
    }

    /// <summary>Provides validation of the <see cref = "Vector"/> struct.</summary>

    public static unsafe partial class VectorTests
    {
        /// <summary>Validates that the <see cref = "Vector"/> struct is blittable.</summary>

        [Test]
        public static void IsBlittableTest()
        {
            Assert.That(Marshal.SizeOf<Vector>(), Is.EqualTo(sizeof(Vector)));
        }

        /// <summary>Validates that the <see cref = "Vector"/> struct has the right <see cref = "LayoutKind"/>.</summary>

        [Test]
        public static void IsLayoutSequentialTest()
        {
            Assert.That(typeof(Vector).IsLayoutSequential, Is.True);
        }

        /// <summary>Validates that the <see cref = "Vector"/> struct has the correct size.</summary>

        [Test]
        public static void SizeOfTest()
        {
            Assert.That(sizeof(Vector), Is.EqualTo(4));
        }
    }

    /// <summary>Provides validation of the <see cref = "Matrix"/> struct.</summary>

    public static unsafe partial class MatrixTests
    {
        /// <summary>Validates that the <see cref = "Matrix"/> struct is blittable.</summary>

        [Test]
        public static void IsBlittableTest()
        {
            Assert.That(Marshal.SizeOf<Matrix>(), Is.EqualTo(sizeof(Matrix)));
        }

        /// <summary>Validates that the <see cref = "Matrix"/> struct has the right <see cref = "LayoutKind"/>.</summary>

        [Test]
        public static void IsLayoutSequentialTest()
        {
            Assert.That(typeof(Matrix).IsLayoutSequential, Is.True);
        }

        /// <summary>Validates that the <see cref = "Matrix"/> struct has the correct size.</summary>

        [Test]
        public static void SizeOfTest()
        {
            Assert.That(sizeof(Matrix), Is.EqualTo(12));
        }
    }
}
