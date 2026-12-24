// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.Shaderc;

partial class Shaderc(INativeContext nativeContext) : IDisposable
{
    public partial class DllImport : IShaderc.Static
    {
        static DllImport() => LoaderInterface.RegisterHook(Assembly.GetExecutingAssembly());
    }

    public partial class ThisThread : IShaderc.Static
    {
        public static ThreadLocal<IShaderc> Underlying { get; } =
            new(static () => new StaticWrapper<DllImport>());

        public static void MakeCurrent(IShaderc ctx) => Underlying.Value = ctx;
    }

    private readonly unsafe void*[] _slots = new void*[47];
    public static IShaderc Instance { get; } = new StaticWrapper<DllImport>();

    public static IShaderc Create() => Instance;

    public static IShaderc Create(INativeContext ctx) => new Shaderc(ctx);

    /// <inheritdoc/>
    public void Dispose() => nativeContext.Dispose();
}
