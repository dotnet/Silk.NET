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

partial class SpvTools(INativeContext nativeContext) : IDisposable
{
    public partial class DllImport : ISpvTools.Static
    {
        static DllImport() => LoaderInterface.RegisterHook(Assembly.GetExecutingAssembly());
    }

    public partial class ThisThread : ISpvTools.Static
    {
        public static ThreadLocal<ISpvTools> Underlying { get; } =
            new(static () => new StaticWrapper<DllImport>());

        public static void MakeCurrent(ISpvTools ctx) => Underlying.Value = ctx;
    }

    private readonly unsafe void*[] _slots = new void*[71];
    public static ISpvTools Instance { get; } = new StaticWrapper<DllImport>();

    public static ISpvTools Create() => Instance;

    public static ISpvTools Create(INativeContext ctx) => new SpvTools(ctx);

    /// <inheritdoc/>
    public void Dispose() => nativeContext.Dispose();
}
