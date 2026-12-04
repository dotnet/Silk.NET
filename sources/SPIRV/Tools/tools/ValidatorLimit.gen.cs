// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_validator_limit")]
public enum ValidatorLimit : uint
{
    [NativeName("spv_validator_limit_max_struct_members")]
    StructMembers = 0,

    [NativeName("spv_validator_limit_max_struct_depth")]
    StructDepth = 1,

    [NativeName("spv_validator_limit_max_local_variables")]
    LocalVariables = 2,

    [NativeName("spv_validator_limit_max_global_variables")]
    GlobalVariables = 3,

    [NativeName("spv_validator_limit_max_switch_branches")]
    SwitchBranches = 4,

    [NativeName("spv_validator_limit_max_function_args")]
    FunctionArgs = 5,

    [NativeName("spv_validator_limit_max_control_flow_nesting_depth")]
    ControlFlowNestingDepth = 6,

    [NativeName("spv_validator_limit_max_access_chain_indexes")]
    AccessChainIndexes = 7,

    [NativeName("spv_validator_limit_max_id_bound")]
    IdBound = 8,
}
