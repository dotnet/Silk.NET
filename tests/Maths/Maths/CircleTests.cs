// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Xunit;

namespace Silk.NET.Maths.Tests
{
    public class CircleTests
    {
        // Tests whether two intersecting circles that do not contain each other
        // are considered intersecting
        // |r1 - r2| < distance < r1 + r2
        [Fact]
        public void CirclesIntersectFromOutside()
        {
            var circle1 = new Circle<float>(Vector2D<float>.Zero, 1);
            var circle2 = new Circle<float>(new Vector2D<float>(1.5f, 0), 1);

            Assert.True(circle1.Intersects(circle2));
            Assert.True(circle2.Intersects(circle1));
        }

        // Tests whether two circles (of which one contains the other)
        // intersect each other
        // distance <= |r1 - r2|
        [Fact]
        public void CirclesIntersectFromInside()
        {
            var circle1 = new Circle<float>(Vector2D<float>.Zero, 3);
            var circle2 = new Circle<float>(new Vector2D<float>(1f, 0), 1);

            Assert.True(circle1.Intersects(circle2));
            Assert.True(circle2.Intersects(circle1));
        }

        // Tests whether two tangent circles are considered intersecting
        // distance = r1 + r2
        [Fact]
        public void CirclesIntersectOnEdge()
        {
            var circle1 = new Circle<float>(Vector2D<float>.Zero, 2);
            var circle2 = new Circle<float>(new Vector2D<float>(3f, 4f), 3);

            Assert.True(circle1.Intersects(circle2));
            Assert.True(circle2.Intersects(circle1));
        }

        // Tests whether two disjoint circles do not intersect
        // distance > r1 + r2
        [Fact]
        public void CirclesNotIntersecting()
        {
            var circle1 = new Circle<float>(Vector2D<float>.Zero, 1);
            var circle2 = new Circle<float>(new Vector2D<float>(3f, 0), 1);

            Assert.False(circle1.Intersects(circle2));
            Assert.False(circle2.Intersects(circle1));
        }
    }
}
