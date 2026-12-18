// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using AsmResolver.DotNet;

namespace Silk.NET.Shadow;

/// <summary>
/// A utility class for getting strings that can be used to discriminate specific members (be that for identification or
/// duplication detection purposes). Depending on the options, the discriminators could be used in a hash set for
/// example.
/// </summary>
public static class MemberDiscriminators
{
    /// <summary>
    /// Gets a string discriminator for the given type signature.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="opts">The options.</param>
    /// <returns>The discriminator.</returns>
    public static string Get(TypeDefinition type, MemberDiscriminatorOptions? opts = null)
    {
        var nnOpts = opts.GetValueOrDefault(MemberDiscriminatorOptions.Default);
        return $"{(nnOpts.IncludeContainingNamespace ? type.FullName : type.Name)} -> "
            + $"{(type.IsInterface ? "interface" : type.IsEnum ? "enum" : type.IsValueType ? "struct" : "class")}";
    }

    /// <summary>
    /// Gets a string discriminator for the given field signature.
    /// </summary>
    /// <param name="f">The field.</param>
    /// <param name="opts">The options.</param>
    /// <returns>The discriminator.</returns>
    public static string Get(FieldDefinition f, in MemberDiscriminatorOptions? opts = null)
    {
        var nnOpts = opts.GetValueOrDefault(MemberDiscriminatorOptions.Default);
        return (
                f.IsLiteral ? "const "
                : f.IsStatic ? "static "
                : ""
            )
            + (
                // IncludeContainingType = false for the merge case
                nnOpts.IncludeContainingType
                    ? nnOpts.IncludeContainingNamespace
                        ? $"{f.DeclaringType!.FullName}."
                        : $"{f.DeclaringType!.Name}."
                    : ""
            )
            + $"{f.Name}"
            + $"{(f.Constant is { } c ? $" = {c.InterpretData() ?? "null"}" : "")} -> "
            + $"{(nnOpts.IncludeNonParameterTypes ? f.Signature!.FieldType : "...")}";
    }

    /// <summary>
    /// Gets a string discriminator for the given method signature.
    /// </summary>
    /// <param name="m">The method.</param>
    /// <param name="opts">The options.</param>
    /// <returns>The discriminator.</returns>
    public static string Get(MethodDefinition m, in MemberDiscriminatorOptions? opts = null)
    {
        var nnOpts = opts.GetValueOrDefault(MemberDiscriminatorOptions.Default);
        return (m.IsStatic ? "static " : "")
            + (
                // IncludeContainingType = false for the merge case
                nnOpts.IncludeContainingType
                    ? nnOpts.IncludeContainingNamespace
                        ? $"{m.DeclaringType!.FullName}."
                        : $"{m.DeclaringType!.Name}."
                    : ""
            )
            + $"{m.Name}"
            + $"{(m.GenericParameters.Count is > 0 and var n ? $"``{n}" : "")}"
            + $"({string.Join(", ", m.Signature!.ParameterTypes)}) -> "
            + (nnOpts.IncludeNonParameterTypes ? $"{m.Signature.ReturnType}" : "");
    }

    /// <summary>
    /// Gets all discriminators for all members within the given type, including the type signature itself.
    /// </summary>
    /// <param name="type">The type to enumerate discriminators for.</param>
    /// <param name="opts">The options.</param>
    /// <returns>The discriminators.</returns>
    public static IEnumerable<string> GetAll(
        TypeDefinition type,
        MemberDiscriminatorOptions? opts = null
    )
    {
        opts ??= MemberDiscriminatorOptions.Default; // pay the cost once
        yield return Get(type, opts);

        foreach (var f in type.Fields.Where(f => f.IsPublic || f.IsFamily || f.IsFamilyOrAssembly))
        {
            yield return Get(f);
        }

        // Property and event accessors are methods, so they are covered here too.
        foreach (var m in type.Methods.Where(m => m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly))
        {
            yield return Get(m);
        }
    }
}
