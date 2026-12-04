// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvGroupOperation_")]
public enum VGroupOperation : uint
{
    [NativeName("SpvGroupOperationReduce")]
    Reduce = 0,

    [NativeName("SpvGroupOperationInclusiveScan")]
    InclusiveScan = 1,

    [NativeName("SpvGroupOperationExclusiveScan")]
    ExclusiveScan = 2,

    [NativeName("SpvGroupOperationClusteredReduce")]
    ClusteredReduce = 3,

    [NativeName("SpvGroupOperationPartitionedReduceEXT")]
    PartitionedReduceExt = 6,

    [NativeName("SpvGroupOperationPartitionedReduceNV")]
    PartitionedReduceNV = 6,

    [NativeName("SpvGroupOperationPartitionedInclusiveScanEXT")]
    PartitionedInclusiveScanExt = 7,

    [NativeName("SpvGroupOperationPartitionedInclusiveScanNV")]
    PartitionedInclusiveScanNV = 7,

    [NativeName("SpvGroupOperationPartitionedExclusiveScanEXT")]
    PartitionedExclusiveScanExt = 8,

    [NativeName("SpvGroupOperationPartitionedExclusiveScanNV")]
    PartitionedExclusiveScanNV = 8,

    [NativeName("SpvGroupOperationMax")]
    Max = 2147483647,
}
