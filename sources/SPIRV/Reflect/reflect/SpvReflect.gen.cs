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

public unsafe partial class SpvReflect : ISpvReflect, ISpvReflect.Static
{
    public partial class DllImport : ISpvReflect.Static
    {
        [NativeName("spvReflectBlockVariableTypeName")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectBlockVariableTypeName"
        )]
        public static extern sbyte* BlockVariableTypeName(BlockVariable* p_var);

        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> BlockVariableTypeName(Ref<BlockVariable> p_var)
        {
            fixed (BlockVariable* __dsl_p_var = p_var)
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
        public static extern Result ChangeDescriptorBindingNumber(
            ReflectShaderModule* p_module,
            DescriptorBinding* p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ChangeDescriptorBindingNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorBinding> p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        )
        {
            fixed (DescriptorBinding* __dsl_p_descriptor_binding = p_descriptor_binding)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeDescriptorBindingNumber(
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
        public static extern Result ChangeDescriptorBindingNumbers(
            ReflectShaderModule* p_module,
            DescriptorBinding* p_binding,
            uint new_binding_number,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ChangeDescriptorBindingNumbers(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorBinding> p_binding,
            uint new_binding_number,
            uint new_set_number
        )
        {
            fixed (DescriptorBinding* __dsl_p_binding = p_binding)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeDescriptorBindingNumbers(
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
        public static extern Result ChangeDescriptorSetNumber(
            ReflectShaderModule* p_module,
            DescriptorSet* p_set,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ChangeDescriptorSetNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorSet> p_set,
            uint new_set_number
        )
        {
            fixed (DescriptorSet* __dsl_p_set = p_set)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeDescriptorSetNumber(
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
        public static extern Result ChangeInputVariableLocation(
            ReflectShaderModule* p_module,
            InterfaceVariable* p_input_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ChangeInputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<InterfaceVariable> p_input_variable,
            uint new_location
        )
        {
            fixed (InterfaceVariable* __dsl_p_input_variable = p_input_variable)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeInputVariableLocation(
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
        public static extern Result ChangeOutputVariableLocation(
            ReflectShaderModule* p_module,
            InterfaceVariable* p_output_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ChangeOutputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<InterfaceVariable> p_output_variable,
            uint new_location
        )
        {
            fixed (InterfaceVariable* __dsl_p_output_variable = p_output_variable)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeOutputVariableLocation(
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
        public static extern Result CreateShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        );

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CreateShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (Result)CreateShaderModule(size, __dsl_p_code, __dsl_p_module);
            }
        }

        [NativeName("spvReflectCreateShaderModule2")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectCreateShaderModule2"
        )]
        public static extern Result CreateShaderModule2(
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
        public static Result CreateShaderModule2(
            uint flags,
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (Result)CreateShaderModule2(flags, size, __dsl_p_code, __dsl_p_module);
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
        public static extern Result EnumerateDescriptorBindings(
            ReflectShaderModule* p_module,
            uint* p_count,
            DescriptorBinding** pp_bindings
        );

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<DescriptorBinding> pp_bindings
        )
        {
            fixed (DescriptorBinding** __dsl_pp_bindings = pp_bindings)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateDescriptorBindings(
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
        public static extern Result EnumerateDescriptorSets(
            ReflectShaderModule* p_module,
            uint* p_count,
            DescriptorSet** pp_sets
        );

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<DescriptorSet> pp_sets
        )
        {
            fixed (DescriptorSet** __dsl_pp_sets = pp_sets)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateDescriptorSets(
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
        public static extern Result EnumerateEntryPointDescriptorBindings(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            DescriptorBinding** pp_bindings
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateEntryPointDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<DescriptorBinding> pp_bindings
        )
        {
            fixed (DescriptorBinding** __dsl_pp_bindings = pp_bindings)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointDescriptorBindings(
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
        public static extern Result EnumerateEntryPointDescriptorSets(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            DescriptorSet** pp_sets
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateEntryPointDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<DescriptorSet> pp_sets
        )
        {
            fixed (DescriptorSet** __dsl_pp_sets = pp_sets)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointDescriptorSets(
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
        public static extern Result EnumerateEntryPointInputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateEntryPointInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointInputVariables(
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
        public static extern Result EnumerateEntryPointInterfaceVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateEntryPointInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointInterfaceVariables(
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
        public static extern Result EnumerateEntryPointOutputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateEntryPointOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointOutputVariables(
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
        public static extern Result EnumerateEntryPointPushConstantBlocks(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            BlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateEntryPointPushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        )
        {
            fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointPushConstantBlocks(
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
        public static extern Result EnumerateInputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateInputVariables(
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
        public static extern Result EnumerateInterfaceVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateInterfaceVariables(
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
        public static extern Result EnumerateOutputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateOutputVariables(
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
        public static extern Result EnumeratePushConstantBlocks(
            ReflectShaderModule* p_module,
            uint* p_count,
            BlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumeratePushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        )
        {
            fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumeratePushConstantBlocks(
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
        public static extern Result EnumeratePushConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            BlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumeratePushConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        )
        {
            fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumeratePushConstants(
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
        public static extern Result EnumerateSpecializationConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            SpecializationConstant** pp_constants
        );

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateSpecializationConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<SpecializationConstant> pp_constants
        )
        {
            fixed (SpecializationConstant** __dsl_pp_constants = pp_constants)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateSpecializationConstants(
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
        public static extern DescriptorBinding* GetDescriptorBinding(
            ReflectShaderModule* p_module,
            uint binding_number,
            uint set_number,
            Result* p_result
        );

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<DescriptorBinding> GetDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            uint binding_number,
            uint set_number,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (DescriptorBinding*)GetDescriptorBinding(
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
        public static extern DescriptorSet* GetDescriptorSet(
            ReflectShaderModule* p_module,
            uint set_number,
            Result* p_result
        );

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<DescriptorSet> GetDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            uint set_number,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (DescriptorSet*)GetDescriptorSet(__dsl_p_module, set_number, __dsl_p_result);
            }
        }

        [NativeName("spvReflectGetEntryPoint")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectGetEntryPoint")]
        public static extern EntryPoint* GetEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        );

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<EntryPoint> GetEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        )
        {
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (EntryPoint*)GetEntryPoint(__dsl_p_module, __dsl_entry_point);
            }
        }

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetEntryPointDescriptorBinding"
        )]
        public static extern DescriptorBinding* GetEntryPointDescriptorBinding(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint binding_number,
            uint set_number,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<DescriptorBinding> GetEntryPointDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint binding_number,
            uint set_number,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (DescriptorBinding*)GetEntryPointDescriptorBinding(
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
        public static extern DescriptorSet* GetEntryPointDescriptorSet(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint set_number,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<DescriptorSet> GetEntryPointDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint set_number,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (DescriptorSet*)GetEntryPointDescriptorSet(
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
        public static extern InterfaceVariable* GetEntryPointInputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetEntryPointInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetEntryPointInputVariableByLocation(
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
        public static extern InterfaceVariable* GetEntryPointInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetEntryPointInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetEntryPointInputVariableBySemantic(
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
        public static extern InterfaceVariable* GetEntryPointOutputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetEntryPointOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetEntryPointOutputVariableByLocation(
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
        public static extern InterfaceVariable* GetEntryPointOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetEntryPointOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetEntryPointOutputVariableBySemantic(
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
        public static extern BlockVariable* GetEntryPointPushConstantBlock(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<BlockVariable> GetEntryPointPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (BlockVariable*)GetEntryPointPushConstantBlock(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetGraphEntryPoint")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetGraphEntryPoint"
        )]
        public static extern GraphEntryPoint* GetGraphEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        );

        [NativeName("spvReflectGetGraphEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<GraphEntryPoint> GetGraphEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        )
        {
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (GraphEntryPoint*)GetGraphEntryPoint(__dsl_p_module, __dsl_entry_point);
            }
        }

        [NativeName("spvReflectGetInputVariable")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetInputVariable"
        )]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        public static extern InterfaceVariable* GetInputVariable(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetInputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetInputVariable(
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
        public static extern InterfaceVariable* GetInputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetInputVariableByLocation(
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
        public static extern InterfaceVariable* GetInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            Result* p_result
        );

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetInputVariableBySemantic(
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
        public static extern InterfaceVariable* GetOutputVariable(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetOutputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetOutputVariable(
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
        public static extern InterfaceVariable* GetOutputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetOutputVariableByLocation(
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
        public static extern InterfaceVariable* GetOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            Result* p_result
        );

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetOutputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetPushConstant")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        public static extern BlockVariable* GetPushConstant(
            ReflectShaderModule* p_module,
            uint index,
            Result* p_result
        );

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<BlockVariable> GetPushConstant(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (BlockVariable*)GetPushConstant(__dsl_p_module, index, __dsl_p_result);
            }
        }

        [NativeName("spvReflectGetPushConstantBlock")]
        [DllImport(
            "spirv-reflect",
            ExactSpelling = true,
            EntryPoint = "spvReflectGetPushConstantBlock"
        )]
        public static extern BlockVariable* GetPushConstantBlock(
            ReflectShaderModule* p_module,
            uint index,
            Result* p_result
        );

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<BlockVariable> GetPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (BlockVariable*)GetPushConstantBlock(__dsl_p_module, index, __dsl_p_result);
            }
        }

        [NativeName("spvReflectGetShaderModule")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        public static extern Result GetShaderModule(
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
        public static Result GetShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (Result)GetShaderModule(size, __dsl_p_code, __dsl_p_module);
            }
        }

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> SourceLanguage(Silk.NET.SPIRV.SourceLanguage source_lang) =>
            (sbyte*)SourceLanguageRaw(source_lang);

        [NativeName("spvReflectSourceLanguage")]
        [DllImport("spirv-reflect", ExactSpelling = true, EntryPoint = "spvReflectSourceLanguage")]
        public static extern sbyte* SourceLanguageRaw(Silk.NET.SPIRV.SourceLanguage source_lang);
    }

    public partial class StaticWrapper<T> : ISpvReflect
        where T : ISpvReflect.Static
    {
        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* BlockVariableTypeName(BlockVariable* p_var) => T.BlockVariableTypeName(p_var);

        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> BlockVariableTypeName(Ref<BlockVariable> p_var) =>
            T.BlockVariableTypeName(p_var);

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ChangeDescriptorBindingNumber(
            ReflectShaderModule* p_module,
            DescriptorBinding* p_descriptor_binding,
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
        public Result ChangeDescriptorBindingNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorBinding> p_descriptor_binding,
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
        public Result ChangeDescriptorBindingNumbers(
            ReflectShaderModule* p_module,
            DescriptorBinding* p_binding,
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
        public Result ChangeDescriptorBindingNumbers(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorBinding> p_binding,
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
        public Result ChangeDescriptorSetNumber(
            ReflectShaderModule* p_module,
            DescriptorSet* p_set,
            uint new_set_number
        ) => T.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ChangeDescriptorSetNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorSet> p_set,
            uint new_set_number
        ) => T.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ChangeInputVariableLocation(
            ReflectShaderModule* p_module,
            InterfaceVariable* p_input_variable,
            uint new_location
        ) => T.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ChangeInputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<InterfaceVariable> p_input_variable,
            uint new_location
        ) => T.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ChangeOutputVariableLocation(
            ReflectShaderModule* p_module,
            InterfaceVariable* p_output_variable,
            uint new_location
        ) => T.ChangeOutputVariableLocation(p_module, p_output_variable, new_location);

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ChangeOutputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<InterfaceVariable> p_output_variable,
            uint new_location
        ) => T.ChangeOutputVariableLocation(p_module, p_output_variable, new_location);

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CreateShaderModule(nuint size, void* p_code, ReflectShaderModule* p_module) =>
            T.CreateShaderModule(size, p_code, p_module);

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CreateShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        ) => T.CreateShaderModule(size, p_code, p_module);

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CreateShaderModule2(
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
        public Result CreateShaderModule2(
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
        public Result EnumerateDescriptorBindings(
            ReflectShaderModule* p_module,
            uint* p_count,
            DescriptorBinding** pp_bindings
        ) => T.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<DescriptorBinding> pp_bindings
        ) => T.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateDescriptorSets(
            ReflectShaderModule* p_module,
            uint* p_count,
            DescriptorSet** pp_sets
        ) => T.EnumerateDescriptorSets(p_module, p_count, pp_sets);

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<DescriptorSet> pp_sets
        ) => T.EnumerateDescriptorSets(p_module, p_count, pp_sets);

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointDescriptorBindings(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            DescriptorBinding** pp_bindings
        ) => T.EnumerateEntryPointDescriptorBindings(p_module, entry_point, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<DescriptorBinding> pp_bindings
        ) => T.EnumerateEntryPointDescriptorBindings(p_module, entry_point, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointDescriptorSets(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            DescriptorSet** pp_sets
        ) => T.EnumerateEntryPointDescriptorSets(p_module, entry_point, p_count, pp_sets);

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<DescriptorSet> pp_sets
        ) => T.EnumerateEntryPointDescriptorSets(p_module, entry_point, p_count, pp_sets);

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointInputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => T.EnumerateEntryPointInputVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        ) => T.EnumerateEntryPointInputVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointInterfaceVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => T.EnumerateEntryPointInterfaceVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        ) => T.EnumerateEntryPointInterfaceVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointOutputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => T.EnumerateEntryPointOutputVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        ) => T.EnumerateEntryPointOutputVariables(p_module, entry_point, p_count, pp_variables);

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointPushConstantBlocks(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            BlockVariable** pp_blocks
        ) => T.EnumerateEntryPointPushConstantBlocks(p_module, entry_point, p_count, pp_blocks);

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateEntryPointPushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        ) => T.EnumerateEntryPointPushConstantBlocks(p_module, entry_point, p_count, pp_blocks);

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateInputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => T.EnumerateInputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        ) => T.EnumerateInputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateInterfaceVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => T.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        ) => T.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateOutputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => T.EnumerateOutputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        ) => T.EnumerateOutputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumeratePushConstantBlocks(
            ReflectShaderModule* p_module,
            uint* p_count,
            BlockVariable** pp_blocks
        ) => T.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumeratePushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        ) => T.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumeratePushConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            BlockVariable** pp_blocks
        ) => T.EnumeratePushConstants(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumeratePushConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        ) => T.EnumeratePushConstants(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateSpecializationConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            SpecializationConstant** pp_constants
        ) => T.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result EnumerateSpecializationConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<SpecializationConstant> pp_constants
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
        public DescriptorBinding* GetDescriptorBinding(
            ReflectShaderModule* p_module,
            uint binding_number,
            uint set_number,
            Result* p_result
        ) => T.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<DescriptorBinding> GetDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            uint binding_number,
            uint set_number,
            Ref<Result> p_result
        ) => T.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public DescriptorSet* GetDescriptorSet(
            ReflectShaderModule* p_module,
            uint set_number,
            Result* p_result
        ) => T.GetDescriptorSet(p_module, set_number, p_result);

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<DescriptorSet> GetDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            uint set_number,
            Ref<Result> p_result
        ) => T.GetDescriptorSet(p_module, set_number, p_result);

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public EntryPoint* GetEntryPoint(ReflectShaderModule* p_module, sbyte* entry_point) =>
            T.GetEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<EntryPoint> GetEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        ) => T.GetEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public DescriptorBinding* GetEntryPointDescriptorBinding(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint binding_number,
            uint set_number,
            Result* p_result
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
        public Ptr<DescriptorBinding> GetEntryPointDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint binding_number,
            uint set_number,
            Ref<Result> p_result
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
        public DescriptorSet* GetEntryPointDescriptorSet(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint set_number,
            Result* p_result
        ) => T.GetEntryPointDescriptorSet(p_module, entry_point, set_number, p_result);

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<DescriptorSet> GetEntryPointDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint set_number,
            Ref<Result> p_result
        ) => T.GetEntryPointDescriptorSet(p_module, entry_point, set_number, p_result);

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetEntryPointInputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            Result* p_result
        ) => T.GetEntryPointInputVariableByLocation(p_module, entry_point, location, p_result);

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetEntryPointInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<Result> p_result
        ) => T.GetEntryPointInputVariableByLocation(p_module, entry_point, location, p_result);

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetEntryPointInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            Result* p_result
        ) => T.GetEntryPointInputVariableBySemantic(p_module, entry_point, semantic, p_result);

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetEntryPointInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        ) => T.GetEntryPointInputVariableBySemantic(p_module, entry_point, semantic, p_result);

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetEntryPointOutputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            Result* p_result
        ) => T.GetEntryPointOutputVariableByLocation(p_module, entry_point, location, p_result);

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetEntryPointOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<Result> p_result
        ) => T.GetEntryPointOutputVariableByLocation(p_module, entry_point, location, p_result);

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetEntryPointOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            Result* p_result
        ) => T.GetEntryPointOutputVariableBySemantic(p_module, entry_point, semantic, p_result);

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetEntryPointOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        ) => T.GetEntryPointOutputVariableBySemantic(p_module, entry_point, semantic, p_result);

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public BlockVariable* GetEntryPointPushConstantBlock(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            Result* p_result
        ) => T.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<BlockVariable> GetEntryPointPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<Result> p_result
        ) => T.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

        [NativeName("spvReflectGetGraphEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public GraphEntryPoint* GetGraphEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        ) => T.GetGraphEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetGraphEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<GraphEntryPoint> GetGraphEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        ) => T.GetGraphEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetInputVariable(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        ) => T.GetInputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetInputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        ) => T.GetInputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetInputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        ) => T.GetInputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        ) => T.GetInputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            Result* p_result
        ) => T.GetInputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        ) => T.GetInputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetOutputVariable(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        ) => T.GetOutputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetOutputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        ) => T.GetOutputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetOutputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        ) => T.GetOutputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        ) => T.GetOutputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public InterfaceVariable* GetOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            Result* p_result
        ) => T.GetOutputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<InterfaceVariable> GetOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        ) => T.GetOutputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public BlockVariable* GetPushConstant(
            ReflectShaderModule* p_module,
            uint index,
            Result* p_result
        ) => T.GetPushConstant(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<BlockVariable> GetPushConstant(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<Result> p_result
        ) => T.GetPushConstant(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public BlockVariable* GetPushConstantBlock(
            ReflectShaderModule* p_module,
            uint index,
            Result* p_result
        ) => T.GetPushConstantBlock(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<BlockVariable> GetPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<Result> p_result
        ) => T.GetPushConstantBlock(p_module, index, p_result);

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result GetShaderModule(nuint size, void* p_code, ReflectShaderModule* p_module) =>
            T.GetShaderModule(size, p_code, p_module);

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result GetShaderModule(nuint size, Ref p_code, Ref<ReflectShaderModule> p_module) =>
            T.GetShaderModule(size, p_code, p_module);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> SourceLanguage(Silk.NET.SPIRV.SourceLanguage source_lang) =>
            T.SourceLanguage(source_lang);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* SourceLanguageRaw(Silk.NET.SPIRV.SourceLanguage source_lang) =>
            T.SourceLanguageRaw(source_lang);
    }

    public partial class ThisThread
    {
        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* BlockVariableTypeName(BlockVariable* p_var) =>
            Underlying.Value!.BlockVariableTypeName(p_var);

        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> BlockVariableTypeName(Ref<BlockVariable> p_var)
        {
            fixed (BlockVariable* __dsl_p_var = p_var)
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
        public static Result ChangeDescriptorBindingNumber(
            ReflectShaderModule* p_module,
            DescriptorBinding* p_descriptor_binding,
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
        public static Result ChangeDescriptorBindingNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorBinding> p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        )
        {
            fixed (DescriptorBinding* __dsl_p_descriptor_binding = p_descriptor_binding)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeDescriptorBindingNumber(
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
        public static Result ChangeDescriptorBindingNumbers(
            ReflectShaderModule* p_module,
            DescriptorBinding* p_binding,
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
        public static Result ChangeDescriptorBindingNumbers(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorBinding> p_binding,
            uint new_binding_number,
            uint new_set_number
        )
        {
            fixed (DescriptorBinding* __dsl_p_binding = p_binding)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeDescriptorBindingNumbers(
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
        public static Result ChangeDescriptorSetNumber(
            ReflectShaderModule* p_module,
            DescriptorSet* p_set,
            uint new_set_number
        ) => Underlying.Value!.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ChangeDescriptorSetNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<DescriptorSet> p_set,
            uint new_set_number
        )
        {
            fixed (DescriptorSet* __dsl_p_set = p_set)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeDescriptorSetNumber(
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
        public static Result ChangeInputVariableLocation(
            ReflectShaderModule* p_module,
            InterfaceVariable* p_input_variable,
            uint new_location
        ) =>
            Underlying.Value!.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ChangeInputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<InterfaceVariable> p_input_variable,
            uint new_location
        )
        {
            fixed (InterfaceVariable* __dsl_p_input_variable = p_input_variable)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeInputVariableLocation(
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
        public static Result ChangeOutputVariableLocation(
            ReflectShaderModule* p_module,
            InterfaceVariable* p_output_variable,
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
        public static Result ChangeOutputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<InterfaceVariable> p_output_variable,
            uint new_location
        )
        {
            fixed (InterfaceVariable* __dsl_p_output_variable = p_output_variable)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)ChangeOutputVariableLocation(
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
        public static Result CreateShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        ) => Underlying.Value!.CreateShaderModule(size, p_code, p_module);

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CreateShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (Result)CreateShaderModule(size, __dsl_p_code, __dsl_p_module);
            }
        }

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CreateShaderModule2(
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
        public static Result CreateShaderModule2(
            uint flags,
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (Result)CreateShaderModule2(flags, size, __dsl_p_code, __dsl_p_module);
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
        public static Result EnumerateDescriptorBindings(
            ReflectShaderModule* p_module,
            uint* p_count,
            DescriptorBinding** pp_bindings
        ) => Underlying.Value!.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<DescriptorBinding> pp_bindings
        )
        {
            fixed (DescriptorBinding** __dsl_pp_bindings = pp_bindings)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateDescriptorBindings(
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
        public static Result EnumerateDescriptorSets(
            ReflectShaderModule* p_module,
            uint* p_count,
            DescriptorSet** pp_sets
        ) => Underlying.Value!.EnumerateDescriptorSets(p_module, p_count, pp_sets);

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<DescriptorSet> pp_sets
        )
        {
            fixed (DescriptorSet** __dsl_pp_sets = pp_sets)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateDescriptorSets(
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
        public static Result EnumerateEntryPointDescriptorBindings(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            DescriptorBinding** pp_bindings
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
        public static Result EnumerateEntryPointDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<DescriptorBinding> pp_bindings
        )
        {
            fixed (DescriptorBinding** __dsl_pp_bindings = pp_bindings)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointDescriptorBindings(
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
        public static Result EnumerateEntryPointDescriptorSets(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            DescriptorSet** pp_sets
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
        public static Result EnumerateEntryPointDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<DescriptorSet> pp_sets
        )
        {
            fixed (DescriptorSet** __dsl_pp_sets = pp_sets)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointDescriptorSets(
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
        public static Result EnumerateEntryPointInputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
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
        public static Result EnumerateEntryPointInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointInputVariables(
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
        public static Result EnumerateEntryPointInterfaceVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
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
        public static Result EnumerateEntryPointInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointInterfaceVariables(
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
        public static Result EnumerateEntryPointOutputVariables(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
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
        public static Result EnumerateEntryPointOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointOutputVariables(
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
        public static Result EnumerateEntryPointPushConstantBlocks(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            BlockVariable** pp_blocks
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
        public static Result EnumerateEntryPointPushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        )
        {
            fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateEntryPointPushConstantBlocks(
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
        public static Result EnumerateInputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => Underlying.Value!.EnumerateInputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateInputVariables(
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
        public static Result EnumerateInterfaceVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => Underlying.Value!.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateInterfaceVariables(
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
        public static Result EnumerateOutputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        ) => Underlying.Value!.EnumerateOutputVariables(p_module, p_count, pp_variables);

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        )
        {
            fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateOutputVariables(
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
        public static Result EnumeratePushConstantBlocks(
            ReflectShaderModule* p_module,
            uint* p_count,
            BlockVariable** pp_blocks
        ) => Underlying.Value!.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumeratePushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        )
        {
            fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumeratePushConstantBlocks(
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
        public static Result EnumeratePushConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            BlockVariable** pp_blocks
        ) => Underlying.Value!.EnumeratePushConstants(p_module, p_count, pp_blocks);

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumeratePushConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        )
        {
            fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumeratePushConstants(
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
        public static Result EnumerateSpecializationConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            SpecializationConstant** pp_constants
        ) => Underlying.Value!.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result EnumerateSpecializationConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<SpecializationConstant> pp_constants
        )
        {
            fixed (SpecializationConstant** __dsl_pp_constants = pp_constants)
            fixed (uint* __dsl_p_count = p_count)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (Result)EnumerateSpecializationConstants(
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
        public static DescriptorBinding* GetDescriptorBinding(
            ReflectShaderModule* p_module,
            uint binding_number,
            uint set_number,
            Result* p_result
        ) => Underlying.Value!.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<DescriptorBinding> GetDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            uint binding_number,
            uint set_number,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (DescriptorBinding*)GetDescriptorBinding(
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
        public static DescriptorSet* GetDescriptorSet(
            ReflectShaderModule* p_module,
            uint set_number,
            Result* p_result
        ) => Underlying.Value!.GetDescriptorSet(p_module, set_number, p_result);

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<DescriptorSet> GetDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            uint set_number,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (DescriptorSet*)GetDescriptorSet(__dsl_p_module, set_number, __dsl_p_result);
            }
        }

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static EntryPoint* GetEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        ) => Underlying.Value!.GetEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<EntryPoint> GetEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        )
        {
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (EntryPoint*)GetEntryPoint(__dsl_p_module, __dsl_entry_point);
            }
        }

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static DescriptorBinding* GetEntryPointDescriptorBinding(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint binding_number,
            uint set_number,
            Result* p_result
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
        public static Ptr<DescriptorBinding> GetEntryPointDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint binding_number,
            uint set_number,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (DescriptorBinding*)GetEntryPointDescriptorBinding(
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
        public static DescriptorSet* GetEntryPointDescriptorSet(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint set_number,
            Result* p_result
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
        public static Ptr<DescriptorSet> GetEntryPointDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint set_number,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (DescriptorSet*)GetEntryPointDescriptorSet(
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
        public static InterfaceVariable* GetEntryPointInputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            Result* p_result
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
        public static Ptr<InterfaceVariable> GetEntryPointInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetEntryPointInputVariableByLocation(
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
        public static InterfaceVariable* GetEntryPointInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            Result* p_result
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
        public static Ptr<InterfaceVariable> GetEntryPointInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetEntryPointInputVariableBySemantic(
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
        public static InterfaceVariable* GetEntryPointOutputVariableByLocation(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            Result* p_result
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
        public static Ptr<InterfaceVariable> GetEntryPointOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetEntryPointOutputVariableByLocation(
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
        public static InterfaceVariable* GetEntryPointOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            Result* p_result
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
        public static Ptr<InterfaceVariable> GetEntryPointOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetEntryPointOutputVariableBySemantic(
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
        public static BlockVariable* GetEntryPointPushConstantBlock(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            Result* p_result
        ) => Underlying.Value!.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<BlockVariable> GetEntryPointPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (BlockVariable*)GetEntryPointPushConstantBlock(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_result
                );
            }
        }

        [NativeName("spvReflectGetGraphEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static GraphEntryPoint* GetGraphEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        ) => Underlying.Value!.GetGraphEntryPoint(p_module, entry_point);

        [NativeName("spvReflectGetGraphEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<GraphEntryPoint> GetGraphEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        )
        {
            fixed (sbyte* __dsl_entry_point = entry_point)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (GraphEntryPoint*)GetGraphEntryPoint(__dsl_p_module, __dsl_entry_point);
            }
        }

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static InterfaceVariable* GetInputVariable(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        ) => Underlying.Value!.GetInputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetInputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetInputVariable(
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
        public static InterfaceVariable* GetInputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        ) => Underlying.Value!.GetInputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetInputVariableByLocation(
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
        public static InterfaceVariable* GetInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            Result* p_result
        ) => Underlying.Value!.GetInputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetInputVariableBySemantic(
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
        public static InterfaceVariable* GetOutputVariable(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        ) => Underlying.Value!.GetOutputVariable(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetOutputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetOutputVariable(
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
        public static InterfaceVariable* GetOutputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            Result* p_result
        ) => Underlying.Value!.GetOutputVariableByLocation(p_module, location, p_result);

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetOutputVariableByLocation(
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
        public static InterfaceVariable* GetOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            Result* p_result
        ) => Underlying.Value!.GetOutputVariableBySemantic(p_module, semantic, p_result);

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<InterfaceVariable> GetOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (sbyte* __dsl_semantic = semantic)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (InterfaceVariable*)GetOutputVariableBySemantic(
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
        public static BlockVariable* GetPushConstant(
            ReflectShaderModule* p_module,
            uint index,
            Result* p_result
        ) => Underlying.Value!.GetPushConstant(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<BlockVariable> GetPushConstant(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (BlockVariable*)GetPushConstant(__dsl_p_module, index, __dsl_p_result);
            }
        }

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static BlockVariable* GetPushConstantBlock(
            ReflectShaderModule* p_module,
            uint index,
            Result* p_result
        ) => Underlying.Value!.GetPushConstantBlock(p_module, index, p_result);

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<BlockVariable> GetPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<Result> p_result
        )
        {
            fixed (Result* __dsl_p_result = p_result)
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            {
                return (BlockVariable*)GetPushConstantBlock(__dsl_p_module, index, __dsl_p_result);
            }
        }

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result GetShaderModule(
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
        public static Result GetShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        )
        {
            fixed (ReflectShaderModule* __dsl_p_module = p_module)
            fixed (void* __dsl_p_code = p_code)
            {
                return (Result)GetShaderModule(size, __dsl_p_code, __dsl_p_module);
            }
        }

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> SourceLanguage(Silk.NET.SPIRV.SourceLanguage source_lang) =>
            Underlying.Value!.SourceLanguage(source_lang);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* SourceLanguageRaw(Silk.NET.SPIRV.SourceLanguage source_lang) =>
            Underlying.Value!.SourceLanguageRaw(source_lang);
    }

    [NativeName("SPV_REFLECT_MAX_ARRAY_DIMS")]
    public const int MaxArrayDims = 32;

    [NativeName("SPV_REFLECT_MAX_DESCRIPTOR_SETS")]
    public const int MaxDescriptorSets = 64;

    [NativeName("SPV_REFLECT_BINDING_NUMBER_DONT_CHANGE")]
    public const int BindingNumberDontChange = ~0;

    [NativeName("SPV_REFLECT_SET_NUMBER_DONT_CHANGE")]
    public const int SetNumberDontChange = ~0;

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvReflect.BlockVariableTypeName(BlockVariable* p_var) =>
        (
            (delegate* unmanaged<BlockVariable*, sbyte*>)(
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
    public static sbyte* BlockVariableTypeName(BlockVariable* p_var) =>
        DllImport.BlockVariableTypeName(p_var);

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvReflect.BlockVariableTypeName(Ref<BlockVariable> p_var)
    {
        fixed (BlockVariable* __dsl_p_var = p_var)
        {
            return (sbyte*)((ISpvReflect)this).BlockVariableTypeName(__dsl_p_var);
        }
    }

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> BlockVariableTypeName(Ref<BlockVariable> p_var) =>
        DllImport.BlockVariableTypeName(p_var);

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.ChangeDescriptorBindingNumber(
        ReflectShaderModule* p_module,
        DescriptorBinding* p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, DescriptorBinding*, uint, uint, Result>)(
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
    public static Result ChangeDescriptorBindingNumber(
        ReflectShaderModule* p_module,
        DescriptorBinding* p_descriptor_binding,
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
    Result ISpvReflect.ChangeDescriptorBindingNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<DescriptorBinding> p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    )
    {
        fixed (DescriptorBinding* __dsl_p_descriptor_binding = p_descriptor_binding)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).ChangeDescriptorBindingNumber(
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
    public static Result ChangeDescriptorBindingNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<DescriptorBinding> p_descriptor_binding,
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
    Result ISpvReflect.ChangeDescriptorBindingNumbers(
        ReflectShaderModule* p_module,
        DescriptorBinding* p_binding,
        uint new_binding_number,
        uint new_set_number
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, DescriptorBinding*, uint, uint, Result>)(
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
    public static Result ChangeDescriptorBindingNumbers(
        ReflectShaderModule* p_module,
        DescriptorBinding* p_binding,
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
    Result ISpvReflect.ChangeDescriptorBindingNumbers(
        Ref<ReflectShaderModule> p_module,
        Ref<DescriptorBinding> p_binding,
        uint new_binding_number,
        uint new_set_number
    )
    {
        fixed (DescriptorBinding* __dsl_p_binding = p_binding)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).ChangeDescriptorBindingNumbers(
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
    public static Result ChangeDescriptorBindingNumbers(
        Ref<ReflectShaderModule> p_module,
        Ref<DescriptorBinding> p_binding,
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
    Result ISpvReflect.ChangeDescriptorSetNumber(
        ReflectShaderModule* p_module,
        DescriptorSet* p_set,
        uint new_set_number
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, DescriptorSet*, uint, Result>)(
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
    public static Result ChangeDescriptorSetNumber(
        ReflectShaderModule* p_module,
        DescriptorSet* p_set,
        uint new_set_number
    ) => DllImport.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.ChangeDescriptorSetNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<DescriptorSet> p_set,
        uint new_set_number
    )
    {
        fixed (DescriptorSet* __dsl_p_set = p_set)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).ChangeDescriptorSetNumber(
                    __dsl_p_module,
                    __dsl_p_set,
                    new_set_number
                );
        }
    }

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ChangeDescriptorSetNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<DescriptorSet> p_set,
        uint new_set_number
    ) => DllImport.ChangeDescriptorSetNumber(p_module, p_set, new_set_number);

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.ChangeInputVariableLocation(
        ReflectShaderModule* p_module,
        InterfaceVariable* p_input_variable,
        uint new_location
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, InterfaceVariable*, uint, Result>)(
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
    public static Result ChangeInputVariableLocation(
        ReflectShaderModule* p_module,
        InterfaceVariable* p_input_variable,
        uint new_location
    ) => DllImport.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.ChangeInputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<InterfaceVariable> p_input_variable,
        uint new_location
    )
    {
        fixed (InterfaceVariable* __dsl_p_input_variable = p_input_variable)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).ChangeInputVariableLocation(
                    __dsl_p_module,
                    __dsl_p_input_variable,
                    new_location
                );
        }
    }

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ChangeInputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<InterfaceVariable> p_input_variable,
        uint new_location
    ) => DllImport.ChangeInputVariableLocation(p_module, p_input_variable, new_location);

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.ChangeOutputVariableLocation(
        ReflectShaderModule* p_module,
        InterfaceVariable* p_output_variable,
        uint new_location
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, InterfaceVariable*, uint, Result>)(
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
    public static Result ChangeOutputVariableLocation(
        ReflectShaderModule* p_module,
        InterfaceVariable* p_output_variable,
        uint new_location
    ) => DllImport.ChangeOutputVariableLocation(p_module, p_output_variable, new_location);

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.ChangeOutputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<InterfaceVariable> p_output_variable,
        uint new_location
    )
    {
        fixed (InterfaceVariable* __dsl_p_output_variable = p_output_variable)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).ChangeOutputVariableLocation(
                    __dsl_p_module,
                    __dsl_p_output_variable,
                    new_location
                );
        }
    }

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ChangeOutputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<InterfaceVariable> p_output_variable,
        uint new_location
    ) => DllImport.ChangeOutputVariableLocation(p_module, p_output_variable, new_location);

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.CreateShaderModule(
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) =>
        (
            (delegate* unmanaged<nuint, void*, ReflectShaderModule*, Result>)(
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
    public static Result CreateShaderModule(
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) => DllImport.CreateShaderModule(size, p_code, p_module);

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.CreateShaderModule(nuint size, Ref p_code, Ref<ReflectShaderModule> p_module)
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        fixed (void* __dsl_p_code = p_code)
        {
            return (Result)
                ((ISpvReflect)this).CreateShaderModule(size, __dsl_p_code, __dsl_p_module);
        }
    }

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CreateShaderModule(
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    ) => DllImport.CreateShaderModule(size, p_code, p_module);

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.CreateShaderModule2(
        uint flags,
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) =>
        (
            (delegate* unmanaged<uint, nuint, void*, ReflectShaderModule*, Result>)(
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
    public static Result CreateShaderModule2(
        uint flags,
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    ) => DllImport.CreateShaderModule2(flags, size, p_code, p_module);

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.CreateShaderModule2(
        uint flags,
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    )
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        fixed (void* __dsl_p_code = p_code)
        {
            return (Result)
                ((ISpvReflect)this).CreateShaderModule2(flags, size, __dsl_p_code, __dsl_p_module);
        }
    }

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CreateShaderModule2(
        uint flags,
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    ) => DllImport.CreateShaderModule2(flags, size, p_code, p_module);

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvReflect.DestroyShaderModule(ReflectShaderModule* p_module) =>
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
    void ISpvReflect.DestroyShaderModule(Ref<ReflectShaderModule> p_module)
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            ((ISpvReflect)this).DestroyShaderModule(__dsl_p_module);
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
    Result ISpvReflect.EnumerateDescriptorBindings(
        ReflectShaderModule* p_module,
        uint* p_count,
        DescriptorBinding** pp_bindings
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*, DescriptorBinding**, Result>)(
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
    public static Result EnumerateDescriptorBindings(
        ReflectShaderModule* p_module,
        uint* p_count,
        DescriptorBinding** pp_bindings
    ) => DllImport.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<DescriptorBinding> pp_bindings
    )
    {
        fixed (DescriptorBinding** __dsl_pp_bindings = pp_bindings)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateDescriptorBindings(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_bindings
                );
        }
    }

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result EnumerateDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<DescriptorBinding> pp_bindings
    ) => DllImport.EnumerateDescriptorBindings(p_module, p_count, pp_bindings);

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateDescriptorSets(
        ReflectShaderModule* p_module,
        uint* p_count,
        DescriptorSet** pp_sets
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*, DescriptorSet**, Result>)(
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
    public static Result EnumerateDescriptorSets(
        ReflectShaderModule* p_module,
        uint* p_count,
        DescriptorSet** pp_sets
    ) => DllImport.EnumerateDescriptorSets(p_module, p_count, pp_sets);

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<DescriptorSet> pp_sets
    )
    {
        fixed (DescriptorSet** __dsl_pp_sets = pp_sets)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateDescriptorSets(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_sets
                );
        }
    }

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result EnumerateDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<DescriptorSet> pp_sets
    ) => DllImport.EnumerateDescriptorSets(p_module, p_count, pp_sets);

    [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateEntryPointDescriptorBindings(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        DescriptorBinding** pp_bindings
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint*, DescriptorBinding**, Result>)(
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
    public static Result EnumerateEntryPointDescriptorBindings(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        DescriptorBinding** pp_bindings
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
    Result ISpvReflect.EnumerateEntryPointDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<DescriptorBinding> pp_bindings
    )
    {
        fixed (DescriptorBinding** __dsl_pp_bindings = pp_bindings)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateEntryPointDescriptorBindings(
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
    public static Result EnumerateEntryPointDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<DescriptorBinding> pp_bindings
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
    Result ISpvReflect.EnumerateEntryPointDescriptorSets(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        DescriptorSet** pp_sets
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint*, DescriptorSet**, Result>)(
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
    public static Result EnumerateEntryPointDescriptorSets(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        DescriptorSet** pp_sets
    ) => DllImport.EnumerateEntryPointDescriptorSets(p_module, entry_point, p_count, pp_sets);

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateEntryPointDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<DescriptorSet> pp_sets
    )
    {
        fixed (DescriptorSet** __dsl_pp_sets = pp_sets)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateEntryPointDescriptorSets(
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
    public static Result EnumerateEntryPointDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<DescriptorSet> pp_sets
    ) => DllImport.EnumerateEntryPointDescriptorSets(p_module, entry_point, p_count, pp_sets);

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateEntryPointInputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint*, InterfaceVariable**, Result>)(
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
    public static Result EnumerateEntryPointInputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) => DllImport.EnumerateEntryPointInputVariables(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateEntryPointInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    )
    {
        fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateEntryPointInputVariables(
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
    public static Result EnumerateEntryPointInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    ) => DllImport.EnumerateEntryPointInputVariables(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateEntryPointInterfaceVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint*, InterfaceVariable**, Result>)(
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
    public static Result EnumerateEntryPointInterfaceVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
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
    Result ISpvReflect.EnumerateEntryPointInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    )
    {
        fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateEntryPointInterfaceVariables(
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
    public static Result EnumerateEntryPointInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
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
    Result ISpvReflect.EnumerateEntryPointOutputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint*, InterfaceVariable**, Result>)(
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
    public static Result EnumerateEntryPointOutputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) => DllImport.EnumerateEntryPointOutputVariables(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateEntryPointOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    )
    {
        fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateEntryPointOutputVariables(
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
    public static Result EnumerateEntryPointOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    ) => DllImport.EnumerateEntryPointOutputVariables(p_module, entry_point, p_count, pp_variables);

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateEntryPointPushConstantBlocks(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        BlockVariable** pp_blocks
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint*, BlockVariable**, Result>)(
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
    public static Result EnumerateEntryPointPushConstantBlocks(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        BlockVariable** pp_blocks
    ) => DllImport.EnumerateEntryPointPushConstantBlocks(p_module, entry_point, p_count, pp_blocks);

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateEntryPointPushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    )
    {
        fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
        fixed (uint* __dsl_p_count = p_count)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateEntryPointPushConstantBlocks(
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
    public static Result EnumerateEntryPointPushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    ) => DllImport.EnumerateEntryPointPushConstantBlocks(p_module, entry_point, p_count, pp_blocks);

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateInputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*, InterfaceVariable**, Result>)(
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
    public static Result EnumerateInputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) => DllImport.EnumerateInputVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    )
    {
        fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateInputVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result EnumerateInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    ) => DllImport.EnumerateInputVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateInterfaceVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*, InterfaceVariable**, Result>)(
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
    public static Result EnumerateInterfaceVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) => DllImport.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    )
    {
        fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateInterfaceVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result EnumerateInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    ) => DllImport.EnumerateInterfaceVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateOutputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*, InterfaceVariable**, Result>)(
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
    public static Result EnumerateOutputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    ) => DllImport.EnumerateOutputVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    )
    {
        fixed (InterfaceVariable** __dsl_pp_variables = pp_variables)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateOutputVariables(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_variables
                );
        }
    }

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result EnumerateOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    ) => DllImport.EnumerateOutputVariables(p_module, p_count, pp_variables);

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumeratePushConstantBlocks(
        ReflectShaderModule* p_module,
        uint* p_count,
        BlockVariable** pp_blocks
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*, BlockVariable**, Result>)(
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
    public static Result EnumeratePushConstantBlocks(
        ReflectShaderModule* p_module,
        uint* p_count,
        BlockVariable** pp_blocks
    ) => DllImport.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumeratePushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    )
    {
        fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumeratePushConstantBlocks(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_blocks
                );
        }
    }

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result EnumeratePushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    ) => DllImport.EnumeratePushConstantBlocks(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumeratePushConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        BlockVariable** pp_blocks
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*, BlockVariable**, Result>)(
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
    public static Result EnumeratePushConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        BlockVariable** pp_blocks
    ) => DllImport.EnumeratePushConstants(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumeratePushConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    )
    {
        fixed (BlockVariable** __dsl_pp_blocks = pp_blocks)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumeratePushConstants(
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
    public static Result EnumeratePushConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    ) => DllImport.EnumeratePushConstants(p_module, p_count, pp_blocks);

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateSpecializationConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        SpecializationConstant** pp_constants
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint*, SpecializationConstant**, Result>)(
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
    public static Result EnumerateSpecializationConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        SpecializationConstant** pp_constants
    ) => DllImport.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.EnumerateSpecializationConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<SpecializationConstant> pp_constants
    )
    {
        fixed (SpecializationConstant** __dsl_pp_constants = pp_constants)
        fixed (uint* __dsl_p_count = p_count)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (Result)
                ((ISpvReflect)this).EnumerateSpecializationConstants(
                    __dsl_p_module,
                    __dsl_p_count,
                    __dsl_pp_constants
                );
        }
    }

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result EnumerateSpecializationConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<SpecializationConstant> pp_constants
    ) => DllImport.EnumerateSpecializationConstants(p_module, p_count, pp_constants);

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint* ISpvReflect.GetCode(ReflectShaderModule* p_module) =>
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
    Ptr<uint> ISpvReflect.GetCode(Ref<ReflectShaderModule> p_module)
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (uint*)((ISpvReflect)this).GetCode(__dsl_p_module);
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
    uint ISpvReflect.GetCodeSize(ReflectShaderModule* p_module) =>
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
    uint ISpvReflect.GetCodeSize(Ref<ReflectShaderModule> p_module)
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (uint)((ISpvReflect)this).GetCodeSize(__dsl_p_module);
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
    DescriptorBinding* ISpvReflect.GetDescriptorBinding(
        ReflectShaderModule* p_module,
        uint binding_number,
        uint set_number,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint, uint, Result*, DescriptorBinding*>)(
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
    public static DescriptorBinding* GetDescriptorBinding(
        ReflectShaderModule* p_module,
        uint binding_number,
        uint set_number,
        Result* p_result
    ) => DllImport.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<DescriptorBinding> ISpvReflect.GetDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        uint binding_number,
        uint set_number,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (DescriptorBinding*)
                ((ISpvReflect)this).GetDescriptorBinding(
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
    public static Ptr<DescriptorBinding> GetDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        uint binding_number,
        uint set_number,
        Ref<Result> p_result
    ) => DllImport.GetDescriptorBinding(p_module, binding_number, set_number, p_result);

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    DescriptorSet* ISpvReflect.GetDescriptorSet(
        ReflectShaderModule* p_module,
        uint set_number,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint, Result*, DescriptorSet*>)(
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
    public static DescriptorSet* GetDescriptorSet(
        ReflectShaderModule* p_module,
        uint set_number,
        Result* p_result
    ) => DllImport.GetDescriptorSet(p_module, set_number, p_result);

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<DescriptorSet> ISpvReflect.GetDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        uint set_number,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (DescriptorSet*)
                ((ISpvReflect)this).GetDescriptorSet(__dsl_p_module, set_number, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<DescriptorSet> GetDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        uint set_number,
        Ref<Result> p_result
    ) => DllImport.GetDescriptorSet(p_module, set_number, p_result);

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    EntryPoint* ISpvReflect.GetEntryPoint(ReflectShaderModule* p_module, sbyte* entry_point) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, EntryPoint*>)(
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
    public static EntryPoint* GetEntryPoint(ReflectShaderModule* p_module, sbyte* entry_point) =>
        DllImport.GetEntryPoint(p_module, entry_point);

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<EntryPoint> ISpvReflect.GetEntryPoint(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point
    )
    {
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (EntryPoint*)
                ((ISpvReflect)this).GetEntryPoint(__dsl_p_module, __dsl_entry_point);
        }
    }

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<EntryPoint> GetEntryPoint(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point
    ) => DllImport.GetEntryPoint(p_module, entry_point);

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    DescriptorBinding* ISpvReflect.GetEntryPointDescriptorBinding(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint binding_number,
        uint set_number,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                uint,
                uint,
                Result*,
                DescriptorBinding*>)(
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
    public static DescriptorBinding* GetEntryPointDescriptorBinding(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint binding_number,
        uint set_number,
        Result* p_result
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
    Ptr<DescriptorBinding> ISpvReflect.GetEntryPointDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint binding_number,
        uint set_number,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (DescriptorBinding*)
                ((ISpvReflect)this).GetEntryPointDescriptorBinding(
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
    public static Ptr<DescriptorBinding> GetEntryPointDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint binding_number,
        uint set_number,
        Ref<Result> p_result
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
    DescriptorSet* ISpvReflect.GetEntryPointDescriptorSet(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint set_number,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint, Result*, DescriptorSet*>)(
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
    public static DescriptorSet* GetEntryPointDescriptorSet(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint set_number,
        Result* p_result
    ) => DllImport.GetEntryPointDescriptorSet(p_module, entry_point, set_number, p_result);

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<DescriptorSet> ISpvReflect.GetEntryPointDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint set_number,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (DescriptorSet*)
                ((ISpvReflect)this).GetEntryPointDescriptorSet(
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
    public static Ptr<DescriptorSet> GetEntryPointDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint set_number,
        Ref<Result> p_result
    ) => DllImport.GetEntryPointDescriptorSet(p_module, entry_point, set_number, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetEntryPointInputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint, Result*, InterfaceVariable*>)(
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
    public static InterfaceVariable* GetEntryPointInputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        Result* p_result
    ) => DllImport.GetEntryPointInputVariableByLocation(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetEntryPointInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetEntryPointInputVariableByLocation(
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
    public static Ptr<InterfaceVariable> GetEntryPointInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<Result> p_result
    ) => DllImport.GetEntryPointInputVariableByLocation(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetEntryPointInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                sbyte*,
                Result*,
                InterfaceVariable*>)(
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
    public static InterfaceVariable* GetEntryPointInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        Result* p_result
    ) => DllImport.GetEntryPointInputVariableBySemantic(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetEntryPointInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_semantic = semantic)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetEntryPointInputVariableBySemantic(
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
    public static Ptr<InterfaceVariable> GetEntryPointInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    ) => DllImport.GetEntryPointInputVariableBySemantic(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetEntryPointOutputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, uint, Result*, InterfaceVariable*>)(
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
    public static InterfaceVariable* GetEntryPointOutputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        Result* p_result
    ) => DllImport.GetEntryPointOutputVariableByLocation(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetEntryPointOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetEntryPointOutputVariableByLocation(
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
    public static Ptr<InterfaceVariable> GetEntryPointOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<Result> p_result
    ) => DllImport.GetEntryPointOutputVariableByLocation(p_module, entry_point, location, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetEntryPointOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<
                ReflectShaderModule*,
                sbyte*,
                sbyte*,
                Result*,
                InterfaceVariable*>)(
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
    public static InterfaceVariable* GetEntryPointOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        Result* p_result
    ) => DllImport.GetEntryPointOutputVariableBySemantic(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetEntryPointOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_semantic = semantic)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetEntryPointOutputVariableBySemantic(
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
    public static Ptr<InterfaceVariable> GetEntryPointOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    ) => DllImport.GetEntryPointOutputVariableBySemantic(p_module, entry_point, semantic, p_result);

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    BlockVariable* ISpvReflect.GetEntryPointPushConstantBlock(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, Result*, BlockVariable*>)(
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
    public static BlockVariable* GetEntryPointPushConstantBlock(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        Result* p_result
    ) => DllImport.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<BlockVariable> ISpvReflect.GetEntryPointPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (BlockVariable*)
                ((ISpvReflect)this).GetEntryPointPushConstantBlock(
                    __dsl_p_module,
                    __dsl_entry_point,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<BlockVariable> GetEntryPointPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<Result> p_result
    ) => DllImport.GetEntryPointPushConstantBlock(p_module, entry_point, p_result);

    [NativeName("spvReflectGetGraphEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    GraphEntryPoint* ISpvReflect.GetGraphEntryPoint(
        ReflectShaderModule* p_module,
        sbyte* entry_point
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, GraphEntryPoint*>)(
                _slots[35] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[35] = nativeContext.LoadFunction(
                        "spvReflectGetGraphEntryPoint",
                        "spirv-reflect"
                    )
            )
        )(p_module, entry_point);

    [NativeName("spvReflectGetGraphEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static GraphEntryPoint* GetGraphEntryPoint(
        ReflectShaderModule* p_module,
        sbyte* entry_point
    ) => DllImport.GetGraphEntryPoint(p_module, entry_point);

    [NativeName("spvReflectGetGraphEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<GraphEntryPoint> ISpvReflect.GetGraphEntryPoint(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point
    )
    {
        fixed (sbyte* __dsl_entry_point = entry_point)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (GraphEntryPoint*)
                ((ISpvReflect)this).GetGraphEntryPoint(__dsl_p_module, __dsl_entry_point);
        }
    }

    [NativeName("spvReflectGetGraphEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetGraphEntryPoint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<GraphEntryPoint> GetGraphEntryPoint(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point
    ) => DllImport.GetGraphEntryPoint(p_module, entry_point);

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetInputVariable(
        ReflectShaderModule* p_module,
        uint location,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint, Result*, InterfaceVariable*>)(
                _slots[36] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[36] = nativeContext.LoadFunction(
                        "spvReflectGetInputVariable",
                        "spirv-reflect"
                    )
            )
        )(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static InterfaceVariable* GetInputVariable(
        ReflectShaderModule* p_module,
        uint location,
        Result* p_result
    ) => DllImport.GetInputVariable(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetInputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetInputVariable(__dsl_p_module, location, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<InterfaceVariable> GetInputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    ) => DllImport.GetInputVariable(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetInputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint, Result*, InterfaceVariable*>)(
                _slots[37] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[37] = nativeContext.LoadFunction(
                        "spvReflectGetInputVariableByLocation",
                        "spirv-reflect"
                    )
            )
        )(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static InterfaceVariable* GetInputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        Result* p_result
    ) => DllImport.GetInputVariableByLocation(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetInputVariableByLocation(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<InterfaceVariable> GetInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    ) => DllImport.GetInputVariableByLocation(p_module, location, p_result);

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, Result*, InterfaceVariable*>)(
                _slots[38] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[38] = nativeContext.LoadFunction(
                        "spvReflectGetInputVariableBySemantic",
                        "spirv-reflect"
                    )
            )
        )(p_module, semantic, p_result);

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static InterfaceVariable* GetInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        Result* p_result
    ) => DllImport.GetInputVariableBySemantic(p_module, semantic, p_result);

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_semantic = semantic)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetInputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<InterfaceVariable> GetInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    ) => DllImport.GetInputVariableBySemantic(p_module, semantic, p_result);

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetOutputVariable(
        ReflectShaderModule* p_module,
        uint location,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint, Result*, InterfaceVariable*>)(
                _slots[39] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[39] = nativeContext.LoadFunction(
                        "spvReflectGetOutputVariable",
                        "spirv-reflect"
                    )
            )
        )(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static InterfaceVariable* GetOutputVariable(
        ReflectShaderModule* p_module,
        uint location,
        Result* p_result
    ) => DllImport.GetOutputVariable(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetOutputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetOutputVariable(__dsl_p_module, location, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<InterfaceVariable> GetOutputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    ) => DllImport.GetOutputVariable(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetOutputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint, Result*, InterfaceVariable*>)(
                _slots[40] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[40] = nativeContext.LoadFunction(
                        "spvReflectGetOutputVariableByLocation",
                        "spirv-reflect"
                    )
            )
        )(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static InterfaceVariable* GetOutputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        Result* p_result
    ) => DllImport.GetOutputVariableByLocation(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetOutputVariableByLocation(
                    __dsl_p_module,
                    location,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<InterfaceVariable> GetOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    ) => DllImport.GetOutputVariableByLocation(p_module, location, p_result);

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    InterfaceVariable* ISpvReflect.GetOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, sbyte*, Result*, InterfaceVariable*>)(
                _slots[41] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[41] = nativeContext.LoadFunction(
                        "spvReflectGetOutputVariableBySemantic",
                        "spirv-reflect"
                    )
            )
        )(p_module, semantic, p_result);

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static InterfaceVariable* GetOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        Result* p_result
    ) => DllImport.GetOutputVariableBySemantic(p_module, semantic, p_result);

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<InterfaceVariable> ISpvReflect.GetOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (sbyte* __dsl_semantic = semantic)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (InterfaceVariable*)
                ((ISpvReflect)this).GetOutputVariableBySemantic(
                    __dsl_p_module,
                    __dsl_semantic,
                    __dsl_p_result
                );
        }
    }

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<InterfaceVariable> GetOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    ) => DllImport.GetOutputVariableBySemantic(p_module, semantic, p_result);

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    BlockVariable* ISpvReflect.GetPushConstant(
        ReflectShaderModule* p_module,
        uint index,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint, Result*, BlockVariable*>)(
                _slots[42] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[42] = nativeContext.LoadFunction(
                        "spvReflectGetPushConstant",
                        "spirv-reflect"
                    )
            )
        )(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static BlockVariable* GetPushConstant(
        ReflectShaderModule* p_module,
        uint index,
        Result* p_result
    ) => DllImport.GetPushConstant(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<BlockVariable> ISpvReflect.GetPushConstant(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (BlockVariable*)
                ((ISpvReflect)this).GetPushConstant(__dsl_p_module, index, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<BlockVariable> GetPushConstant(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<Result> p_result
    ) => DllImport.GetPushConstant(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    BlockVariable* ISpvReflect.GetPushConstantBlock(
        ReflectShaderModule* p_module,
        uint index,
        Result* p_result
    ) =>
        (
            (delegate* unmanaged<ReflectShaderModule*, uint, Result*, BlockVariable*>)(
                _slots[43] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[43] = nativeContext.LoadFunction(
                        "spvReflectGetPushConstantBlock",
                        "spirv-reflect"
                    )
            )
        )(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static BlockVariable* GetPushConstantBlock(
        ReflectShaderModule* p_module,
        uint index,
        Result* p_result
    ) => DllImport.GetPushConstantBlock(p_module, index, p_result);

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<BlockVariable> ISpvReflect.GetPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<Result> p_result
    )
    {
        fixed (Result* __dsl_p_result = p_result)
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        {
            return (BlockVariable*)
                ((ISpvReflect)this).GetPushConstantBlock(__dsl_p_module, index, __dsl_p_result);
        }
    }

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<BlockVariable> GetPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<Result> p_result
    ) => DllImport.GetPushConstantBlock(p_module, index, p_result);

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.GetShaderModule(nuint size, void* p_code, ReflectShaderModule* p_module) =>
        (
            (delegate* unmanaged<nuint, void*, ReflectShaderModule*, Result>)(
                _slots[44] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[44] = nativeContext.LoadFunction(
                        "spvReflectGetShaderModule",
                        "spirv-reflect"
                    )
            )
        )(size, p_code, p_module);

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result GetShaderModule(nuint size, void* p_code, ReflectShaderModule* p_module) =>
        DllImport.GetShaderModule(size, p_code, p_module);

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvReflect.GetShaderModule(nuint size, Ref p_code, Ref<ReflectShaderModule> p_module)
    {
        fixed (ReflectShaderModule* __dsl_p_module = p_module)
        fixed (void* __dsl_p_code = p_code)
        {
            return (Result)((ISpvReflect)this).GetShaderModule(size, __dsl_p_code, __dsl_p_module);
        }
    }

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result GetShaderModule(
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    ) => DllImport.GetShaderModule(size, p_code, p_module);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvReflect.SourceLanguage(Silk.NET.SPIRV.SourceLanguage source_lang) =>
        (sbyte*)((ISpvReflect)this).SourceLanguageRaw(source_lang);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> SourceLanguage(Silk.NET.SPIRV.SourceLanguage source_lang) =>
        DllImport.SourceLanguage(source_lang);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvReflect.SourceLanguageRaw(Silk.NET.SPIRV.SourceLanguage source_lang) =>
        (
            (delegate* unmanaged<Silk.NET.SPIRV.SourceLanguage, sbyte*>)(
                _slots[45] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[45] = nativeContext.LoadFunction(
                        "spvReflectSourceLanguage",
                        "spirv-reflect"
                    )
            )
        )(source_lang);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* SourceLanguageRaw(Silk.NET.SPIRV.SourceLanguage source_lang) =>
        DllImport.SourceLanguageRaw(source_lang);
}
