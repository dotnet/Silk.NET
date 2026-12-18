# Shadow

Shadow is Silk.NET's IL-level post-processing pipeline, primarily implementing the [3.0 Compatibility & Migration](https://github.com/dotnet/Silk.NET/blob/4092ca065cc1bae8606c54ea227d8d4eaf1d881b/documentation/proposals/Proposal%20-%203.0%20Migration%20and%20Compatibility.md)
proposal (referred to herein as "ABI2" or the "Shadow ABI"), although it is also used for some API improvements that are
only achievable via IL post-processing.

## AbiCompare

Compares the ABI between a base assembly (e.g. 2.X) and a new assembly (e.g. 3.0). Denotes removals and additions
(configurable using the command line) and a compatibility percentage.

You can install this as a .NET tool: `dotnet tool install -g Silk.NET.Shadow.AbiCompare` and then use as
`dotnet abicompare`.

## Shadow

The IL post-processor itself. It modifies both reference assemblies and implementation assemblies. Currently implements
the following steps:
- [ ] Merges members of types marked with `Shadow<T>` into `T` for both assemblies (ABI2)
- [ ] Removes types marked with `Shadow<T>` from both assemblies (ABI2)
- [ ] Removes members marked with `Shadow` (non-generic) from reference assemblies (ABI2)
- [ ] Converts explicit interface implementations

## Tasks

MSBuild Tasks for running Shadow. You can also reference Silk.NET.Shadow directly and use it in a single-file
application. It is not an installable dotnet tool today.
