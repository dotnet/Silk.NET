// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.Core.Loader;

namespace Silk.NET.Assimp;

public partial class Assimp
{
    static Assimp()
    {
        LoaderInterface.RegisterAlternativeName("assimp", "Assimp64");
        LoaderInterface.RegisterAlternativeName("assimp", "Assimp32");
    }
}
