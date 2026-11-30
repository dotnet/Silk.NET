// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.Assimp;

partial class Assimp(INativeContext nativeContext) : IDisposable
{
    public partial class DllImport : IAssimp.Static
    {
        static DllImport() => LoaderInterface.RegisterHook(Assembly.GetExecutingAssembly());
    }

    public partial class ThisThread : IAssimp.Static
    {
        public static ThreadLocal<IAssimp> Underlying { get; } =
            new(static () => new StaticWrapper<DllImport>());

        public static void MakeCurrent(IAssimp ctx) => Underlying.Value = ctx;
    }

    private readonly unsafe void*[] _slots = new void*[128];
    public static IAssimp Instance { get; } = new StaticWrapper<DllImport>();

    public static IAssimp Create() => Instance;

    public static IAssimp Create(INativeContext ctx) => new Assimp(ctx);

    /// <inheritdoc/>
    public void Dispose() => nativeContext.Dispose();
}
