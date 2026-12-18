// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Shadow;

/// <summary>
/// Represents a diagnostic raised by the assembly modification process.
/// </summary>
/// <param name="Kind">The diagnostic kind.</param>
/// <param name="Severity">The severity of the diagnostic.</param>
/// <param name="Message">The message.</param>
public readonly record struct Diagnostic(
    DiagnosticKind Kind,
    DiagnosticSeverity Severity,
    string Message
);
