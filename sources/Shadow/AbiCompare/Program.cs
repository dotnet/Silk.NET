// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.CommandLine;
using AsmResolver.DotNet;

var baseFileArg = new Argument<FileInfo>("base")
{
    Description = "The .NET assembly that represents the base ABI.",
    Arity = ArgumentArity.ExactlyOne,
};
var newFileArg = new Argument<FileInfo>("delta")
{
    Description = "The .NET assembly that for which changes from the base ABI should be compared.",
    Arity = ArgumentArity.ExactlyOne,
};

var hideNewOpt = new Option<bool>("--hide-new")
{
    Description = "Whether to hide new symbols in the output.",
};
var hideRemovedOpt = new Option<bool>("--hide-removed")
{
    Description = "Whether to hide removed symbols in the output.",
};
var hideUnchangedOpt = new Option<bool>("--hide-unchanged")
{
    Description = "Whether to hide unchanged symbols in the output.",
};
var hideCompatibilityScoreOpt = new Option<bool>("--hide-compatibility-score")
{
    Description = "Whether to hide an ABI compatibility score.",
};

// Parse args
RootCommand rootCommand = new("Silk.NET.Shadow.AbiCompare");
rootCommand.AddArgument(baseFileArg);
rootCommand.AddArgument(newFileArg);
rootCommand.AddOption(hideNewOpt);
rootCommand.AddOption(hideRemovedOpt);
rootCommand.AddOption(hideUnchangedOpt);
rootCommand.AddOption(hideCompatibilityScoreOpt);
rootCommand.SetHandler(ctx =>
{
    // Get the arg values
    var baseFile = ctx.ParseResult.GetValueForArgument(baseFileArg);
    var newFile = ctx.ParseResult.GetValueForArgument(newFileArg);
    var hideNew = ctx.ParseResult.GetValueForOption(hideNewOpt);
    var hideRemoved = ctx.ParseResult.GetValueForOption(hideRemovedOpt);
    var hideUnchanged = ctx.ParseResult.GetValueForOption(hideUnchangedOpt);
    var hideCompatibilityScore = ctx.ParseResult.GetValueForOption(hideCompatibilityScoreOpt);

    // Make sure the files exist!
    foreach (var file in new[] { baseFile, newFile })
    {
        if (!file.Exists)
        {
            Console.Error.WriteLine($"The specified file '{file.FullName}' does not exist.");
            ctx.ExitCode = 1;
            return;
        }
    }

    // Get the declared symbols for each file
    var (oldAbi, newAbi) = (GetSymbols(baseFile), GetSymbols(newFile));

    foreach (var symbol in oldAbi.Union(newAbi).Order(StringComparer.Ordinal))
    {
        char? prepend = newAbi.Contains(symbol)
            ? oldAbi.Contains(symbol)
                ? null
                : '+'
            : '-';
        if (
            (prepend == '+' && hideNew)
            || (prepend == '-' && hideRemoved)
            || (prepend is null && hideUnchanged)
        )
        {
            continue;
        }

        Console.WriteLine(prepend + symbol);
    }

    if (!hideCompatibilityScore)
    {
        if (!hideNew || !hideRemoved || !hideUnchanged)
        {
            Console.WriteLine();
        }

        var kept = oldAbi.Count(newAbi.Contains);
        Console.WriteLine(
            $"Compatibility with Base: {kept}/{oldAbi.Count} ({100.0 * kept / oldAbi.Count:0.##}%)"
        );
    }
});
return rootCommand.Invoke(args);

static HashSet<string> GetSymbols(FileInfo file) =>
    [
        .. ModuleDefinition
            .FromFile(file.FullName)
            .GetAllTypes()
            .Where(IsVisible)
            .SelectMany(Describe),
    ];

static bool IsVisible(TypeDefinition type) =>
    type.DeclaringType is { } parent
        ? (type.IsNestedPublic || type.IsNestedFamily || type.IsNestedFamilyOrAssembly)
            && IsVisible(parent)
        : type.IsPublic;

static IEnumerable<string> Describe(TypeDefinition type)
{
    yield return $"{type.FullName} -> {(type.IsInterface ? "interface" : type.IsEnum ? "enum" : type.IsValueType ? "struct" : "class")}";

    foreach (var f in type.Fields.Where(f => f.IsPublic || f.IsFamily || f.IsFamilyOrAssembly))
    {
        yield return $"{(f.IsLiteral ? "const " : f.IsStatic ? "static " : "")}{type.FullName}.{f.Name}"
            + $"{(f.Constant is { } c ? $" = {c.InterpretData() ?? "null"}" : "")} -> {f.Signature!.FieldType}";
    }

    // Property and event accessors are methods, so they are covered here too.
    foreach (var m in type.Methods.Where(m => m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly))
    {
        yield return $"{(m.IsStatic ? "static " : "")}{type.FullName}.{m.Name}"
            + $"{(m.GenericParameters.Count is > 0 and var n ? $"``{n}" : "")}"
            + $"({string.Join(", ", m.Signature!.ParameterTypes)}) -> {m.Signature.ReturnType}";
    }
}
