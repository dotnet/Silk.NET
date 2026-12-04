// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvImageChannelOrder_")]
public enum VImageChannelOrder : uint
{
    [NativeName("SpvImageChannelOrderR")]
    OrderR = 0,

    [NativeName("SpvImageChannelOrderA")]
    OrderA = 1,

    [NativeName("SpvImageChannelOrderRG")]
    OrderRG = 2,

    [NativeName("SpvImageChannelOrderRA")]
    OrderRA = 3,

    [NativeName("SpvImageChannelOrderRGB")]
    OrderRgb = 4,

    [NativeName("SpvImageChannelOrderRGBA")]
    OrderRgba = 5,

    [NativeName("SpvImageChannelOrderBGRA")]
    OrderBgra = 6,

    [NativeName("SpvImageChannelOrderARGB")]
    OrderArgb = 7,

    [NativeName("SpvImageChannelOrderIntensity")]
    OrderIntensity = 8,

    [NativeName("SpvImageChannelOrderLuminance")]
    OrderLuminance = 9,

    [NativeName("SpvImageChannelOrderRx")]
    OrderRx = 10,

    [NativeName("SpvImageChannelOrderRGx")]
    OrderRGx = 11,

    [NativeName("SpvImageChannelOrderRGBx")]
    OrderRGBx = 12,

    [NativeName("SpvImageChannelOrderDepth")]
    OrderDepth = 13,

    [NativeName("SpvImageChannelOrderDepthStencil")]
    OrderDepthStencil = 14,

    [NativeName("SpvImageChannelOrdersRGB")]
    OrdersRgb = 15,

    [NativeName("SpvImageChannelOrdersRGBx")]
    OrdersRGBx = 16,

    [NativeName("SpvImageChannelOrdersRGBA")]
    OrdersRgba = 17,

    [NativeName("SpvImageChannelOrdersBGRA")]
    OrdersBgra = 18,

    [NativeName("SpvImageChannelOrderABGR")]
    OrderAbgr = 19,

    [NativeName("SpvImageChannelOrderMax")]
    OrderMax = 2147483647,
}
