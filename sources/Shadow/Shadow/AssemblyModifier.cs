// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using AsmResolver.DotNet;
using AsmResolver.DotNet.Builder;
using AsmResolver.DotNet.Signatures;

namespace Silk.NET.Shadow;

/// <summary>
/// Makes modifications to reference and implementation assemblies.
/// </summary>
public class AssemblyModifier
{
    private const string _coreNamespace = "Silk.NET.Core";
    private const string _shadowAttribute = "ShadowAttribute";
    private const string _genericShadowAttribute = "ShadowAttribute`1";
    private const string _nativeFunctionAttribute = "NativeFunctionAttribute";

    private readonly ModuleDefinition[] _modules = new ModuleDefinition[2];
    private readonly List<Diagnostic> _diagnostics = [];

    private ref ModuleDefinition Reference => ref _modules[0];
    private ref ModuleDefinition Implementation => ref _modules[1];

    /// <summary>
    /// Gets the diagnostics raised throughout the modification process.
    /// </summary>
    public IReadOnlyCollection<Diagnostic> Diagnostics => _diagnostics;

    /// <summary>
    /// Creates an assembly modifier for the given reference and implementation assemblies.
    /// </summary>
    /// <param name="refPath">The reference assembly file path.</param>
    /// <param name="implPath">The implementation assembly file path.</param>
    public AssemblyModifier(string refPath, string implPath)
    {
        Reference = ModuleDefinition.FromFile(refPath);
        Implementation = ModuleDefinition.FromFile(implPath);
    }

    /// <summary>
    /// Merges members of types marked with <c>[Shadow&lt;T&gt;]</c> into <c>T</c>. The shadow type is removed as part
    /// of this. Note that this does not check for consistency between the reference and implementation assembly i.e. it
    /// is assumed that the same operation is applicable for both.
    /// </summary>
    public void MergeShadowTypes()
    {
        foreach (var asm in _modules)
        {
            foreach (var src in asm.GetAllTypes())
            {
                // Find [Shadow<T>] where T is the type we want to merge into
                TypeSignature? mergeInto = null;
                foreach (var attr in src.CustomAttributes)
                {
                    if (
                        attr.Type
                            is TypeSpecification { Signature: GenericInstanceTypeSignature generic }
                        && generic.GenericType.IsTypeOf(_coreNamespace, _genericShadowAttribute)
                    )
                    {
                        mergeInto = generic.TypeArguments[0];
                        break;
                    }
                }

                if (mergeInto is null)
                {
                    continue;
                }

                // Make sure the type we're merging into is one of ours.
                var dst = mergeInto.Resolve(null);
                if (dst is not { DeclaringModule: { } mod } || mod != asm)
                {
                    _diagnostics.Add(
                        new Diagnostic(
                            DiagnosticKind.ShadowForForeignType,
                            DiagnosticSeverity.Error,
                            $"Attempted to shadow a type '{mergeInto}' that is not declared in this assembly."
                        )
                    );
                    continue;
                }

                // Get the current discriminators of the destination
                var discrims = new HashSet<string>(
                    MemberDiscriminators.GetAll(
                        dst,
                        MemberDiscriminatorOptions.DuplicateMemberDetection
                    )
                );

                // Move everything across
                foreach (var member in src.Methods)
                {
                    var discrim = MemberDiscriminators.Get(
                        member,
                        MemberDiscriminatorOptions.DuplicateMemberDetection
                    );

                    // Mustn't conflict with whatever's already there
                    if (!discrims.Contains(discrim))
                    {
                        dst.Methods.Add(member);
                        break;
                    }

                    _diagnostics.Add(
                        new Diagnostic(
                            DiagnosticKind.DestinationTypeWouldConflict,
                            DiagnosticSeverity.Error,
                            $"Could not merge '{discrim}' into '{dst.FullName}' because it already has a "
                                + "conflicting member"
                        )
                    );
                }

                // Get rid of the source type
                (
                    src.DeclaringType is { } declTy
                        ? declTy.NestedTypes
                        : src.DeclaringModule!.TopLevelTypes
                ).Remove(src);
            }
        }
    }

    /// <summary>
    /// Removes members marked with <c>[Shadow]</c> from the reference assembly. They will still exist in the
    /// implementation assembly.
    /// </summary>
    public void RemoveShadowsFromReference()
    {
        var toRemove = new List<MethodDefinition>();
        foreach (var src in Reference.GetAllTypes())
        {
            // Find all the shadow ABI methods.
            foreach (var method in src.Methods)
            {
                if (method.HasCustomAttribute(_coreNamespace, _shadowAttribute))
                {
                    // Queue them for removal - can't remove while enumerating.
                    toRemove.Add(method);
                }
            }

            // And remove them!
            foreach (var method in toRemove)
            {
                src.Methods.Remove(method);
            }
        }
    }

    /// <summary>
    /// Converts explicit interface method implementations to "implicit" ones.
    /// </summary>
    public void ExposeNativeFunctionInstanceMethods()
    {
        // Applies to both the reference and implementation assemblies
        foreach (var asm in _modules)
        {
            foreach (var ty in asm.GetAllTypes())
            {
                // Get the discrims currently taken in this method
                var discrims = new HashSet<string>(
                    MemberDiscriminators.GetAll(
                        ty,
                        MemberDiscriminatorOptions.DuplicateMemberDetection
                    )
                );

                foreach (var meth in ty.Methods)
                {
                    if (meth.Semantics?.Association is not null)
                    {
                        // It's a property or event, not a native function. Not a candidate.
                        continue;
                    }

                    // Find the .override entry for this method
                    var impls = ty.MethodImplementations.Where(x => x.Body == meth).ToArray();
                    if (
                        impls is not { Length: 1 }
                        || impls[0] is not { Declaration.Name: { } name } impl
                        || !(
                            impl.Declaration?.HasCustomAttribute(
                                _coreNamespace,
                                _nativeFunctionAttribute
                            ) ?? false
                        )
                    )
                    {
                        // Not a candidate as it isn't an implementation, implements multiple interface methods
                        // (impossible in C# afaict), or the interface method doesn't have NativeFunctionAttribute
                        continue;
                    }

                    // Check that publicising this method wouldn't conflict with another one
                    var discrim = MemberDiscriminators.Get(
                        meth,
                        MemberDiscriminatorOptions.DuplicateMemberDetection with
                        {
                            MemberNameOverride = name,
                        }
                    );
                    if (discrims.Contains(discrim))
                    {
                        _diagnostics.Add(
                            new Diagnostic(
                                DiagnosticKind.DestinationTypeWouldConflict,
                                DiagnosticSeverity.Error,
                                $"Could not expose '{discrim}' in '{ty.FullName}' because it already has a "
                                    + "conflicting member"
                            )
                        );
                        continue;
                    }

                    // Expose it.
                    meth.Name = name;
                    meth.IsPublic = true;

                    // Remove the .override entry (except for static abstracts, which need it)
                    if (!meth.IsStatic)
                    {
                        ty.MethodImplementations.Remove(impl);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the modified assemblies to the given paths.
    /// </summary>
    /// <param name="refPath">The file path to write the modified reference assembly to.</param>
    /// <param name="implPath">The file path to write the modified implementation assembly to.</param>
    public void Write(string refPath, string implPath)
    {
        // PreserveAll to ensure our PDBs still work
        var builder = new ManagedPEImageBuilder(MetadataBuilderFlags.PreserveAll);
        Reference.Write(refPath, builder);
        Implementation.Write(implPath, builder);
    }
}
