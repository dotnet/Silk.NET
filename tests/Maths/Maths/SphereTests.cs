// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Xunit;

namespace Silk.NET.Maths.Tests
{
    public class SphereTests
    {
        // Tests whether two intersecting spheres that do not contain each other
        // are considered intersecting
        // |r1 - r2| < distance < r1 + r2
        [Fact]
        public void SpheresIntersectFromOutside()
        {
            var sphere1 = new Sphere<float>(Vector3D<float>.Zero, 1);
            var sphere2 = new Sphere<float>(new Vector3D<float>(1.5f, 0, 0f), 1);

            Assert.True(sphere1.Intersects(sphere2));
            Assert.True(sphere2.Intersects(sphere1));
        }

        // Tests whether two spheres (of which one contains the other)
        // intersect each other
        // distance <= |r1 - r2|
        [Fact]
        public void SpheresIntersectFromInside()
        {
            var sphere1 = new Sphere<float>(Vector3D<float>.Zero, 3);
            var sphere2 = new Sphere<float>(new Vector3D<float>(1f, 0, 0), 1);

            Assert.True(sphere1.Intersects(sphere2));
            Assert.True(sphere2.Intersects(sphere1));
        }

        // Tests whether two tangent spheres are considered intersecting
        // distance = r1 + r2
        [Fact]
        public void SpheresIntersectOnEdge()
        {
            var sphere1 = new Sphere<float>(Vector3D<float>.Zero, 3);
            var sphere2 = new Sphere<float>(new Vector3D<float>(2f, 3f, 6f), 4);

            Assert.True(sphere1.Intersects(sphere2));
            Assert.True(sphere2.Intersects(sphere1));
        }

        // Tests whether two disjoint spheres do not intersect
        // distance > r1 + r2
        [Fact]
        public void SpheresNotIntersecting()
        {
            var sphere1 = new Sphere<float>(Vector3D<float>.Zero, 1);
            var sphere2 = new Sphere<float>(new Vector3D<float>(3f, 0, 0f), 1);

            Assert.False(sphere1.Intersects(sphere2));
            Assert.False(sphere2.Intersects(sphere1));
        }
    }
}
