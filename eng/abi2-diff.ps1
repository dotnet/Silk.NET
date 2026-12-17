#!/usr/bin/env pwsh

$artifacts = [IO.Path]::GetFullPath("$PSScriptRoot/../artifacts")

foreach ($baseline in Get-ChildItem -LiteralPath "$artifacts/baseline" -Filter '*.dll' -File) {
  $name = $baseline.BaseName
  $built = [IO.Path]::GetFullPath("$artifacts/bin/sources/$name/Debug/net10.0/$name.dll")

  if (-not (Test-Path -LiteralPath $built -PathType Leaf)) {
    Write-Host "Skipped ${name}: $built not found" -ForegroundColor Yellow
    continue
  }

  Write-Host "== $name ==" -ForegroundColor Cyan
  dotnet run --project "$PSScriptRoot/../sources/Shadow/AbiCompare/Silk.NET.Shadow.AbiCompare.csproj" -- $baseline.FullName $built --hide-new --hide-unchanged
}
