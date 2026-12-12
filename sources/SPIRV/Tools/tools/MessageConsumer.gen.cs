// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_message_consumer")]
public readonly unsafe struct MessageConsumer : IDisposable
{
    private readonly void* Pointer;

    [UnscopedRef]
    public ref delegate* unmanaged<MessageLevel, sbyte*, Position*, sbyte*, void> Handle =>
        ref *(delegate* unmanaged<MessageLevel, sbyte*, Position*, sbyte*, void>*)Pointer;

    public MessageConsumer(
        delegate* unmanaged<MessageLevel, sbyte*, Position*, sbyte*, void> ptr
    ) => Pointer = ptr;

    public MessageConsumer(MessageConsumerDelegate proc) =>
        Pointer = SilkMarshal.DelegateToPtr(proc);

    public void Dispose() => SilkMarshal.Free(Pointer);

    public static implicit operator MessageConsumer(
        delegate* unmanaged<MessageLevel, sbyte*, Position*, sbyte*, void> pfn
    ) => new(pfn);

    public static implicit operator delegate* unmanaged<
        MessageLevel,
        sbyte*,
        Position*,
        sbyte*,
        void>(MessageConsumer pfn) =>
        (delegate* unmanaged<MessageLevel, sbyte*, Position*, sbyte*, void>)pfn.Pointer;
}
