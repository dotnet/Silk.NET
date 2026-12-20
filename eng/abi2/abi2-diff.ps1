#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

$root = Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..' '..') -ErrorAction Stop
$artifacts = Join-Path $root 'artifacts'
$project = Join-Path $root 'sources' 'Shadow' 'AbiCompare' 'Silk.NET.Shadow.AbiCompare.csproj'

foreach ($baseline in Get-ChildItem -LiteralPath "$artifacts/baseline" -Filter '*.dll' -File) {
  $name = $baseline.BaseName
  $built = Join-Path $artifacts 'bin' 'sources' $name 'Debug' 'net10.0' "$name.dll"

  if (-not (Test-Path -LiteralPath $built -PathType Leaf)) {
    Write-Host "Skipped ${name}: $built not found" -ForegroundColor Yellow
    continue
  }

  Write-Host "== $name ==" -ForegroundColor Cyan
  dotnet run --project "$project" -- $baseline.FullName $built --hide-new --hide-unchanged
}
