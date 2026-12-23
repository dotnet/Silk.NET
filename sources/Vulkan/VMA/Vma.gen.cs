// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.Vulkan.VMA;

partial class Vma(INativeContext nativeContext) : IDisposable
{
    public partial class DllImport : IVma.Static
    {
        static DllImport() => LoaderInterface.RegisterHook(Assembly.GetExecutingAssembly());
    }

    public partial class ThisThread : IVma.Static
    {
        public static ThreadLocal<IVma> Underlying { get; } =
            new(static () => new StaticWrapper<DllImport>());

        public static void MakeCurrent(IVma ctx) => Underlying.Value = ctx;
    }

    private readonly unsafe void*[] _slots = new void*[73];
    public static IVma Instance { get; } = new StaticWrapper<DllImport>();

    public static IVma Create() => Instance;

    public static IVma Create(INativeContext ctx) => new Vma(ctx);

    /// <inheritdoc/>
    public void Dispose() => nativeContext.Dispose();
}
