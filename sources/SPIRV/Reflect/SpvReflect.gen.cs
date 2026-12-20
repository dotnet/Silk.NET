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

partial class SpvReflect(INativeContext nativeContext) : IDisposable
{
    public partial class DllImport : ISpvReflect.Static
    {
        static DllImport() => LoaderInterface.RegisterHook(Assembly.GetExecutingAssembly());
    }

    public partial class ThisThread : ISpvReflect.Static
    {
        public static ThreadLocal<ISpvReflect> Underlying { get; } =
            new(static () => new StaticWrapper<DllImport>());

        public static void MakeCurrent(ISpvReflect ctx) => Underlying.Value = ctx;
    }

    private readonly unsafe void*[] _slots = new void*[46];
    public static ISpvReflect Instance { get; } = new StaticWrapper<DllImport>();

    public static ISpvReflect Create() => Instance;

    public static ISpvReflect Create(INativeContext ctx) => new SpvReflect(ctx);

    /// <inheritdoc/>
    public void Dispose() => nativeContext.Dispose();
}
