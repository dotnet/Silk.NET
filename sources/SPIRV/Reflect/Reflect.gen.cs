// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.SPIRV.Reflect;

partial class Reflect(INativeContext nativeContext) : IDisposable
{
    public partial class DllImport : IReflect.Static
    {
        static DllImport() => LoaderInterface.RegisterHook(Assembly.GetExecutingAssembly());
    }

    public partial class ThisThread : IReflect.Static
    {
        public static ThreadLocal<IReflect> Underlying { get; } =
            new(static () => new StaticWrapper<DllImport>());

        public static void MakeCurrent(IReflect ctx) => Underlying.Value = ctx;
    }

    private readonly unsafe void*[] _slots = new void*[45];
    public static IReflect Instance { get; } = new StaticWrapper<DllImport>();

    public static IReflect Create() => Instance;

    public static IReflect Create(INativeContext ctx) => new Reflect(ctx);

    /// <inheritdoc/>
    public void Dispose() => nativeContext.Dispose();
}
