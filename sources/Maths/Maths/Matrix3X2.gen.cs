// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Maths
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Numerics;
    using System.Runtime.CompilerServices;
    using System.Runtime.Serialization;

    /// <summary>A structure encapsulating a 3x2 matrix.</summary>
    [Serializable]
    [DataContract]
    public partial struct Matrix3X2<T> : IEquatable<Matrix3X2<T>>
        where T : INumberBase<T>
    {
        /// <summary>The 1st row of the matrix represented as a vector.</summary>
        [IgnoreDataMember]
        public Vector2D<T> Row1;

        /// <summary>The 2nd row of the matrix represented as a vector.</summary>
        [IgnoreDataMember]
        public Vector2D<T> Row2;

        /// <summary>The 3rd row of the matrix represented as a vector.</summary>
        [IgnoreDataMember]
        public Vector2D<T> Row3;

        /// <summary>The 1st column of the matrix represented as a vector.</summary>
        [IgnoreDataMember]
        public Vector3D<T> Column1 => new(Row1.X, Row2.X, Row3.X);

        /// <summary>The 2nd column of the matrix represented as a vector.</summary>
        [IgnoreDataMember]
        public Vector3D<T> Column2 => new(Row1.Y, Row2.Y, Row3.Y);

        /// <summary>Gets the element in the 1st row and 1st column of the matrix.</summary>
        [DataMember]
        [UnscopedRef]
        public ref T M11 => ref Row1.X;

        /// <summary>Gets the element in the 1st row and 2nd column of the matrix.</summary>
        [DataMember]
        [UnscopedRef]
        public ref T M12 => ref Row1.Y;

        /// <summary>Gets the element in the 2nd row and 1st column of the matrix.</summary>
        [DataMember]
        [UnscopedRef]
        public ref T M21 => ref Row2.X;

        /// <summary>Gets the element in the 2nd row and 2nd column of the matrix.</summary>
        [DataMember]
        [UnscopedRef]
        public ref T M22 => ref Row2.Y;

        /// <summary>Gets the element in the 3rd row and 1st column of the matrix.</summary>
        [DataMember]
        [UnscopedRef]
        public ref T M31 => ref Row3.X;

        /// <summary>Gets the element in the 3rd row and 2nd column of the matrix.</summary>
        [DataMember]
        [UnscopedRef]
        public ref T M32 => ref Row3.Y;

        /// <summary>
        /// Indexer for the rows of this matrix.
        /// </summary>
        /// <param name="row">The row to select. Zero based.</param>
        [UnscopedRef]
        public ref Vector2D<T> this[int row]
        {
            get
            {
                switch (row)
                {
                    case 0:
                        return ref Row1;
                    case 1:
                        return ref Row2;
                    case 2:
                        return ref Row3;
                }

                ThrowHelpers.IndexOutOfRangeException();
                return ref Row1; // Unreachable, but required to satisfy the compiler.
            }
        }

        /// <summary>
        /// Indexer for the values in this matrix.
        /// </summary>
        /// <param name="row">The row to select. Zero based.</param>
        /// <param name="column">The column to select. Zero based.</param>
        [UnscopedRef]
        public ref T this[int row, int column] => ref this[row][column];

        /// <summary>Constructs a <see cref="Matrix3X2{T}"/> from the given rows.</summary>
        public Matrix3X2(Vector2D<T> row1, Vector2D<T> row2, Vector2D<T> row3) =>
            (Row1, Row2, Row3) = (row1, row2, row3);

        /// <summary>Constructs a <see cref="Matrix3X2{T}"/> from the given components.</summary>
        public Matrix3X2(T m11, T m12, T m21, T m22, T m31, T m32)
        {
            Row1 = new(m11, m12);
            Row2 = new(m21, m22);
            Row3 = new(m31, m32);
        }

        /// <inheritdoc/>
        public override string ToString() =>
            string.Format(
                "{{ {{M11:{0} M12:{1}}} {{M21:{2} M22:{3}}} {{M31:{4} M32:{5}}} }}",
                Row1.X,
                Row1.Y,
                Row2.X,
                Row2.Y,
                Row3.X,
                Row3.Y
            );

        /// <inheridoc/>
        public override bool Equals(object? obj) => obj is Matrix3X2<T> other && Equals(other);

        /// <inheridoc/>
        public bool Equals(Matrix3X2<T> other) =>
            Row1.Equals(other.Row1) && Row2.Equals(other.Row2) && Row3.Equals(other.Row3);

        /// <inheridoc/>
        public override int GetHashCode() => HashCode.Combine(Row1, Row2, Row3);

        /// <summary>Converts the components of this matrix to another type.</summary>
        public static Matrix3X2<T> CreateChecked<TOther>(Matrix3X2<TOther> other)
            where TOther : INumberBase<TOther> =>
            new(
                Vector2D<T>.CreateChecked(other.Row1),
                Vector2D<T>.CreateChecked(other.Row2),
                Vector2D<T>.CreateChecked(other.Row3)
            );

        /// <summary>Converts the components of this matrix to another type.</summary>
        public static Matrix3X2<T> CreateSaturating<TOther>(Matrix3X2<TOther> other)
            where TOther : INumberBase<TOther> =>
            new(
                Vector2D<T>.CreateSaturating(other.Row1),
                Vector2D<T>.CreateSaturating(other.Row2),
                Vector2D<T>.CreateSaturating(other.Row3)
            );

        /// <summary>Converts the components of this matrix to another type.</summary>
        public static Matrix3X2<T> CreateTruncating<TOther>(Matrix3X2<TOther> other)
            where TOther : INumberBase<TOther> =>
            new(
                Vector2D<T>.CreateTruncating(other.Row1),
                Vector2D<T>.CreateTruncating(other.Row2),
                Vector2D<T>.CreateTruncating(other.Row3)
            );

        /// <summary>Converts the components of this matrix to another type.</summary>
        [Obsolete("Use AsChecked, AsSaturating, or AsTruncating instead.", error: false)]
        public Matrix3X2<TOther> As<TOther>()
            where TOther : INumberBase<TOther> =>
            new(Row1.As<TOther>(), Row2.As<TOther>(), Row3.As<TOther>());

        /// <summary>Converts the components of this matrix to another type.</summary>
        public Matrix3X2<TOther> AsChecked<TOther>()
            where TOther : INumberBase<TOther> => Matrix3X2<TOther>.CreateChecked(this);

        /// <summary>Converts the components of this matrix to another type.</summary>
        public Matrix3X2<TOther> AsSaturating<TOther>()
            where TOther : INumberBase<TOther> => Matrix3X2<TOther>.CreateSaturating(this);

        /// <summary>Converts the components of this matrix to another type.</summary>
        public Matrix3X2<TOther> AsTruncating<TOther>()
            where TOther : INumberBase<TOther> => Matrix3X2<TOther>.CreateTruncating(this);

        /// <summary>Computes the transpose of the matrix.</summary>
        public Matrix2X3<T> Transpose() => new(Column1, Column2);

        /// <summary>Returns a boolean indicating whether the given two matrices are equal.</summary>
        /// <param name="left">The first matrix to compare.</param>
        /// <param name="right">The second matrix to compare.</param>
        /// <returns><c>true</c> if the given matrices are equal; <c>false</c> otherwise.</returns>
        public static bool operator ==(Matrix3X2<T> left, Matrix3X2<T> right)
        {
            if (typeof(T) == typeof(float))
                return Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(left)
                    == Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(right);
            return left.Row1 == right.Row1 && left.Row2 == right.Row2 && left.Row3 == right.Row3;
        }

        /// <summary>Returns a boolean indicating whether the given two matrices are not equal.</summary>
        /// <param name="left">The first matrix to compare.</param>
        /// <param name="right">The second matrix to compare.</param>
        /// <returns><c>true</c> if the given matrices are not equal; <c>false</c> otherwise.</returns>
        public static bool operator !=(Matrix3X2<T> left, Matrix3X2<T> right)
        {
            if (typeof(T) == typeof(float))
                return Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(left)
                    != Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(right);
            return left.Row1 != right.Row1 || left.Row2 != right.Row2 || left.Row3 != right.Row3;
        }

        /// <summary>Adds two matrices together.</summary>
        /// <param name="left">The first source matrix.</param>
        /// <param name="right">The second source matrix.</param>
        /// <returns>The result of the addition.</returns>
        public static Matrix3X2<T> operator +(Matrix3X2<T> left, Matrix3X2<T> right)
        {
            if (typeof(T) == typeof(float))
                return Unsafe.BitCast<Matrix3x2, Matrix3X2<T>>(
                    Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(left)
                        + Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(right)
                );
            return new(left.Row1 + right.Row1, left.Row2 + right.Row2, left.Row3 + right.Row3);
        }

        /// <summary>Subtracts the second matrix from the first.</summary>
        /// <param name="left">The first source matrix.</param>
        /// <param name="right">The second source matrix.</param>
        /// <returns>The result of the subtraction.</returns>
        public static Matrix3X2<T> operator -(Matrix3X2<T> left, Matrix3X2<T> right)
        {
            if (typeof(T) == typeof(float))
                return Unsafe.BitCast<Matrix3x2, Matrix3X2<T>>(
                    Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(left)
                        - Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(right)
                );
            return new(left.Row1 - right.Row1, left.Row2 - right.Row2, left.Row3 - right.Row3);
        }

        /// <summary>Returns a new matrix with the negated elements of the given matrix.</summary>
        /// <param name="value">The source matrix.</param>
        /// <returns>The negated matrix.</returns>
        public static Matrix3X2<T> operator -(Matrix3X2<T> value)
        {
            if (typeof(T) == typeof(float))
                return Unsafe.BitCast<Matrix3x2, Matrix3X2<T>>(
                    -Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(value)
                );
            return new(-value.Row1, -value.Row2, -value.Row3);
        }

        /// <summary>Multiplies a matrix by a scalar value.</summary>
        /// <param name="left">The scaling factor.</param>
        /// <param name="right">The source matrix.</param>
        /// <returns>The scaled matrix.</returns>
        public static Matrix3X2<T> operator *(T left, Matrix3X2<T> right)
        {
            if (typeof(T) == typeof(float))
                return Unsafe.BitCast<Matrix3x2, Matrix3X2<T>>(
                    Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(right) * Unsafe.BitCast<T, float>(left)
                );
            return new(left * right.Row1, left * right.Row2, left * right.Row3);
        }

        /// <summary>Multiplies a matrix by a scalar value.</summary>
        /// <param name="left">The source matrix.</param>
        /// <param name="right">The scaling factor.</param>
        /// <returns>The scaled matrix.</returns>
        public static Matrix3X2<T> operator *(Matrix3X2<T> left, T right)
        {
            if (typeof(T) == typeof(float))
                return Unsafe.BitCast<Matrix3x2, Matrix3X2<T>>(
                    Unsafe.BitCast<Matrix3X2<T>, Matrix3x2>(left) * Unsafe.BitCast<T, float>(right)
                );
            return new(left.Row1 * right, left.Row2 * right, left.Row3 * right);
        }

        /// <summary>Multiplies a matrix by another matrix.</summary>
        /// <param name="rowVector">The first source matrix, expressed as a row vector.</param>
        /// <param name="matrix">The second source matrix.</param>
        /// <returns>The result of the multiplication as a column vector.</returns>
        public static Vector2D<T> operator *(Vector3D<T> rowVector, Matrix3X2<T> matrix) =>
            rowVector.X * matrix.Row1 + rowVector.Y * matrix.Row2 + rowVector.Z * matrix.Row3;

        /// <summary>Multiplies a matrix by another matrix.</summary>
        /// <param name="matrix">The first source matrix.</param>
        /// <param name="columnVector">The second source matrix, expressed as a column vector.</param>
        /// <returns>The result of the multiplication as a row vector.</returns>
        public static Vector3D<T> operator *(Matrix3X2<T> matrix, Vector2D<T> columnVector) =>
            matrix.Column1 * columnVector.X + matrix.Column2 * columnVector.Y;

        /// <summary>Multiplies a matrix by another matrix.</summary>
        /// <param name="left">The first source matrix.</param>
        /// <param name="right">The second source matrix.</param>
        /// <returns>The result of the multiplication.</returns>
        public static Matrix3X2<T> operator *(Matrix3X2<T> left, Matrix2X2<T> right) =>
            new(
                left.M11 * right.Row1 + left.M12 * right.Row2,
                left.M21 * right.Row1 + left.M22 * right.Row2,
                left.M31 * right.Row1 + left.M32 * right.Row2
            );

        /// <summary>Multiplies a matrix by another matrix.</summary>
        /// <param name="left">The first source matrix.</param>
        /// <param name="right">The second source matrix.</param>
        /// <returns>The result of the multiplication.</returns>
        public static Matrix3X3<T> operator *(Matrix3X2<T> left, Matrix2X3<T> right) =>
            new(
                left.M11 * right.Row1 + left.M12 * right.Row2,
                left.M21 * right.Row1 + left.M22 * right.Row2,
                left.M31 * right.Row1 + left.M32 * right.Row2
            );

        /// <summary>Converts a <see cref="Matrix3x2"/> to a <see cref="Matrix3X2{T}"/>.</summary>
        public static explicit operator Matrix3X2<T>(Matrix3x2 from) =>
            new(
                T.CreateTruncating(from.M11),
                T.CreateTruncating(from.M12),
                T.CreateTruncating(from.M21),
                T.CreateTruncating(from.M22),
                T.CreateTruncating(from.M31),
                T.CreateTruncating(from.M32)
            );

        /// <summary>Converts a <see cref="Matrix3x2"/> to a <see cref="Matrix3X2{T}"/>.</summary>
        public static explicit operator checked Matrix3X2<T>(Matrix3x2 from) =>
            new(
                T.CreateChecked(from.M11),
                T.CreateChecked(from.M12),
                T.CreateChecked(from.M21),
                T.CreateChecked(from.M22),
                T.CreateChecked(from.M31),
                T.CreateChecked(from.M32)
            );

        /// <summary>Converts a <see cref="Matrix3X2{T}"/> to <see cref="Matrix3x2"/>.</summary>
        public static explicit operator Matrix3x2(Matrix3X2<T> from) =>
            new(
                float.CreateTruncating(from.M11),
                float.CreateTruncating(from.M12),
                float.CreateTruncating(from.M21),
                float.CreateTruncating(from.M22),
                float.CreateTruncating(from.M31),
                float.CreateTruncating(from.M32)
            );

        /// <summary>Converts a <see cref="Matrix3X2{T}"/> to <see cref="Matrix3x2"/>.</summary>
        public static explicit operator checked Matrix3x2(Matrix3X2<T> from) =>
            new(
                float.CreateChecked(from.M11),
                float.CreateChecked(from.M12),
                float.CreateChecked(from.M21),
                float.CreateChecked(from.M22),
                float.CreateChecked(from.M31),
                float.CreateChecked(from.M32)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="Half"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="Half"/> matrix.</returns>
        public static explicit operator Matrix3X2<Half>(Matrix3X2<T> from) =>
            new(
                Vector2D<Half>.CreateTruncating(from.Row1),
                Vector2D<Half>.CreateTruncating(from.Row2),
                Vector2D<Half>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="Half"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="Half"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<Half>(Matrix3X2<T> from) =>
            new(
                Vector2D<Half>.CreateChecked(from.Row1),
                Vector2D<Half>.CreateChecked(from.Row2),
                Vector2D<Half>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="float"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="float"/> matrix.</returns>
        public static explicit operator Matrix3X2<float>(Matrix3X2<T> from) =>
            new(
                Vector2D<float>.CreateTruncating(from.Row1),
                Vector2D<float>.CreateTruncating(from.Row2),
                Vector2D<float>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="float"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="float"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<float>(Matrix3X2<T> from) =>
            new(
                Vector2D<float>.CreateChecked(from.Row1),
                Vector2D<float>.CreateChecked(from.Row2),
                Vector2D<float>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="double"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="double"/> matrix.</returns>
        public static explicit operator Matrix3X2<double>(Matrix3X2<T> from) =>
            new(
                Vector2D<double>.CreateTruncating(from.Row1),
                Vector2D<double>.CreateTruncating(from.Row2),
                Vector2D<double>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="double"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="double"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<double>(Matrix3X2<T> from) =>
            new(
                Vector2D<double>.CreateChecked(from.Row1),
                Vector2D<double>.CreateChecked(from.Row2),
                Vector2D<double>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="decimal"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="decimal"/> matrix.</returns>
        public static explicit operator Matrix3X2<decimal>(Matrix3X2<T> from) =>
            new(
                Vector2D<decimal>.CreateTruncating(from.Row1),
                Vector2D<decimal>.CreateTruncating(from.Row2),
                Vector2D<decimal>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="decimal"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="decimal"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<decimal>(Matrix3X2<T> from) =>
            new(
                Vector2D<decimal>.CreateChecked(from.Row1),
                Vector2D<decimal>.CreateChecked(from.Row2),
                Vector2D<decimal>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="byte"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="byte"/> matrix.</returns>
        public static explicit operator Matrix3X2<byte>(Matrix3X2<T> from) =>
            new(
                Vector2D<byte>.CreateTruncating(from.Row1),
                Vector2D<byte>.CreateTruncating(from.Row2),
                Vector2D<byte>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="byte"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="byte"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<byte>(Matrix3X2<T> from) =>
            new(
                Vector2D<byte>.CreateChecked(from.Row1),
                Vector2D<byte>.CreateChecked(from.Row2),
                Vector2D<byte>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="short"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="short"/> matrix.</returns>
        public static explicit operator Matrix3X2<short>(Matrix3X2<T> from) =>
            new(
                Vector2D<short>.CreateTruncating(from.Row1),
                Vector2D<short>.CreateTruncating(from.Row2),
                Vector2D<short>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="short"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="short"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<short>(Matrix3X2<T> from) =>
            new(
                Vector2D<short>.CreateChecked(from.Row1),
                Vector2D<short>.CreateChecked(from.Row2),
                Vector2D<short>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="int"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="int"/> matrix.</returns>
        public static explicit operator Matrix3X2<int>(Matrix3X2<T> from) =>
            new(
                Vector2D<int>.CreateTruncating(from.Row1),
                Vector2D<int>.CreateTruncating(from.Row2),
                Vector2D<int>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="int"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="int"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<int>(Matrix3X2<T> from) =>
            new(
                Vector2D<int>.CreateChecked(from.Row1),
                Vector2D<int>.CreateChecked(from.Row2),
                Vector2D<int>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="long"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="long"/> matrix.</returns>
        public static explicit operator Matrix3X2<long>(Matrix3X2<T> from) =>
            new(
                Vector2D<long>.CreateTruncating(from.Row1),
                Vector2D<long>.CreateTruncating(from.Row2),
                Vector2D<long>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="long"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="long"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<long>(Matrix3X2<T> from) =>
            new(
                Vector2D<long>.CreateChecked(from.Row1),
                Vector2D<long>.CreateChecked(from.Row2),
                Vector2D<long>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="sbyte"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="sbyte"/> matrix.</returns>
        public static explicit operator Matrix3X2<sbyte>(Matrix3X2<T> from) =>
            new(
                Vector2D<sbyte>.CreateTruncating(from.Row1),
                Vector2D<sbyte>.CreateTruncating(from.Row2),
                Vector2D<sbyte>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="sbyte"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="sbyte"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<sbyte>(Matrix3X2<T> from) =>
            new(
                Vector2D<sbyte>.CreateChecked(from.Row1),
                Vector2D<sbyte>.CreateChecked(from.Row2),
                Vector2D<sbyte>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="ushort"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="ushort"/> matrix.</returns>
        public static explicit operator Matrix3X2<ushort>(Matrix3X2<T> from) =>
            new(
                Vector2D<ushort>.CreateTruncating(from.Row1),
                Vector2D<ushort>.CreateTruncating(from.Row2),
                Vector2D<ushort>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="ushort"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="ushort"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<ushort>(Matrix3X2<T> from) =>
            new(
                Vector2D<ushort>.CreateChecked(from.Row1),
                Vector2D<ushort>.CreateChecked(from.Row2),
                Vector2D<ushort>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="uint"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="uint"/> matrix.</returns>
        public static explicit operator Matrix3X2<uint>(Matrix3X2<T> from) =>
            new(
                Vector2D<uint>.CreateTruncating(from.Row1),
                Vector2D<uint>.CreateTruncating(from.Row2),
                Vector2D<uint>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="uint"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="uint"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<uint>(Matrix3X2<T> from) =>
            new(
                Vector2D<uint>.CreateChecked(from.Row1),
                Vector2D<uint>.CreateChecked(from.Row2),
                Vector2D<uint>.CreateChecked(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="ulong"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="ulong"/> matrix.</returns>
        public static explicit operator Matrix3X2<ulong>(Matrix3X2<T> from) =>
            new(
                Vector2D<ulong>.CreateTruncating(from.Row1),
                Vector2D<ulong>.CreateTruncating(from.Row2),
                Vector2D<ulong>.CreateTruncating(from.Row3)
            );

        /// <summary>
        /// Converts a matrix of <typeparamref name="T"/> into one with an underlying type of <see cref="ulong"/>.
        /// </summary>
        /// <param name="from">The source matrix.</param>
        /// <returns>The <see cref="ulong"/> matrix.</returns>
        public static explicit operator checked Matrix3X2<ulong>(Matrix3X2<T> from) =>
            new(
                Vector2D<ulong>.CreateChecked(from.Row1),
                Vector2D<ulong>.CreateChecked(from.Row2),
                Vector2D<ulong>.CreateChecked(from.Row3)
            );
    }
}
