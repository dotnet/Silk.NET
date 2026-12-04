// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.SPIRV.Tools;

partial class Tools(INativeContext nativeContext) : IDisposable
{
    public partial class DllImport : ITools.Static
    {
        static DllImport() => LoaderInterface.RegisterHook(Assembly.GetExecutingAssembly());
    }

    public partial class ThisThread : ITools.Static
    {
        public static ThreadLocal<ITools> Underlying { get; } =
            new(static () => new StaticWrapper<DllImport>());

        public static void MakeCurrent(ITools ctx) => Underlying.Value = ctx;
    }

    private readonly unsafe void*[] _slots = new void*[67];
    public static ITools Instance { get; } = new StaticWrapper<DllImport>();

    public static ITools Create() => Instance;

    public static ITools Create(INativeContext ctx) => new Tools(ctx);

    /// <inheritdoc/>
    public void Dispose() => nativeContext.Dispose();
}
