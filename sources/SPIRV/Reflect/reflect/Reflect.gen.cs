// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.SPIRV.Reflect;

public unsafe partial class Reflect : IReflect, IReflect.Static
{
    public partial class DllImport : IReflect.Static
    {
        [NativeName("spvReflectBlockVariableTypeName")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectBlockVariableTypeName"
        )]
        public static extern sbyte* BlockVariableTypeName(ReflectBlockVariable* p_var);

        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> BlockVariableTypeName(Ref<ReflectBlockVariable> p_var)
        {
            fixed (ReflectBlockVariable* __dsl_p_var = p_var)
            {
                return (sbyte*)BlockVariableTypeName(__dsl_p_var);
            }
        }

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectChangeDescriptorBindingNumber"
        )]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        public static extern ReflectResult ChangeDescriptorBindingNumber(
            ReflectShaderModule* p_module,
            ReflectDescriptorBinding* p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorBindingNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorBinding> p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        )
        {
            fixed (ReflectDescriptorBinding* __dsl_p_descriptor_binding = p_descriptor_binding)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeDescriptorBindingNumber(
                    __dsl_p_module,
                    __dsl_p_descriptor_binding,
                    new_binding_number,
                    optional_new_set_number
                );
            }
        }

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectChangeDescriptorBindingNumbers"
        )]
        public static extern ReflectResult ChangeDescriptorBindingNumbers(
            ReflectShaderModule* p_module,
            ReflectDescriptorBinding* p_binding,
            uint new_binding_number,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorBindingNumbers(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorBinding> p_binding,
            uint new_binding_number,
            uint new_set_number
        )
        {
            fixed (ReflectDescriptorBinding* __dsl_p_binding = p_binding)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeDescriptorBindingNumbers(
                    __dsl_p_module,
                    __dsl_p_binding,
                    new_binding_number,
                    new_set_number
                );
            }
        }

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectChangeDescriptorSetNumber"
        )]
        public static extern ReflectResult ChangeDescriptorSetNumber(
            ReflectShaderModule* p_module,
            ReflectDescriptorSet* p_set,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorSetNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorSet> p_set,
            uint new_set_number
        )
        {
            fixed (ReflectDescriptorSet* __dsl_p_set = p_set)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeDescriptorSetNumber(
                    __dsl_p_module,
                    __dsl_p_set,
                    new_set_number
                );
            }
        }

        [NativeName("spvReflectChangeInputVariableLocation")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectChangeInputVariableLocation"
        )]
        public static extern ReflectResult ChangeInputVariableLocation(
            ReflectShaderModule* p_module,
            ReflectInterfaceVariable* p_input_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeInputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectInterfaceVariable> p_input_variable,
            uint new_location
        )
        {
            fixed (ReflectInterfaceVariable* __dsl_p_input_variable = p_input_variable)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeInputVariableLocation(
                    __dsl_p_module,
                    __dsl_p_input_variable,
                    new_location
                );
            }
        }

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectChangeOutputVariableLocation"
        )]
        public static extern ReflectResult ChangeOutputVariableLocation(
            ReflectShaderModule* p_module,
            ReflectInterfaceVariable* p_output_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeOutputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectInterfaceVariable> p_output_variable,
            uint new_location
        )
        {
            fixed (ReflectInterfaceVariable* __dsl_p_output_variable = p_output_variable)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeOutputVariableLocation(
                    __dsl_p_module,
                    __dsl_p_output_variable,
                    new_location
                );
            }
        }

        [NativeName("spvReflectCreateShaderModule")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectCreateShaderModule"
        )]
        public static extern ReflectResult CreateShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        );

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult CreateShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (ReflectResult)CreateShaderModule(size, __dsl_p_code, __dsl_p_module);
            }
        }

        [NativeName("spvReflectCreateShaderModule2")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectCreateShaderModule2"
        )]
        public static extern ReflectResult CreateShaderModule2(
            uint flags,
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        );

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult CreateShaderModule2(
            uint flags,
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (ReflectResult)CreateShaderModule2(
                    flags,
                    size,
                    __dsl_p_code,
                    __dsl_p_module
                );
            }
        }

        [NativeName("spvReflectDestroyShaderModule")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectDestroyShaderModule"
        )]
        public static extern void DestroyShaderModule(ReflectShaderModule* p_module);

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DestroyShaderModule(Ref<ReflectShaderModule> p_module)
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                DestroyShaderModule(__dsl_p_module);
            }
        }

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateDescriptorBindings"
        )]
        public static extern ReflectResult EnumerateDescriptorBindings(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectDescriptorBinding** pp_bindings
        );

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorBinding> pp_bindings
        )
        {
            fixed (ReflectDescriptorBinding** __dsl_pp_bindings = pp_bindings)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateDescriptorBindings(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_bindings
                );
            }
        }

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateDescriptorSets"
        )]
        public static extern ReflectResult EnumerateDescriptorSets(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectDescriptorSet** pp_sets
        );

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorSet> pp_sets
        )
        {
            fixed (ReflectDescriptorSet** __dsl_pp_sets = pp_sets)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateDescriptorSets(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_sets
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        public static extern ReflectResult EnumerateEntryPointDescriptorBindings(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectDescriptorBinding** pp_bindings
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorBinding> pp_bindings
        )
        {
            fixed (ReflectDescriptorBinding** __dsl_pp_bindings = pp_bindings)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointDescriptorBindings(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_bindings
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        public static extern ReflectResult EnumerateEntryPointDescriptorSets(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectDescriptorSet** pp_sets
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorSet> pp_sets
        )
        {
            fixed (ReflectDescriptorSet** __dsl_pp_sets = pp_sets)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointDescriptorSets(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_sets
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        public static extern ReflectResult EnumerateEntryPointInputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointInputVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        public static extern ReflectResult EnumerateEntryPointInterfaceVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointInterfaceVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        public static extern ReflectResult EnumerateEntryPointOutputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointOutputVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        public static extern ReflectResult EnumerateEntryPointPushConstantBlocks(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointPushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        )
        {
            fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointPushConstantBlocks(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
            }
        }

        [NativeName("spvReflectEnumerateInputVariables")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateInputVariables"
        )]
        public static extern ReflectResult EnumerateInputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateInputVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateInterfaceVariables"
        )]
        public static extern ReflectResult EnumerateInterfaceVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateInterfaceVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateOutputVariables")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateOutputVariables"
        )]
        public static extern ReflectResult EnumerateOutputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateOutputVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumeratePushConstantBlocks"
        )]
        public static extern ReflectResult EnumeratePushConstantBlocks(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumeratePushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        )
        {
            fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumeratePushConstantBlocks(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
            }
        }

        [NativeName("spvReflectEnumeratePushConstants")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumeratePushConstants"
        )]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        public static extern ReflectResult EnumeratePushConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumeratePushConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        )
        {
            fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumeratePushConstants(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
            }
        }

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectEnumerateSpecializationConstants"
        )]
        public static extern ReflectResult EnumerateSpecializationConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectSpecializationConstant** pp_constants
        );

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateSpecializationConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectSpecializationConstant> pp_constants
        )
        {
            fixed (ReflectSpecializationConstant** __dsl_pp_constants = pp_constants)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateSpecializationConstants(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_constants
                );
            }
        }

        [NativeName("spvReflectGetCode")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectGetCode")]
        public static extern uint* GetCode(ReflectShaderModule* p_module);

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<uint> GetCode(Ref<ReflectShaderModule> p_module)
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (uint*)GetCode(__dsl_p_module);
            }
        }

        [NativeName("spvReflectGetCodeSize")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectGetCodeSize")]
        public static extern uint GetCodeSize(ReflectShaderModule* p_module);

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetCodeSize(Ref<ReflectShaderModule> p_module)
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (uint)GetCodeSize(__dsl_p_module);
            }
        }

        [NativeName("spvReflectGetDescriptorBinding")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetDescriptorBinding"
        )]
        public static extern ReflectDescriptorBinding* GetDescriptorBinding(
            ReflectShaderModule* p_module,
            uint binding_number,
            uint set_number,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectDescriptorBinding> GetDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            uint binding_number,
            uint set_number,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectDescriptorBinding*)GetDescriptorBinding(
                    __dsl_p_module,
                    binding_number,
                    set_number,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetDescriptorSet")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetDescriptorSet"
        )]
        public static extern ReflectDescriptorSet* GetDescriptorSet(
            ReflectShaderModule* p_module,
            uint set_number,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectDescriptorSet> GetDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            uint set_number,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectDescriptorSet*)GetDescriptorSet(
                    __dsl_p_module,
                    set_number,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPoint")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectGetEntryPoint")]
        public static extern ReflectEntryPoint* GetEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        );

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectEntryPoint> GetEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        )
        {
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectEntryPoint*)GetEntryPoint(__dsl_p_module, __dsl_entry_point);
            }
        }

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetEntryPointDescriptorBinding"
        )]
        public static extern ReflectDescriptorBinding* GetEntryPointDescriptorBinding(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint binding_number,
            uint set_number,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectDescriptorBinding> GetEntryPointDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint binding_number,
            uint set_number,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectDescriptorBinding*)GetEntryPointDescriptorBinding(
                    __dsl_p_module,
                    __dsl_entry_point,
                    binding_number,
                    set_number,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetEntryPointDescriptorSet"
        )]
        public static extern ReflectDescriptorSet* GetEntryPointDescriptorSet(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint set_number,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectDescriptorSet> GetEntryPointDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint set_number,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectDescriptorSet*)GetEntryPointDescriptorSet(
                    __dsl_p_module,
                    __dsl_entry_point,
                    set_number,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        public static extern ReflectInterfaceVariable* GetEntryPointInputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetEntryPointInputVariableByLocation(
                    __dsl_p_module,
                    __dsl_entry_point,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        public static extern ReflectInterfaceVariable* GetEntryPointInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetEntryPointInputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        public static extern ReflectInterfaceVariable* GetEntryPointOutputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetEntryPointOutputVariableByLocation(
                    __dsl_p_module,
                    __dsl_entry_point,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        public static extern ReflectInterfaceVariable* GetEntryPointOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetEntryPointOutputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetEntryPointPushConstantBlock"
        )]
        public static extern ReflectBlockVariable* GetEntryPointPushConstantBlock(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectBlockVariable> GetEntryPointPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectBlockVariable*)GetEntryPointPushConstantBlock(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetInputVariable")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetInputVariable"
        )]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        public static extern ReflectInterfaceVariable* GetInputVariable(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetInputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetInputVariable(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetInputVariableByLocation")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetInputVariableByLocation"
        )]
        public static extern ReflectInterfaceVariable* GetInputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetInputVariableByLocation(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetInputVariableBySemantic"
        )]
        public static extern ReflectInterfaceVariable* GetInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetInputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetOutputVariable")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetOutputVariable"
        )]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        public static extern ReflectInterfaceVariable* GetOutputVariable(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetOutputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetOutputVariable(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetOutputVariableByLocation"
        )]
        public static extern ReflectInterfaceVariable* GetOutputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetOutputVariableByLocation(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetOutputVariableBySemantic"
        )]
        public static extern ReflectInterfaceVariable* GetOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetOutputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetPushConstant")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        public static extern ReflectBlockVariable* GetPushConstant(
            ReflectShaderModule* p_module,
            uint index,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectBlockVariable> GetPushConstant(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectBlockVariable*)GetPushConstant(
                    __dsl_p_module,
                    index,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetPushConstantBlock")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetPushConstantBlock"
        )]
        public static extern ReflectBlockVariable* GetPushConstantBlock(
            ReflectShaderModule* p_module,
            uint index,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectBlockVariable> GetPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectBlockVariable*)GetPushConstantBlock(
                    __dsl_p_module,
                    index,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetShaderModule")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        public static extern ReflectResult GetShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        );

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult GetShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (ReflectResult)GetShaderModule(size, __dsl_p_code, __dsl_p_module);
            }
        }

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> SourceLanguage(SpvSourceLanguage_ source_lang) =>
            (sbyte*)SourceLanguageRaw(source_lang);

        [NativeName("spvReflectSourceLanguage")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectSourceLanguage")]
        public static extern sbyte* SourceLanguageRaw(SpvSourceLanguage_ source_lang);
    }

    public partial class StaticWrapper<T> : IReflect
        where T : IReflect.Static
    {
        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* BlockVariableTypeName(ReflectBlockVariable* p_var) =>
            T.BlockVariableTypeName(p_var);

        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> BlockVariableTypeName(Ref<ReflectBlockVariable> p_var) =>
            T.BlockVariableTypeName(p_var);

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeDescriptorBindingNumber(
            ReflectShaderModule* p_module,
            ReflectDescriptorBinding* p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        ) =>
            T.ChangeDescriptorBindingNumber(
                p_module,
                p_descriptor_binding,
                new_binding_number,
                optional_new_set_number
            );

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeDescriptorBindingNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorBinding> p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        ) =>
            T.ChangeDescriptorBindingNumber(
                p_module,
                p_descriptor_binding,
                new_binding_number,
                optional_new_set_number
            );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeDescriptorBindingNumbers(
            ReflectShaderModule* p_module,
            ReflectDescriptorBinding* p_binding,
            uint new_binding_number,
            uint new_set_number
        ) =>
            T.ChangeDescriptorBindingNumbers(
                p_module,
                p_binding,
                new_binding_number,
                new_set_number
            );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeDescriptorBindingNumbers(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorBinding> p_binding,
            uint new_binding_number,
            uint new_set_number
        ) =>
            T.ChangeDescriptorBindingNumbers(
                p_module,
                p_binding,
                new_binding_number,
                new_set_number
            );

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeDescriptorSetNumber(
            ReflectShaderModule* p_module,
            ReflectDescriptorSet* p_set,
            uint new_set_number
        ) => T.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeDescriptorSetNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorSet> p_set,
            uint new_set_number
        ) => T.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeInputVariableLocation(
            ReflectShaderModule* p_module,
            ReflectInterfaceVariable* p_input_variable,
            uint new_location
        ) => T.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeInputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectInterfaceVariable> p_input_variable,
            uint new_location
        ) => T.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeOutputVariableLocation(
            ReflectShaderModule* p_module,
            ReflectInterfaceVariable* p_output_variable,
            uint new_location
        ) => T.ChangeOutputVariableLocation(p_module, p_output_variable, new_location);

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult ChangeOutputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectInterfaceVariable> p_output_variable,
            uint new_location
        ) => T.ChangeOutputVariableLocation(p_module, p_output_variable, new_location);

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult CreateShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        ) => T.CreateShaderModule(size, p_code, p_module);

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult CreateShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        ) => T.CreateShaderModule(size, p_code, p_module);

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult CreateShaderModule2(
            uint flags,
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        ) => T.CreateShaderModule2(flags, size, p_code, p_module);

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult CreateShaderModule2(
            uint flags,
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        ) => T.CreateShaderModule2(flags, size, p_code, p_module);

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DestroyShaderModule(ReflectShaderModule* p_module) =>
            T.DestroyShaderModule(p_module);

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DestroyShaderModule(Ref<ReflectShaderModule> p_module) =>
            T.DestroyShaderModule(p_module);

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateDescriptorBindings(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectDescriptorBinding** pp_bindings
        ) => T.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorBinding> pp_bindings
        ) => T.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateDescriptorSets(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectDescriptorSet** pp_sets
        ) => T.EnumerateDescriptorSets(p_module, p_count, pp_sets);

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorSet> pp_sets
        ) => T.EnumerateDescriptorSets(p_module, p_count, pp_sets);

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointDescriptorBindings(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectDescriptorBinding** pp_bindings
        ) => T.EnumerateEntryPointDescriptorBindings(p_module, entry_point, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorBinding> pp_bindings
        ) => T.EnumerateEntryPointDescriptorBindings(p_module, entry_point, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointDescriptorSets(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectDescriptorSet** pp_sets
        ) => T.EnumerateEntryPointDescriptorSets(p_module, entry_point, p_count, pp_sets);

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorSet> pp_sets
        ) => T.EnumerateEntryPointDescriptorSets(p_module, entry_point, p_count, pp_sets);

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointInputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => T.EnumerateEntryPointInputVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        ) => T.EnumerateEntryPointInputVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointInterfaceVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => T.EnumerateEntryPointInterfaceVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        ) => T.EnumerateEntryPointInterfaceVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointOutputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => T.EnumerateEntryPointOutputVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        ) => T.EnumerateEntryPointOutputVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointPushConstantBlocks(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        ) => T.EnumerateEntryPointPushConstantBlocks(p_module, entry_point, p_count, pp_blocks);

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateEntryPointPushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        ) => T.EnumerateEntryPointPushConstantBlocks(p_module, entry_point, p_count, pp_blocks);

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateInputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => T.EnumerateInputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        ) => T.EnumerateInputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateInterfaceVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => T.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        ) => T.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateOutputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => T.EnumerateOutputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        ) => T.EnumerateOutputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumeratePushConstantBlocks(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        ) => T.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumeratePushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        ) => T.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumeratePushConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        ) => T.EnumeratePushConstants(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumeratePushConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        ) => T.EnumeratePushConstants(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateSpecializationConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectSpecializationConstant** pp_constants
        ) => T.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult EnumerateSpecializationConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectSpecializationConstant> pp_constants
        ) => T.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint* GetCode(ReflectShaderModule* p_module) => T.GetCode(p_module);

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<uint> GetCode(Ref<ReflectShaderModule> p_module) => T.GetCode(p_module);

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetCodeSize(ReflectShaderModule* p_module) => T.GetCodeSize(p_module);

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint GetCodeSize(Ref<ReflectShaderModule> p_module) => T.GetCodeSize(p_module);

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectDescriptorBinding* GetDescriptorBinding(
            ReflectShaderModule* p_module,
            uint binding_number,
            uint set_number,
            ReflectResult* p_result
        ) => T.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectDescriptorBinding> GetDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            uint binding_number,
            uint set_number,
            Ref<ReflectResult> p_result
        ) => T.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectDescriptorSet* GetDescriptorSet(
            ReflectShaderModule* p_module,
            uint set_number,
            ReflectResult* p_result
        ) => T.GetDescriptorSet(p_module, set_number, p_result);

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectDescriptorSet> GetDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            uint set_number,
            Ref<ReflectResult> p_result
        ) => T.GetDescriptorSet(p_module, set_number, p_result);

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectEntryPoint* GetEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        ) => T.GetEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectEntryPoint> GetEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        ) => T.GetEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectDescriptorBinding* GetEntryPointDescriptorBinding(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint binding_number,
            uint set_number,
            ReflectResult* p_result
        ) =>
            T.GetEntryPointDescriptorBinding(
                p_module,
                entry_point,
                binding_number,
                set_number,
                p_result
            );

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectDescriptorBinding> GetEntryPointDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint binding_number,
            uint set_number,
            Ref<ReflectResult> p_result
        ) =>
            T.GetEntryPointDescriptorBinding(
                p_module,
                entry_point,
                binding_number,
                set_number,
                p_result
            );

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectDescriptorSet* GetEntryPointDescriptorSet(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint set_number,
            ReflectResult* p_result
        ) => T.GetEntryPointDescriptorSet(p_module, entry_point, set_number, p_result);

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectDescriptorSet> GetEntryPointDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint set_number,
            Ref<ReflectResult> p_result
        ) => T.GetEntryPointDescriptorSet(p_module, entry_point, set_number, p_result);

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetEntryPointInputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            ReflectResult* p_result
        ) => T.GetEntryPointInputVariableByLocation(p_module, entry_point, location, p_result);

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<ReflectResult> p_result
        ) => T.GetEntryPointInputVariableByLocation(p_module, entry_point, location, p_result);

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetEntryPointInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            ReflectResult* p_result
        ) => T.GetEntryPointInputVariableBySemantic(p_module, entry_point, semantic, p_result);

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        ) => T.GetEntryPointInputVariableBySemantic(p_module, entry_point, semantic, p_result);

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetEntryPointOutputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            ReflectResult* p_result
        ) => T.GetEntryPointOutputVariableByLocation(p_module, entry_point, location, p_result);

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<ReflectResult> p_result
        ) => T.GetEntryPointOutputVariableByLocation(p_module, entry_point, location, p_result);

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetEntryPointOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            ReflectResult* p_result
        ) => T.GetEntryPointOutputVariableBySemantic(p_module, entry_point, semantic, p_result);

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        ) => T.GetEntryPointOutputVariableBySemantic(p_module, entry_point, semantic, p_result);

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectBlockVariable* GetEntryPointPushConstantBlock(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            ReflectResult* p_result
        ) => T.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectBlockVariable> GetEntryPointPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<ReflectResult> p_result
        ) => T.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetInputVariable(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        ) => T.GetInputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetInputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        ) => T.GetInputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetInputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        ) => T.GetInputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        ) => T.GetInputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            ReflectResult* p_result
        ) => T.GetInputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        ) => T.GetInputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetOutputVariable(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        ) => T.GetOutputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetOutputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        ) => T.GetOutputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetOutputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        ) => T.GetOutputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        ) => T.GetOutputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectInterfaceVariable* GetOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            ReflectResult* p_result
        ) => T.GetOutputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectInterfaceVariable> GetOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        ) => T.GetOutputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectBlockVariable* GetPushConstant(
            ReflectShaderModule* p_module,
            uint index,
            ReflectResult* p_result
        ) => T.GetPushConstant(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectBlockVariable> GetPushConstant(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<ReflectResult> p_result
        ) => T.GetPushConstant(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectBlockVariable* GetPushConstantBlock(
            ReflectShaderModule* p_module,
            uint index,
            ReflectResult* p_result
        ) => T.GetPushConstantBlock(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<ReflectBlockVariable> GetPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<ReflectResult> p_result
        ) => T.GetPushConstantBlock(p_module, index, p_result);

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult GetShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        ) => T.GetShaderModule(size, p_code, p_module);

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReflectResult GetShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        ) => T.GetShaderModule(size, p_code, p_module);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> SourceLanguage(SpvSourceLanguage_ source_lang) =>
            T.SourceLanguage(source_lang);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* SourceLanguageRaw(SpvSourceLanguage_ source_lang) =>
            T.SourceLanguageRaw(source_lang);
    }

    public partial class ThisThread
    {
        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* BlockVariableTypeName(ReflectBlockVariable* p_var) =>
            Underlying.Value!.BlockVariableTypeName(p_var);

        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> BlockVariableTypeName(Ref<ReflectBlockVariable> p_var)
        {
            fixed (ReflectBlockVariable* __dsl_p_var = p_var)
            {
                return (sbyte*)BlockVariableTypeName(__dsl_p_var);
            }
        }

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorBindingNumber(
            ReflectShaderModule* p_module,
            ReflectDescriptorBinding* p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        ) =>
            Underlying.Value!.ChangeDescriptorBindingNumber(
                p_module,
                p_descriptor_binding,
                new_binding_number,
                optional_new_set_number
            );

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorBindingNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorBinding> p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        )
        {
            fixed (ReflectDescriptorBinding* __dsl_p_descriptor_binding = p_descriptor_binding)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeDescriptorBindingNumber(
                    __dsl_p_module,
                    __dsl_p_descriptor_binding,
                    new_binding_number,
                    optional_new_set_number
                );
            }
        }

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorBindingNumbers(
            ReflectShaderModule* p_module,
            ReflectDescriptorBinding* p_binding,
            uint new_binding_number,
            uint new_set_number
        ) =>
            Underlying.Value!.ChangeDescriptorBindingNumbers(
                p_module,
                p_binding,
                new_binding_number,
                new_set_number
            );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorBindingNumbers(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorBinding> p_binding,
            uint new_binding_number,
            uint new_set_number
        )
        {
            fixed (ReflectDescriptorBinding* __dsl_p_binding = p_binding)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeDescriptorBindingNumbers(
                    __dsl_p_module,
                    __dsl_p_binding,
                    new_binding_number,
                    new_set_number
                );
            }
        }

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorSetNumber(
            ReflectShaderModule* p_module,
            ReflectDescriptorSet* p_set,
            uint new_set_number
        ) => Underlying.Value!.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeDescriptorSetNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorSet> p_set,
            uint new_set_number
        )
        {
            fixed (ReflectDescriptorSet* __dsl_p_set = p_set)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeDescriptorSetNumber(
                    __dsl_p_module,
                    __dsl_p_set,
                    new_set_number
                );
            }
        }

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeInputVariableLocation(
            ReflectShaderModule* p_module,
            ReflectInterfaceVariable* p_input_variable,
            uint new_location
        ) =>
            Underlying.Value!.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeInputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectInterfaceVariable> p_input_variable,
            uint new_location
        )
        {
            fixed (ReflectInterfaceVariable* __dsl_p_input_variable = p_input_variable)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeInputVariableLocation(
                    __dsl_p_module,
                    __dsl_p_input_variable,
                    new_location
                );
            }
        }

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeOutputVariableLocation(
            ReflectShaderModule* p_module,
            ReflectInterfaceVariable* p_output_variable,
            uint new_location
        ) =>
            Underlying.Value!.ChangeOutputVariableLocation(
                p_module,
                p_output_variable,
                new_location
            );

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult ChangeOutputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectInterfaceVariable> p_output_variable,
            uint new_location
        )
        {
            fixed (ReflectInterfaceVariable* __dsl_p_output_variable = p_output_variable)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)ChangeOutputVariableLocation(
                    __dsl_p_module,
                    __dsl_p_output_variable,
                    new_location
                );
            }
        }

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult CreateShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        ) => Underlying.Value!.CreateShaderModule(size, p_code, p_module);

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult CreateShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (ReflectResult)CreateShaderModule(size, __dsl_p_code, __dsl_p_module);
            }
        }

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult CreateShaderModule2(
            uint flags,
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        ) => Underlying.Value!.CreateShaderModule2(flags, size, p_code, p_module);

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult CreateShaderModule2(
            uint flags,
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (ReflectResult)CreateShaderModule2(
                    flags,
                    size,
                    __dsl_p_code,
                    __dsl_p_module
                );
            }
        }

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DestroyShaderModule(ReflectShaderModule* p_module) =>
            Underlying.Value!.DestroyShaderModule(p_module);

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DestroyShaderModule(Ref<ReflectShaderModule> p_module)
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                DestroyShaderModule(__dsl_p_module);
            }
        }

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateDescriptorBindings(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectDescriptorBinding** pp_bindings
        ) => Underlying.Value!.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorBinding> pp_bindings
        )
        {
            fixed (ReflectDescriptorBinding** __dsl_pp_bindings = pp_bindings)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateDescriptorBindings(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_bindings
                );
            }
        }

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateDescriptorSets(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectDescriptorSet** pp_sets
        ) => Underlying.Value!.EnumerateDescriptorSets(p_module, p_count, pp_sets);

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorSet> pp_sets
        )
        {
            fixed (ReflectDescriptorSet** __dsl_pp_sets = pp_sets)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateDescriptorSets(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_sets
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointDescriptorBindings(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectDescriptorBinding** pp_bindings
        ) =>
            Underlying.Value!.EnumerateEntryPointDescriptorBindings(
                p_module,
                entry_point,
                p_count,
                pp_bindings
            );

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorBinding> pp_bindings
        )
        {
            fixed (ReflectDescriptorBinding** __dsl_pp_bindings = pp_bindings)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointDescriptorBindings(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_bindings
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointDescriptorSets(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectDescriptorSet** pp_sets
        ) =>
            Underlying.Value!.EnumerateEntryPointDescriptorSets(
                p_module,
                entry_point,
                p_count,
                pp_sets
            );

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorSet> pp_sets
        )
        {
            fixed (ReflectDescriptorSet** __dsl_pp_sets = pp_sets)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointDescriptorSets(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_sets
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointInputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) =>
            Underlying.Value!.EnumerateEntryPointInputVariables(
                p_module,
                entry_point,
                p_count,
                pp_variables
            );

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointInputVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointInterfaceVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) =>
            Underlying.Value!.EnumerateEntryPointInterfaceVariables(
                p_module,
                entry_point,
                p_count,
                pp_variables
            );

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointInterfaceVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointOutputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) =>
            Underlying.Value!.EnumerateEntryPointOutputVariables(
                p_module,
                entry_point,
                p_count,
                pp_variables
            );

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointOutputVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointPushConstantBlocks(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        ) =>
            Underlying.Value!.EnumerateEntryPointPushConstantBlocks(
                p_module,
                entry_point,
                p_count,
                pp_blocks
            );

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateEntryPointPushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        )
        {
            fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateEntryPointPushConstantBlocks(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
            }
        }

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateInputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => Underlying.Value!.EnumerateInputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateInputVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateInterfaceVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => Underlying.Value!.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateInterfaceVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateOutputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        ) => Underlying.Value!.EnumerateOutputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        )
        {
            fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateOutputVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
            }
        }

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumeratePushConstantBlocks(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        ) => Underlying.Value!.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumeratePushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        )
        {
            fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumeratePushConstantBlocks(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
            }
        }

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumeratePushConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        ) => Underlying.Value!.EnumeratePushConstants(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumeratePushConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        )
        {
            fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumeratePushConstants(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
            }
        }

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateSpecializationConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectSpecializationConstant** pp_constants
        ) => Underlying.Value!.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult EnumerateSpecializationConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectSpecializationConstant> pp_constants
        )
        {
            fixed (ReflectSpecializationConstant** __dsl_pp_constants = pp_constants)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectResult)EnumerateSpecializationConstants(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_constants
                );
            }
        }

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint* GetCode(ReflectShaderModule* p_module) =>
            Underlying.Value!.GetCode(p_module);

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<uint> GetCode(Ref<ReflectShaderModule> p_module)
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (uint*)GetCode(__dsl_p_module);
            }
        }

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetCodeSize(ReflectShaderModule* p_module) =>
            Underlying.Value!.GetCodeSize(p_module);

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint GetCodeSize(Ref<ReflectShaderModule> p_module)
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (uint)GetCodeSize(__dsl_p_module);
            }
        }

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectDescriptorBinding* GetDescriptorBinding(
            ReflectShaderModule* p_module,
            uint binding_number,
            uint set_number,
            ReflectResult* p_result
        ) => Underlying.Value!.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectDescriptorBinding> GetDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            uint binding_number,
            uint set_number,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectDescriptorBinding*)GetDescriptorBinding(
                    __dsl_p_module,
                    binding_number,
                    set_number,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectDescriptorSet* GetDescriptorSet(
            ReflectShaderModule* p_module,
            uint set_number,
            ReflectResult* p_result
        ) => Underlying.Value!.GetDescriptorSet(p_module, set_number, p_result);

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectDescriptorSet> GetDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            uint set_number,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectDescriptorSet*)GetDescriptorSet(
                    __dsl_p_module,
                    set_number,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectEntryPoint* GetEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        ) => Underlying.Value!.GetEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectEntryPoint> GetEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        )
        {
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectEntryPoint*)GetEntryPoint(__dsl_p_module, __dsl_entry_point);
            }
        }

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectDescriptorBinding* GetEntryPointDescriptorBinding(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint binding_number,
            uint set_number,
            ReflectResult* p_result
        ) =>
            Underlying.Value!.GetEntryPointDescriptorBinding(
                p_module,
                entry_point,
                binding_number,
                set_number,
                p_result
            );

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectDescriptorBinding> GetEntryPointDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint binding_number,
            uint set_number,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectDescriptorBinding*)GetEntryPointDescriptorBinding(
                    __dsl_p_module,
                    __dsl_entry_point,
                    binding_number,
                    set_number,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectDescriptorSet* GetEntryPointDescriptorSet(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint set_number,
            ReflectResult* p_result
        ) =>
            Underlying.Value!.GetEntryPointDescriptorSet(
                p_module,
                entry_point,
                set_number,
                p_result
            );

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectDescriptorSet> GetEntryPointDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint set_number,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectDescriptorSet*)GetEntryPointDescriptorSet(
                    __dsl_p_module,
                    __dsl_entry_point,
                    set_number,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetEntryPointInputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            ReflectResult* p_result
        ) =>
            Underlying.Value!.GetEntryPointInputVariableByLocation(
                p_module,
                entry_point,
                location,
                p_result
            );

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetEntryPointInputVariableByLocation(
                    __dsl_p_module,
                    __dsl_entry_point,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetEntryPointInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            ReflectResult* p_result
        ) =>
            Underlying.Value!.GetEntryPointInputVariableBySemantic(
                p_module,
                entry_point,
                semantic,
                p_result
            );

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetEntryPointInputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetEntryPointOutputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            ReflectResult* p_result
        ) =>
            Underlying.Value!.GetEntryPointOutputVariableByLocation(
                p_module,
                entry_point,
                location,
                p_result
            );

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetEntryPointOutputVariableByLocation(
                    __dsl_p_module,
                    __dsl_entry_point,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetEntryPointOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            ReflectResult* p_result
        ) =>
            Underlying.Value!.GetEntryPointOutputVariableBySemantic(
                p_module,
                entry_point,
                semantic,
                p_result
            );

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetEntryPointOutputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectBlockVariable* GetEntryPointPushConstantBlock(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            ReflectResult* p_result
        ) => Underlying.Value!.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectBlockVariable> GetEntryPointPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectBlockVariable*)GetEntryPointPushConstantBlock(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetInputVariable(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        ) => Underlying.Value!.GetInputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetInputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetInputVariable(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetInputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        ) => Underlying.Value!.GetInputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetInputVariableByLocation(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            ReflectResult* p_result
        ) => Underlying.Value!.GetInputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetInputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetOutputVariable(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        ) => Underlying.Value!.GetOutputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetOutputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetOutputVariable(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetOutputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        ) => Underlying.Value!.GetOutputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetOutputVariableByLocation(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectInterfaceVariable* GetOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            ReflectResult* p_result
        ) => Underlying.Value!.GetOutputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectInterfaceVariable> GetOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectInterfaceVariable*)GetOutputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectBlockVariable* GetPushConstant(
            ReflectShaderModule* p_module,
            uint index,
            ReflectResult* p_result
        ) => Underlying.Value!.GetPushConstant(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectBlockVariable> GetPushConstant(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectBlockVariable*)GetPushConstant(
                    __dsl_p_module,
                    index,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectBlockVariable* GetPushConstantBlock(
            ReflectShaderModule* p_module,
            uint index,
            ReflectResult* p_result
        ) => Underlying.Value!.GetPushConstantBlock(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<ReflectBlockVariable> GetPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<ReflectResult> p_result
        )
        {
            fixed (ReflectResult* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (ReflectBlockVariable*)GetPushConstantBlock(
                    __dsl_p_module,
                    index,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult GetShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        ) => Underlying.Value!.GetShaderModule(size, p_code, p_module);

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReflectResult GetShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (ReflectResult)GetShaderModule(size, __dsl_p_code, __dsl_p_module);
            }
        }

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> SourceLanguage(SpvSourceLanguage_ source_lang) =>
            Underlying.Value!.SourceLanguage(source_lang);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* SourceLanguageRaw(SpvSourceLanguage_ source_lang) =>
            Underlying.Value!.SourceLanguageRaw(source_lang);
    }

    [NativeName("SPV_REFLECT_MAX_ARRAY_DIMS")]
    public const uint MaxArrayDims = 32;

    [NativeName("SPV_REFLECT_MAX_DESCRIPTOR_SETS")]
    public const uint MaxDescriptorSets = 64;

    [NativeName("SPV_REFLECT_BINDING_NUMBER_DONT_CHANGE")]
    public const int BindingNumberDontChange = ~0;

    [NativeName("SPV_REFLECT_SET_NUMBER_DONT_CHANGE")]
    public const int SetNumberDontChange = ~0;

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* IReflect.BlockVariableTypeName(ReflectBlockVariable* p_var) =>
        (
            (delegate* unmanaged<ReflectBlockVariable*, sbyte*>)(
                _slots[0] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[0] = nativeContext.LoadFunction(
                        "spvReflectBlockVariableTypeName",
                        "spirv-reflect"
                    )
            )
        )(p_var);

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* BlockVariableTypeName(ReflectBlockVariable* p_var) =>
        DllImport.BlockVariableTypeName(p_var);

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> IReflect.BlockVariableTypeName(Ref<ReflectBlockVariable> p_var)
    {
        fixed (ReflectBlockVariable* __dsl_p_var = p_var)
        {
            return (sbyte*)((IReflect)this).BlockVariableTypeName(__dsl_p_var);
        }
    }

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> BlockVariableTypeName(Ref<ReflectBlockVariable> p_var) =>
        DllImport.BlockVariableTypeName(p_var);

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeDescriptorBindingNumber(
        ReflectShaderModule* p_module,
        ReflectDescriptorBinding* p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                ReflectDescriptorBinding*,
                uint,
                uint,
                ReflectResult>)(
                _slots[1] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[1] = nativeContext.LoadFunction(
                        "spvReflectChangeDescriptorBindingNumber",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_descriptor_binding, new_binding_number, optional_new_set_number);

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeDescriptorBindingNumber(
        ReflectShaderModule* p_module,
        ReflectDescriptorBinding* p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    ) =>
        DllImport.ChangeDescriptorBindingNumber(
            p_module,
            p_descriptor_binding,
            new_binding_number,
            optional_new_set_number
        );

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeDescriptorBindingNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorBinding> p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    )
    {
        fixed (ReflectDescriptorBinding* __dsl_p_descriptor_binding = p_descriptor_binding)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).ChangeDescriptorBindingNumber(
                    __dsl_p_module,
                    __dsl_p_descriptor_binding,
                    new_binding_number,
                    optional_new_set_number
                );
        }
    }

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeDescriptorBindingNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorBinding> p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    ) =>
        DllImport.ChangeDescriptorBindingNumber(
            p_module,
            p_descriptor_binding,
            new_binding_number,
            optional_new_set_number
        );

    [NativeName("spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeDescriptorBindingNumbers(
        ReflectShaderModule* p_module,
        ReflectDescriptorBinding* p_binding,
        uint new_binding_number,
        uint new_set_number
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                ReflectDescriptorBinding*,
                uint,
                uint,
                ReflectResult>)(
                _slots[2] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[2] = nativeContext.LoadFunction(
                        "spvReflectChangeDescriptorBindingNumbers",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_binding, new_binding_number, new_set_number);

    [NativeName("spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeDescriptorBindingNumbers(
        ReflectShaderModule* p_module,
        ReflectDescriptorBinding* p_binding,
        uint new_binding_number,
        uint new_set_number
    ) =>
        DllImport.ChangeDescriptorBindingNumbers(
            p_module,
            p_binding,
            new_binding_number,
            new_set_number
        );

    [NativeName("spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeDescriptorBindingNumbers(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorBinding> p_binding,
        uint new_binding_number,
        uint new_set_number
    )
    {
        fixed (ReflectDescriptorBinding* __dsl_p_binding = p_binding)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).ChangeDescriptorBindingNumbers(
                    __dsl_p_module,
                    __dsl_p_binding,
                    new_binding_number,
                    new_set_number
                );
        }
    }

    [NativeName("spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeDescriptorBindingNumbers(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorBinding> p_binding,
        uint new_binding_number,
        uint new_set_number
    ) =>
        DllImport.ChangeDescriptorBindingNumbers(
            p_module,
            p_binding,
            new_binding_number,
            new_set_number
        );

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeDescriptorSetNumber(
        ReflectShaderModule* p_module,
        ReflectDescriptorSet* p_set,
        uint new_set_number
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, ReflectDescriptorSet*, uint, ReflectResult>)(
                _slots[3] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[3] = nativeContext.LoadFunction(
                        "spvReflectChangeDescriptorSetNumber",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_set, new_set_number);

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeDescriptorSetNumber(
        ReflectShaderModule* p_module,
        ReflectDescriptorSet* p_set,
        uint new_set_number
    ) => DllImport.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeDescriptorSetNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorSet> p_set,
        uint new_set_number
    )
    {
        fixed (ReflectDescriptorSet* __dsl_p_set = p_set)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).ChangeDescriptorSetNumber(
                    __dsl_p_module,
                    __dsl_p_set,
                    new_set_number
                );
        }
    }

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeDescriptorSetNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorSet> p_set,
        uint new_set_number
    ) => DllImport.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeInputVariableLocation(
        ReflectShaderModule* p_module,
        ReflectInterfaceVariable* p_input_variable,
        uint new_location
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                ReflectInterfaceVariable*,
                uint,
                ReflectResult>)(
                _slots[4] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[4] = nativeContext.LoadFunction(
                        "spvReflectChangeInputVariableLocation",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_input_variable, new_location);

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeInputVariableLocation(
        ReflectShaderModule* p_module,
        ReflectInterfaceVariable* p_input_variable,
        uint new_location
    ) => DllImport.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeInputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectInterfaceVariable> p_input_variable,
        uint new_location
    )
    {
        fixed (ReflectInterfaceVariable* __dsl_p_input_variable = p_input_variable)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).ChangeInputVariableLocation(
                    __dsl_p_module,
                    __dsl_p_input_variable,
                    new_location
                );
        }
    }

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeInputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectInterfaceVariable> p_input_variable,
        uint new_location
    ) => DllImport.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeOutputVariableLocation(
        ReflectShaderModule* p_module,
        ReflectInterfaceVariable* p_output_variable,
        uint new_location
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                ReflectInterfaceVariable*,
                uint,
                ReflectResult>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction(
                        "spvReflectChangeOutputVariableLocation",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_output_variable, new_location);

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeOutputVariableLocation(
        ReflectShaderModule* p_module,
        ReflectInterfaceVariable* p_output_variable,
        uint new_location
    ) => DllImport.ChangeOutputVariableLocation(p_module, p_output_variable, new_location);

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.ChangeOutputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectInterfaceVariable> p_output_variable,
        uint new_location
    )
    {
        fixed (ReflectInterfaceVariable* __dsl_p_output_variable = p_output_variable)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).ChangeOutputVariableLocation(
                    __dsl_p_module,
                    __dsl_p_output_variable,
                    new_location
                );
        }
    }

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult ChangeOutputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectInterfaceVariable> p_output_variable,
        uint new_location
    ) => DllImport.ChangeOutputVariableLocation(p_module, p_output_variable, new_location);

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.CreateShaderModule(
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) =>
        (
            (delegate* unmanaged<nuint, void*, ReflectShaderModule*, ReflectResult>)(
                _slots[6] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[6] = nativeContext.LoadFunction(
                        "spvReflectCreateShaderModule",
                        "spirv-reflect"
                    )
            )
        )(size, p_code, p_module);

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult CreateShaderModule(
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) => DllImport.CreateShaderModule(size, p_code, p_module);

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.CreateShaderModule(
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    )
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        fixed (void* __dsl_p_code = p_code)
        {
            return (ReflectResult)
                ((IReflect)this).CreateShaderModule(size, __dsl_p_code, __dsl_p_module);
        }
    }

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult CreateShaderModule(
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    ) => DllImport.CreateShaderModule(size, p_code, p_module);

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.CreateShaderModule2(
        uint flags,
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) =>
        (
            (delegate* unmanaged<uint, nuint, void*, ReflectShaderModule*, ReflectResult>)(
                _slots[7] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[7] = nativeContext.LoadFunction(
                        "spvReflectCreateShaderModule2",
                        "spirv-reflect"
                    )
            )
        )(flags, size, p_code, p_module);

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult CreateShaderModule2(
        uint flags,
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) => DllImport.CreateShaderModule2(flags, size, p_code, p_module);

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.CreateShaderModule2(
        uint flags,
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    )
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        fixed (void* __dsl_p_code = p_code)
        {
            return (ReflectResult)
                ((IReflect)this).CreateShaderModule2(flags, size, __dsl_p_code, __dsl_p_module);
        }
    }

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult CreateShaderModule2(
        uint flags,
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    ) => DllImport.CreateShaderModule2(flags, size, p_code, p_module);

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IReflect.DestroyShaderModule(ReflectShaderModule* p_module) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, void>)(
                _slots[8] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[8] = nativeContext.LoadFunction(
                        "spvReflectDestroyShaderModule",
                        "spirv-reflect"
                    )
            )
        )(p_module);

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DestroyShaderModule(ReflectShaderModule* p_module) =>
        DllImport.DestroyShaderModule(p_module);

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IReflect.DestroyShaderModule(Ref<ReflectShaderModule> p_module)
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            ((IReflect)this).DestroyShaderModule(__dsl_p_module);
        }
    }

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DestroyShaderModule(Ref<ReflectShaderModule> p_module) =>
        DllImport.DestroyShaderModule(p_module);

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateDescriptorBindings(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectDescriptorBinding** pp_bindings
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint*,
                ReflectDescriptorBinding**,
                ReflectResult>)(
                _slots[9] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[9] = nativeContext.LoadFunction(
                        "spvReflectEnumerateDescriptorBindings",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_count, pp_bindings);

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateDescriptorBindings(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectDescriptorBinding** pp_bindings
    ) => DllImport.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorBinding> pp_bindings
    )
    {
        fixed (ReflectDescriptorBinding** __dsl_pp_bindings = pp_bindings)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateDescriptorBindings(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_bindings
                );
        }
    }

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorBinding> pp_bindings
    ) => DllImport.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateDescriptorSets(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectDescriptorSet** pp_sets
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint*,
                ReflectDescriptorSet**,
                ReflectResult>)(
                _slots[10] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[10] = nativeContext.LoadFunction(
                        "spvReflectEnumerateDescriptorSets",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_count, pp_sets);

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateDescriptorSets(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectDescriptorSet** pp_sets
    ) => DllImport.EnumerateDescriptorSets(p_module, p_count, pp_sets);

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorSet> pp_sets
    )
    {
        fixed (ReflectDescriptorSet** __dsl_pp_sets = pp_sets)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateDescriptorSets(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_sets
                );
        }
    }

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorSet> pp_sets
    ) => DllImport.EnumerateDescriptorSets(p_module, p_count, pp_sets);

    [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointDescriptorBindings(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectDescriptorBinding** pp_bindings
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint*,
                ReflectDescriptorBinding**,
                ReflectResult>)(
                _slots[11] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[11] = nativeContext.LoadFunction(
                        "spvReflectEnumerateEntryPointDescriptorBindings",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, p_count, pp_bindings);

    [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointDescriptorBindings(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectDescriptorBinding** pp_bindings
    ) =>
        DllImport.EnumerateEntryPointDescriptorBindings(
            p_module,
            entry_point,
            p_count,
            pp_bindings
        );

    [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorBinding> pp_bindings
    )
    {
        fixed (ReflectDescriptorBinding** __dsl_pp_bindings = pp_bindings)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateEntryPointDescriptorBindings(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_bindings
                );
        }
    }

    [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorBinding> pp_bindings
    ) =>
        DllImport.EnumerateEntryPointDescriptorBindings(
            p_module,
            entry_point,
            p_count,
            pp_bindings
        );

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointDescriptorSets(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectDescriptorSet** pp_sets
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint*,
                ReflectDescriptorSet**,
                ReflectResult>)(
                _slots[12] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[12] = nativeContext.LoadFunction(
                        "spvReflectEnumerateEntryPointDescriptorSets",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, p_count, pp_sets);

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointDescriptorSets(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectDescriptorSet** pp_sets
    ) => DllImport.EnumerateEntryPointDescriptorSets(p_module, entry_point, p_count, pp_sets);

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorSet> pp_sets
    )
    {
        fixed (ReflectDescriptorSet** __dsl_pp_sets = pp_sets)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateEntryPointDescriptorSets(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_sets
                );
        }
    }

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorSet> pp_sets
    ) => DllImport.EnumerateEntryPointDescriptorSets(p_module, entry_point, p_count, pp_sets);

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointInputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint*,
                ReflectInterfaceVariable**,
                ReflectResult>)(
                _slots[13] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[13] = nativeContext.LoadFunction(
                        "spvReflectEnumerateEntryPointInputVariables",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointInputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) => DllImport.EnumerateEntryPointInputVariables(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    )
    {
        fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateEntryPointInputVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    ) => DllImport.EnumerateEntryPointInputVariables(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointInterfaceVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint*,
                ReflectInterfaceVariable**,
                ReflectResult>)(
                _slots[14] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[14] = nativeContext.LoadFunction(
                        "spvReflectEnumerateEntryPointInterfaceVariables",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointInterfaceVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) =>
        DllImport.EnumerateEntryPointInterfaceVariables(
            p_module,
            entry_point,
            p_count,
            pp_variables
        );

    [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    )
    {
        fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateEntryPointInterfaceVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    ) =>
        DllImport.EnumerateEntryPointInterfaceVariables(
            p_module,
            entry_point,
            p_count,
            pp_variables
        );

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointOutputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint*,
                ReflectInterfaceVariable**,
                ReflectResult>)(
                _slots[15] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[15] = nativeContext.LoadFunction(
                        "spvReflectEnumerateEntryPointOutputVariables",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointOutputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) => DllImport.EnumerateEntryPointOutputVariables(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    )
    {
        fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateEntryPointOutputVariables(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    ) => DllImport.EnumerateEntryPointOutputVariables(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointPushConstantBlocks(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectBlockVariable** pp_blocks
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint*,
                ReflectBlockVariable**,
                ReflectResult>)(
                _slots[16] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[16] = nativeContext.LoadFunction(
                        "spvReflectEnumerateEntryPointPushConstantBlocks",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, p_count, pp_blocks);

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointPushConstantBlocks(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectBlockVariable** pp_blocks
    ) => DllImport.EnumerateEntryPointPushConstantBlocks(p_module, entry_point, p_count, pp_blocks);

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateEntryPointPushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    )
    {
        fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateEntryPointPushConstantBlocks(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
        }
    }

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateEntryPointPushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    ) => DllImport.EnumerateEntryPointPushConstantBlocks(p_module, entry_point, p_count, pp_blocks);

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateInputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint*,
                ReflectInterfaceVariable**,
                ReflectResult>)(
                _slots[17] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[17] = nativeContext.LoadFunction(
                        "spvReflectEnumerateInputVariables",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateInputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) => DllImport.EnumerateInputVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    )
    {
        fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateInputVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    ) => DllImport.EnumerateInputVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateInterfaceVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint*,
                ReflectInterfaceVariable**,
                ReflectResult>)(
                _slots[18] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[18] = nativeContext.LoadFunction(
                        "spvReflectEnumerateInterfaceVariables",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateInterfaceVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) => DllImport.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    )
    {
        fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateInterfaceVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    ) => DllImport.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateOutputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint*,
                ReflectInterfaceVariable**,
                ReflectResult>)(
                _slots[19] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[19] = nativeContext.LoadFunction(
                        "spvReflectEnumerateOutputVariables",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateOutputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    ) => DllImport.EnumerateOutputVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    )
    {
        fixed (ReflectInterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateOutputVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    ) => DllImport.EnumerateOutputVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumeratePushConstantBlocks(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectBlockVariable** pp_blocks
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint*,
                ReflectBlockVariable**,
                ReflectResult>)(
                _slots[20] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[20] = nativeContext.LoadFunction(
                        "spvReflectEnumeratePushConstantBlocks",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumeratePushConstantBlocks(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectBlockVariable** pp_blocks
    ) => DllImport.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumeratePushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    )
    {
        fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumeratePushConstantBlocks(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
        }
    }

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumeratePushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    ) => DllImport.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumeratePushConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectBlockVariable** pp_blocks
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint*,
                ReflectBlockVariable**,
                ReflectResult>)(
                _slots[21] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[21] = nativeContext.LoadFunction(
                        "spvReflectEnumeratePushConstants",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumeratePushConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectBlockVariable** pp_blocks
    ) => DllImport.EnumeratePushConstants(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumeratePushConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    )
    {
        fixed (ReflectBlockVariable** __dsl_pp_blocks = pp_blocks)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumeratePushConstants(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
        }
    }

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumeratePushConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    ) => DllImport.EnumeratePushConstants(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateSpecializationConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectSpecializationConstant** pp_constants
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint*,
                ReflectSpecializationConstant**,
                ReflectResult>)(
                _slots[22] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[22] = nativeContext.LoadFunction(
                        "spvReflectEnumerateSpecializationConstants",
                        "spirv-reflect"
                    )
            )
        )(p_module, p_count, pp_constants);

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateSpecializationConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectSpecializationConstant** pp_constants
    ) => DllImport.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.EnumerateSpecializationConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectSpecializationConstant> pp_constants
    )
    {
        fixed (ReflectSpecializationConstant** __dsl_pp_constants = pp_constants)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectResult)
                ((IReflect)this).EnumerateSpecializationConstants(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_constants
                );
        }
    }

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult EnumerateSpecializationConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectSpecializationConstant> pp_constants
    ) => DllImport.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint* IReflect.GetCode(ReflectShaderModule* p_module) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*>)(
                _slots[23] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[23] = nativeContext.LoadFunction("spvReflectGetCode", "spirv-reflect")
            )
        )(p_module);

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint* GetCode(ReflectShaderModule* p_module) => DllImport.GetCode(p_module);

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<uint> IReflect.GetCode(Ref<ReflectShaderModule> p_module)
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (uint*)((IReflect)this).GetCode(__dsl_p_module);
        }
    }

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<uint> GetCode(Ref<ReflectShaderModule> p_module) =>
        DllImport.GetCode(p_module);

    [NativeName("spvReflectGetCodeSize")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IReflect.GetCodeSize(ReflectShaderModule* p_module) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint>)(
                _slots[24] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[24] = nativeContext.LoadFunction(
                        "spvReflectGetCodeSize",
                        "spirv-reflect"
                    )
            )
        )(p_module);

    [NativeName("spvReflectGetCodeSize")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetCodeSize(ReflectShaderModule* p_module) =>
        DllImport.GetCodeSize(p_module);

    [NativeName("spvReflectGetCodeSize")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IReflect.GetCodeSize(Ref<ReflectShaderModule> p_module)
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (uint)((IReflect)this).GetCodeSize(__dsl_p_module);
        }
    }

    [NativeName("spvReflectGetCodeSize")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint GetCodeSize(Ref<ReflectShaderModule> p_module) =>
        DllImport.GetCodeSize(p_module);

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectDescriptorBinding* IReflect.GetDescriptorBinding(
        ReflectShaderModule* p_module,
        uint binding_number,
        uint set_number,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint,
                uint,
                ReflectResult*,
                ReflectDescriptorBinding*>)(
                _slots[25] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[25] = nativeContext.LoadFunction(
                        "spvReflectGetDescriptorBinding",
                        "spirv-reflect"
                    )
            )
        )(p_module, binding_number, set_number, p_result);

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectDescriptorBinding* GetDescriptorBinding(
        ReflectShaderModule* p_module,
        uint binding_number,
        uint set_number,
        ReflectResult* p_result
    ) => DllImport.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectDescriptorBinding> IReflect.GetDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        uint binding_number,
        uint set_number,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectDescriptorBinding*)
                ((IReflect)this).GetDescriptorBinding(
                    __dsl_p_module,
                    binding_number,
                    set_number,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectDescriptorBinding> GetDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        uint binding_number,
        uint set_number,
        Ref<ReflectResult> p_result
    ) => DllImport.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectDescriptorSet* IReflect.GetDescriptorSet(
        ReflectShaderModule* p_module,
        uint set_number,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint,
                ReflectResult*,
                ReflectDescriptorSet*>)(
                _slots[26] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[26] = nativeContext.LoadFunction(
                        "spvReflectGetDescriptorSet",
                        "spirv-reflect"
                    )
            )
        )(p_module, set_number, p_result);

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectDescriptorSet* GetDescriptorSet(
        ReflectShaderModule* p_module,
        uint set_number,
        ReflectResult* p_result
    ) => DllImport.GetDescriptorSet(p_module, set_number, p_result);

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectDescriptorSet> IReflect.GetDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        uint set_number,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectDescriptorSet*)
                ((IReflect)this).GetDescriptorSet(__dsl_p_module, set_number, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectDescriptorSet> GetDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        uint set_number,
        Ref<ReflectResult> p_result
    ) => DllImport.GetDescriptorSet(p_module, set_number, p_result);

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectEntryPoint* IReflect.GetEntryPoint(ReflectShaderModule* p_module, sbyte* entry_point) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, ReflectEntryPoint*>)(
                _slots[27] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[27] = nativeContext.LoadFunction(
                        "spvReflectGetEntryPoint",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point);

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectEntryPoint* GetEntryPoint(
        ReflectShaderModule* p_module,
        sbyte* entry_point
    ) => DllImport.GetEntryPoint(p_module, entry_point);

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectEntryPoint> IReflect.GetEntryPoint(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point
    )
    {
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectEntryPoint*)
                ((IReflect)this).GetEntryPoint(__dsl_p_module, __dsl_entry_point);
        }
    }

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectEntryPoint> GetEntryPoint(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point
    ) => DllImport.GetEntryPoint(p_module, entry_point);

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectDescriptorBinding* IReflect.GetEntryPointDescriptorBinding(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint binding_number,
        uint set_number,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint,
                uint,
                ReflectResult*,
                ReflectDescriptorBinding*>)(
                _slots[28] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[28] = nativeContext.LoadFunction(
                        "spvReflectGetEntryPointDescriptorBinding",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, binding_number, set_number, p_result);

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectDescriptorBinding* GetEntryPointDescriptorBinding(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint binding_number,
        uint set_number,
        ReflectResult* p_result
    ) =>
        DllImport.GetEntryPointDescriptorBinding(
            p_module,
            entry_point,
            binding_number,
            set_number,
            p_result
        );

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectDescriptorBinding> IReflect.GetEntryPointDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint binding_number,
        uint set_number,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectDescriptorBinding*)
                ((IReflect)this).GetEntryPointDescriptorBinding(
                    __dsl_p_module,
                    __dsl_entry_point,
                    binding_number,
                    set_number,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectDescriptorBinding> GetEntryPointDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint binding_number,
        uint set_number,
        Ref<ReflectResult> p_result
    ) =>
        DllImport.GetEntryPointDescriptorBinding(
            p_module,
            entry_point,
            binding_number,
            set_number,
            p_result
        );

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectDescriptorSet* IReflect.GetEntryPointDescriptorSet(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint set_number,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint,
                ReflectResult*,
                ReflectDescriptorSet*>)(
                _slots[29] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[29] = nativeContext.LoadFunction(
                        "spvReflectGetEntryPointDescriptorSet",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, set_number, p_result);

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectDescriptorSet* GetEntryPointDescriptorSet(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint set_number,
        ReflectResult* p_result
    ) => DllImport.GetEntryPointDescriptorSet(p_module, entry_point, set_number, p_result);

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectDescriptorSet> IReflect.GetEntryPointDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint set_number,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectDescriptorSet*)
                ((IReflect)this).GetEntryPointDescriptorSet(
                    __dsl_p_module,
                    __dsl_entry_point,
                    set_number,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectDescriptorSet> GetEntryPointDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint set_number,
        Ref<ReflectResult> p_result
    ) => DllImport.GetEntryPointDescriptorSet(p_module, entry_point, set_number, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetEntryPointInputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[30] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[30] = nativeContext.LoadFunction(
                        "spvReflectGetEntryPointInputVariableByLocation",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetEntryPointInputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        ReflectResult* p_result
    ) => DllImport.GetEntryPointInputVariableByLocation(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetEntryPointInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetEntryPointInputVariableByLocation(
                    __dsl_p_module,
                    __dsl_entry_point,
                    location,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<ReflectResult> p_result
    ) => DllImport.GetEntryPointInputVariableByLocation(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetEntryPointInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                sbyte*,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[31] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[31] = nativeContext.LoadFunction(
                        "spvReflectGetEntryPointInputVariableBySemantic",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetEntryPointInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        ReflectResult* p_result
    ) => DllImport.GetEntryPointInputVariableBySemantic(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetEntryPointInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_semantic = semantic)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetEntryPointInputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_semantic,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    ) => DllImport.GetEntryPointInputVariableBySemantic(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetEntryPointOutputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[32] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[32] = nativeContext.LoadFunction(
                        "spvReflectGetEntryPointOutputVariableByLocation",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetEntryPointOutputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        ReflectResult* p_result
    ) => DllImport.GetEntryPointOutputVariableByLocation(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetEntryPointOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetEntryPointOutputVariableByLocation(
                    __dsl_p_module,
                    __dsl_entry_point,
                    location,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<ReflectResult> p_result
    ) => DllImport.GetEntryPointOutputVariableByLocation(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetEntryPointOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                sbyte*,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[33] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[33] = nativeContext.LoadFunction(
                        "spvReflectGetEntryPointOutputVariableBySemantic",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetEntryPointOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        ReflectResult* p_result
    ) => DllImport.GetEntryPointOutputVariableBySemantic(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetEntryPointOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_semantic = semantic)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetEntryPointOutputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_semantic,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    ) => DllImport.GetEntryPointOutputVariableBySemantic(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectBlockVariable* IReflect.GetEntryPointPushConstantBlock(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                ReflectResult*,
                ReflectBlockVariable*>)(
                _slots[34] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[34] = nativeContext.LoadFunction(
                        "spvReflectGetEntryPointPushConstantBlock",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point, p_result);

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectBlockVariable* GetEntryPointPushConstantBlock(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        ReflectResult* p_result
    ) => DllImport.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectBlockVariable> IReflect.GetEntryPointPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectBlockVariable*)
                ((IReflect)this).GetEntryPointPushConstantBlock(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectBlockVariable> GetEntryPointPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<ReflectResult> p_result
    ) => DllImport.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetInputVariable(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[35] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[35] = nativeContext.LoadFunction(
                        "spvReflectGetInputVariable",
                        "spirv-reflect"
                    )
            )
        )(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetInputVariable(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    ) => DllImport.GetInputVariable(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetInputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetInputVariable(__dsl_p_module, location, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetInputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    ) => DllImport.GetInputVariable(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetInputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[36] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[36] = nativeContext.LoadFunction(
                        "spvReflectGetInputVariableByLocation",
                        "spirv-reflect"
                    )
            )
        )(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetInputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    ) => DllImport.GetInputVariableByLocation(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetInputVariableByLocation(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    ) => DllImport.GetInputVariableByLocation(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[37] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[37] = nativeContext.LoadFunction(
                        "spvReflectGetInputVariableBySemantic",
                        "spirv-reflect"
                    )
            )
        )(p_module, semantic, p_result);

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        ReflectResult* p_result
    ) => DllImport.GetInputVariableBySemantic(p_module, semantic, p_result);

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_semantic = semantic)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetInputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    ) => DllImport.GetInputVariableBySemantic(p_module, semantic, p_result);

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetOutputVariable(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[38] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[38] = nativeContext.LoadFunction(
                        "spvReflectGetOutputVariable",
                        "spirv-reflect"
                    )
            )
        )(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetOutputVariable(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    ) => DllImport.GetOutputVariable(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetOutputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetOutputVariable(__dsl_p_module, location, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetOutputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    ) => DllImport.GetOutputVariable(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetOutputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[39] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[39] = nativeContext.LoadFunction(
                        "spvReflectGetOutputVariableByLocation",
                        "spirv-reflect"
                    )
            )
        )(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetOutputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    ) => DllImport.GetOutputVariableByLocation(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetOutputVariableByLocation(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    ) => DllImport.GetOutputVariableByLocation(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectInterfaceVariable* IReflect.GetOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                ReflectResult*,
                ReflectInterfaceVariable*>)(
                _slots[40] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[40] = nativeContext.LoadFunction(
                        "spvReflectGetOutputVariableBySemantic",
                        "spirv-reflect"
                    )
            )
        )(p_module, semantic, p_result);

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectInterfaceVariable* GetOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        ReflectResult* p_result
    ) => DllImport.GetOutputVariableBySemantic(p_module, semantic, p_result);

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectInterfaceVariable> IReflect.GetOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_semantic = semantic)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectInterfaceVariable*)
                ((IReflect)this).GetOutputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectInterfaceVariable> GetOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    ) => DllImport.GetOutputVariableBySemantic(p_module, semantic, p_result);

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectBlockVariable* IReflect.GetPushConstant(
        ReflectShaderModule* p_module,
        uint index,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint,
                ReflectResult*,
                ReflectBlockVariable*>)(
                _slots[41] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[41] = nativeContext.LoadFunction(
                        "spvReflectGetPushConstant",
                        "spirv-reflect"
                    )
            )
        )(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectBlockVariable* GetPushConstant(
        ReflectShaderModule* p_module,
        uint index,
        ReflectResult* p_result
    ) => DllImport.GetPushConstant(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectBlockVariable> IReflect.GetPushConstant(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectBlockVariable*)
                ((IReflect)this).GetPushConstant(__dsl_p_module, index, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectBlockVariable> GetPushConstant(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<ReflectResult> p_result
    ) => DllImport.GetPushConstant(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectBlockVariable* IReflect.GetPushConstantBlock(
        ReflectShaderModule* p_module,
        uint index,
        ReflectResult* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                uint,
                ReflectResult*,
                ReflectBlockVariable*>)(
                _slots[42] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[42] = nativeContext.LoadFunction(
                        "spvReflectGetPushConstantBlock",
                        "spirv-reflect"
                    )
            )
        )(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectBlockVariable* GetPushConstantBlock(
        ReflectShaderModule* p_module,
        uint index,
        ReflectResult* p_result
    ) => DllImport.GetPushConstantBlock(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<ReflectBlockVariable> IReflect.GetPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<ReflectResult> p_result
    )
    {
        fixed (ReflectResult* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (ReflectBlockVariable*)
                ((IReflect)this).GetPushConstantBlock(__dsl_p_module, index, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<ReflectBlockVariable> GetPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<ReflectResult> p_result
    ) => DllImport.GetPushConstantBlock(p_module, index, p_result);

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.GetShaderModule(
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) =>
        (
            (delegate* unmanaged<nuint, void*, ReflectShaderModule*, ReflectResult>)(
                _slots[43] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[43] = nativeContext.LoadFunction(
                        "spvReflectGetShaderModule",
                        "spirv-reflect"
                    )
            )
        )(size, p_code, p_module);

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult GetShaderModule(
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) => DllImport.GetShaderModule(size, p_code, p_module);

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReflectResult IReflect.GetShaderModule(
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    )
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        fixed (void* __dsl_p_code = p_code)
        {
            return (ReflectResult)
                ((IReflect)this).GetShaderModule(size, __dsl_p_code, __dsl_p_module);
        }
    }

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReflectResult GetShaderModule(
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    ) => DllImport.GetShaderModule(size, p_code, p_module);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> IReflect.SourceLanguage(SpvSourceLanguage_ source_lang) =>
        (sbyte*)((IReflect)this).SourceLanguageRaw(source_lang);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> SourceLanguage(SpvSourceLanguage_ source_lang) =>
        DllImport.SourceLanguage(source_lang);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* IReflect.SourceLanguageRaw(SpvSourceLanguage_ source_lang) =>
        (
            (delegate* unmanaged<SpvSourceLanguage_, sbyte*>)(
                _slots[44] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[44] = nativeContext.LoadFunction(
                        "spvReflectSourceLanguage",
                        "spirv-reflect"
                    )
            )
        )(source_lang);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* SourceLanguageRaw(SpvSourceLanguage_ source_lang) =>
        DllImport.SourceLanguageRaw(source_lang);
}
