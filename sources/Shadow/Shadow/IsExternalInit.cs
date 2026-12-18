// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices;

/// <summary>
/// A polyfill for IsExternalInit, which is not present on .NET Standard 2.0 and is required for the record feature.
/// </summary>
/// <remarks>
/// .NET Standard 2.0 is required for MSBuild task support.
/// </remarks>
internal class IsExternalInit;
