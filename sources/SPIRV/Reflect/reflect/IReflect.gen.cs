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

public unsafe partial interface IReflect
{
    public partial interface Static
    {
        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        static abstract sbyte* BlockVariableTypeName(ReflectBlockVariable* p_var);

        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        static abstract Ptr<sbyte> BlockVariableTypeName(Ref<ReflectBlockVariable> p_var);

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        static abstract ReflectResult ChangeDescriptorBindingNumber(
            ReflectShaderModule* p_module,
            ReflectDescriptorBinding* p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        static abstract ReflectResult ChangeDescriptorBindingNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorBinding> p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        static abstract ReflectResult ChangeDescriptorBindingNumbers(
            ReflectShaderModule* p_module,
            ReflectDescriptorBinding* p_binding,
            uint new_binding_number,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        static abstract ReflectResult ChangeDescriptorBindingNumbers(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorBinding> p_binding,
            uint new_binding_number,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        static abstract ReflectResult ChangeDescriptorSetNumber(
            ReflectShaderModule* p_module,
            ReflectDescriptorSet* p_set,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        static abstract ReflectResult ChangeDescriptorSetNumber(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectDescriptorSet> p_set,
            uint new_set_number
        );

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        static abstract ReflectResult ChangeInputVariableLocation(
            ReflectShaderModule* p_module,
            ReflectInterfaceVariable* p_input_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        static abstract ReflectResult ChangeInputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectInterfaceVariable> p_input_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        static abstract ReflectResult ChangeOutputVariableLocation(
            ReflectShaderModule* p_module,
            ReflectInterfaceVariable* p_output_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        static abstract ReflectResult ChangeOutputVariableLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<ReflectInterfaceVariable> p_output_variable,
            uint new_location
        );

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        static abstract ReflectResult CreateShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        );

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        static abstract ReflectResult CreateShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        );

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        static abstract ReflectResult CreateShaderModule2(
            uint flags,
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        );

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        static abstract ReflectResult CreateShaderModule2(
            uint flags,
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        );

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        static abstract void DestroyShaderModule(ReflectShaderModule* p_module);

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        static abstract void DestroyShaderModule(Ref<ReflectShaderModule> p_module);

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        static abstract ReflectResult EnumerateDescriptorBindings(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectDescriptorBinding** pp_bindings
        );

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        static abstract ReflectResult EnumerateDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorBinding> pp_bindings
        );

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        static abstract ReflectResult EnumerateDescriptorSets(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectDescriptorSet** pp_sets
        );

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        static abstract ReflectResult EnumerateDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorSet> pp_sets
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        static abstract ReflectResult EnumerateEntryPointDescriptorBindings(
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
        static abstract ReflectResult EnumerateEntryPointDescriptorBindings(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorBinding> pp_bindings
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        static abstract ReflectResult EnumerateEntryPointDescriptorSets(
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
        static abstract ReflectResult EnumerateEntryPointDescriptorSets(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectDescriptorSet> pp_sets
        );

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        static abstract ReflectResult EnumerateEntryPointInputVariables(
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
        static abstract ReflectResult EnumerateEntryPointInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        static abstract ReflectResult EnumerateEntryPointInterfaceVariables(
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
        static abstract ReflectResult EnumerateEntryPointInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        static abstract ReflectResult EnumerateEntryPointOutputVariables(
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
        static abstract ReflectResult EnumerateEntryPointOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        static abstract ReflectResult EnumerateEntryPointPushConstantBlocks(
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
        static abstract ReflectResult EnumerateEntryPointPushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        );

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        static abstract ReflectResult EnumerateInputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        static abstract ReflectResult EnumerateInputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        static abstract ReflectResult EnumerateInterfaceVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        static abstract ReflectResult EnumerateInterfaceVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        static abstract ReflectResult EnumerateOutputVariables(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectInterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        static abstract ReflectResult EnumerateOutputVariables(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectInterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        static abstract ReflectResult EnumeratePushConstantBlocks(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        static abstract ReflectResult EnumeratePushConstantBlocks(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        static abstract ReflectResult EnumeratePushConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectBlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        static abstract ReflectResult EnumeratePushConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectBlockVariable> pp_blocks
        );

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        static abstract ReflectResult EnumerateSpecializationConstants(
            ReflectShaderModule* p_module,
            uint* p_count,
            ReflectSpecializationConstant** pp_constants
        );

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        static abstract ReflectResult EnumerateSpecializationConstants(
            Ref<ReflectShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<ReflectSpecializationConstant> pp_constants
        );

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        static abstract uint* GetCode(ReflectShaderModule* p_module);

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        static abstract Ptr<uint> GetCode(Ref<ReflectShaderModule> p_module);

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        static abstract uint GetCodeSize(ReflectShaderModule* p_module);

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        static abstract uint GetCodeSize(Ref<ReflectShaderModule> p_module);

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        static abstract ReflectDescriptorBinding* GetDescriptorBinding(
            ReflectShaderModule* p_module,
            uint binding_number,
            uint set_number,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        static abstract Ptr<ReflectDescriptorBinding> GetDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            uint binding_number,
            uint set_number,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        static abstract ReflectDescriptorSet* GetDescriptorSet(
            ReflectShaderModule* p_module,
            uint set_number,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        static abstract Ptr<ReflectDescriptorSet> GetDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            uint set_number,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        static abstract ReflectEntryPoint* GetEntryPoint(
            ReflectShaderModule* p_module,
            sbyte* entry_point
        );

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        static abstract Ptr<ReflectEntryPoint> GetEntryPoint(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point
        );

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        static abstract ReflectDescriptorBinding* GetEntryPointDescriptorBinding(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint binding_number,
            uint set_number,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        static abstract Ptr<ReflectDescriptorBinding> GetEntryPointDescriptorBinding(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint binding_number,
            uint set_number,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        static abstract ReflectDescriptorSet* GetEntryPointDescriptorSet(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            uint set_number,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        static abstract Ptr<ReflectDescriptorSet> GetEntryPointDescriptorSet(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint set_number,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        static abstract ReflectInterfaceVariable* GetEntryPointInputVariableByLocation(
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
        static abstract Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        static abstract ReflectInterfaceVariable* GetEntryPointInputVariableBySemantic(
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
        static abstract Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        static abstract ReflectInterfaceVariable* GetEntryPointOutputVariableByLocation(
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
        static abstract Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        static abstract ReflectInterfaceVariable* GetEntryPointOutputVariableBySemantic(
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
        static abstract Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        static abstract ReflectBlockVariable* GetEntryPointPushConstantBlock(
            ReflectShaderModule* p_module,
            sbyte* entry_point,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        static abstract Ptr<ReflectBlockVariable> GetEntryPointPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        static abstract ReflectInterfaceVariable* GetInputVariable(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        static abstract Ptr<ReflectInterfaceVariable> GetInputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        static abstract ReflectInterfaceVariable* GetInputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        static abstract Ptr<ReflectInterfaceVariable> GetInputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        static abstract ReflectInterfaceVariable* GetInputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        static abstract Ptr<ReflectInterfaceVariable> GetInputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        static abstract ReflectInterfaceVariable* GetOutputVariable(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        static abstract Ptr<ReflectInterfaceVariable> GetOutputVariable(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        static abstract ReflectInterfaceVariable* GetOutputVariableByLocation(
            ReflectShaderModule* p_module,
            uint location,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        static abstract Ptr<ReflectInterfaceVariable> GetOutputVariableByLocation(
            Ref<ReflectShaderModule> p_module,
            uint location,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        static abstract ReflectInterfaceVariable* GetOutputVariableBySemantic(
            ReflectShaderModule* p_module,
            sbyte* semantic,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        static abstract Ptr<ReflectInterfaceVariable> GetOutputVariableBySemantic(
            Ref<ReflectShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        static abstract ReflectBlockVariable* GetPushConstant(
            ReflectShaderModule* p_module,
            uint index,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        static abstract Ptr<ReflectBlockVariable> GetPushConstant(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        static abstract ReflectBlockVariable* GetPushConstantBlock(
            ReflectShaderModule* p_module,
            uint index,
            ReflectResult* p_result
        );

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        static abstract Ptr<ReflectBlockVariable> GetPushConstantBlock(
            Ref<ReflectShaderModule> p_module,
            uint index,
            Ref<ReflectResult> p_result
        );

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        static abstract ReflectResult GetShaderModule(
            nuint size,
            void* p_code,
            ReflectShaderModule* p_module
        );

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        static abstract ReflectResult GetShaderModule(
            nuint size,
            Ref p_code,
            Ref<ReflectShaderModule> p_module
        );

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        static abstract Ptr<sbyte> SourceLanguage(SpvSourceLanguage_ source_lang);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        static abstract sbyte* SourceLanguageRaw(SpvSourceLanguage_ source_lang);
    }

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    sbyte* BlockVariableTypeName(ReflectBlockVariable* p_var);

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    Ptr<sbyte> BlockVariableTypeName(Ref<ReflectBlockVariable> p_var);

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    ReflectResult ChangeDescriptorBindingNumber(
        ReflectShaderModule* p_module,
        ReflectDescriptorBinding* p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    );

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    ReflectResult ChangeDescriptorBindingNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorBinding> p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    );

    [NativeName("spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
    ReflectResult ChangeDescriptorBindingNumbers(
        ReflectShaderModule* p_module,
        ReflectDescriptorBinding* p_binding,
        uint new_binding_number,
        uint new_set_number
    );

    [NativeName("spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
    ReflectResult ChangeDescriptorBindingNumbers(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorBinding> p_binding,
        uint new_binding_number,
        uint new_set_number
    );

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    ReflectResult ChangeDescriptorSetNumber(
        ReflectShaderModule* p_module,
        ReflectDescriptorSet* p_set,
        uint new_set_number
    );

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    ReflectResult ChangeDescriptorSetNumber(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectDescriptorSet> p_set,
        uint new_set_number
    );

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    ReflectResult ChangeInputVariableLocation(
        ReflectShaderModule* p_module,
        ReflectInterfaceVariable* p_input_variable,
        uint new_location
    );

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    ReflectResult ChangeInputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectInterfaceVariable> p_input_variable,
        uint new_location
    );

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    ReflectResult ChangeOutputVariableLocation(
        ReflectShaderModule* p_module,
        ReflectInterfaceVariable* p_output_variable,
        uint new_location
    );

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    ReflectResult ChangeOutputVariableLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<ReflectInterfaceVariable> p_output_variable,
        uint new_location
    );

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    ReflectResult CreateShaderModule(nuint size, void* p_code, ReflectShaderModule* p_module);

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    ReflectResult CreateShaderModule(nuint size, Ref p_code, Ref<ReflectShaderModule> p_module);

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    ReflectResult CreateShaderModule2(
        uint flags,
        nuint size,
        void* p_code,
        ReflectShaderModule* p_module
    );

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    ReflectResult CreateShaderModule2(
        uint flags,
        nuint size,
        Ref p_code,
        Ref<ReflectShaderModule> p_module
    );

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    void DestroyShaderModule(ReflectShaderModule* p_module);

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    void DestroyShaderModule(Ref<ReflectShaderModule> p_module);

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    ReflectResult EnumerateDescriptorBindings(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectDescriptorBinding** pp_bindings
    );

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    ReflectResult EnumerateDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorBinding> pp_bindings
    );

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    ReflectResult EnumerateDescriptorSets(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectDescriptorSet** pp_sets
    );

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    ReflectResult EnumerateDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorSet> pp_sets
    );

    [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
    )]
    ReflectResult EnumerateEntryPointDescriptorBindings(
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
    ReflectResult EnumerateEntryPointDescriptorBindings(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorBinding> pp_bindings
    );

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    ReflectResult EnumerateEntryPointDescriptorSets(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectDescriptorSet** pp_sets
    );

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    ReflectResult EnumerateEntryPointDescriptorSets(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectDescriptorSet> pp_sets
    );

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    ReflectResult EnumerateEntryPointInputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    ReflectResult EnumerateEntryPointInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
    )]
    ReflectResult EnumerateEntryPointInterfaceVariables(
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
    ReflectResult EnumerateEntryPointInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    ReflectResult EnumerateEntryPointOutputVariables(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    ReflectResult EnumerateEntryPointOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    ReflectResult EnumerateEntryPointPushConstantBlocks(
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
    ReflectResult EnumerateEntryPointPushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    );

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    ReflectResult EnumerateInputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    ReflectResult EnumerateInputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    ReflectResult EnumerateInterfaceVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    ReflectResult EnumerateInterfaceVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    ReflectResult EnumerateOutputVariables(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectInterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    ReflectResult EnumerateOutputVariables(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectInterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    ReflectResult EnumeratePushConstantBlocks(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectBlockVariable** pp_blocks
    );

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    ReflectResult EnumeratePushConstantBlocks(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    );

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    ReflectResult EnumeratePushConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectBlockVariable** pp_blocks
    );

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    ReflectResult EnumeratePushConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectBlockVariable> pp_blocks
    );

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    ReflectResult EnumerateSpecializationConstants(
        ReflectShaderModule* p_module,
        uint* p_count,
        ReflectSpecializationConstant** pp_constants
    );

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    ReflectResult EnumerateSpecializationConstants(
        Ref<ReflectShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<ReflectSpecializationConstant> pp_constants
    );

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    uint* GetCode(ReflectShaderModule* p_module);

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    Ptr<uint> GetCode(Ref<ReflectShaderModule> p_module);

    [NativeName("spvReflectGetCodeSize")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
    uint GetCodeSize(ReflectShaderModule* p_module);

    [NativeName("spvReflectGetCodeSize")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
    uint GetCodeSize(Ref<ReflectShaderModule> p_module);

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    ReflectDescriptorBinding* GetDescriptorBinding(
        ReflectShaderModule* p_module,
        uint binding_number,
        uint set_number,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    Ptr<ReflectDescriptorBinding> GetDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        uint binding_number,
        uint set_number,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    ReflectDescriptorSet* GetDescriptorSet(
        ReflectShaderModule* p_module,
        uint set_number,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    Ptr<ReflectDescriptorSet> GetDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        uint set_number,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    ReflectEntryPoint* GetEntryPoint(ReflectShaderModule* p_module, sbyte* entry_point);

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    Ptr<ReflectEntryPoint> GetEntryPoint(Ref<ReflectShaderModule> p_module, Ref<sbyte> entry_point);

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    ReflectDescriptorBinding* GetEntryPointDescriptorBinding(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint binding_number,
        uint set_number,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    Ptr<ReflectDescriptorBinding> GetEntryPointDescriptorBinding(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint binding_number,
        uint set_number,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    ReflectDescriptorSet* GetEntryPointDescriptorSet(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint set_number,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    Ptr<ReflectDescriptorSet> GetEntryPointDescriptorSet(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint set_number,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    ReflectInterfaceVariable* GetEntryPointInputVariableByLocation(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    ReflectInterfaceVariable* GetEntryPointInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    Ptr<ReflectInterfaceVariable> GetEntryPointInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    ReflectInterfaceVariable* GetEntryPointOutputVariableByLocation(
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
    Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    ReflectInterfaceVariable* GetEntryPointOutputVariableBySemantic(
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
    Ptr<ReflectInterfaceVariable> GetEntryPointOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    ReflectBlockVariable* GetEntryPointPushConstantBlock(
        ReflectShaderModule* p_module,
        sbyte* entry_point,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    Ptr<ReflectBlockVariable> GetEntryPointPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    ReflectInterfaceVariable* GetInputVariable(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    Ptr<ReflectInterfaceVariable> GetInputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    ReflectInterfaceVariable* GetInputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    Ptr<ReflectInterfaceVariable> GetInputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    ReflectInterfaceVariable* GetInputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    Ptr<ReflectInterfaceVariable> GetInputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    ReflectInterfaceVariable* GetOutputVariable(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    Ptr<ReflectInterfaceVariable> GetOutputVariable(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    ReflectInterfaceVariable* GetOutputVariableByLocation(
        ReflectShaderModule* p_module,
        uint location,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    Ptr<ReflectInterfaceVariable> GetOutputVariableByLocation(
        Ref<ReflectShaderModule> p_module,
        uint location,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    ReflectInterfaceVariable* GetOutputVariableBySemantic(
        ReflectShaderModule* p_module,
        sbyte* semantic,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    Ptr<ReflectInterfaceVariable> GetOutputVariableBySemantic(
        Ref<ReflectShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    ReflectBlockVariable* GetPushConstant(
        ReflectShaderModule* p_module,
        uint index,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    Ptr<ReflectBlockVariable> GetPushConstant(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    ReflectBlockVariable* GetPushConstantBlock(
        ReflectShaderModule* p_module,
        uint index,
        ReflectResult* p_result
    );

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    Ptr<ReflectBlockVariable> GetPushConstantBlock(
        Ref<ReflectShaderModule> p_module,
        uint index,
        Ref<ReflectResult> p_result
    );

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    ReflectResult GetShaderModule(nuint size, void* p_code, ReflectShaderModule* p_module);

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    ReflectResult GetShaderModule(nuint size, Ref p_code, Ref<ReflectShaderModule> p_module);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    Ptr<sbyte> SourceLanguage(SpvSourceLanguage_ source_lang);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    sbyte* SourceLanguageRaw(SpvSourceLanguage_ source_lang);
}
