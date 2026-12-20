// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.SPIRV.Cross;

partial class SpvCross(INativeContext nativeContext) : IDisposable
{
    public partial class DllImport : ISpvCross.Static
    {
        static DllImport() => LoaderInterface.RegisterHook(Assembly.GetExecutingAssembly());
    }

    public partial class ThisThread : ISpvCross.Static
    {
        public static ThreadLocal<ISpvCross> Underlying { get; } =
            new(static () => new StaticWrapper<DllImport>());

        public static void MakeCurrent(ISpvCross ctx) => Underlying.Value = ctx;
    }

    private readonly unsafe void*[] _slots = new void*[169];
    public static ISpvCross Instance { get; } = new StaticWrapper<DllImport>();

    public static ISpvCross Create() => Instance;

    public static ISpvCross Create(INativeContext ctx) => new SpvCross(ctx);

    /// <inheritdoc/>
    public void Dispose() => nativeContext.Dispose();
}
