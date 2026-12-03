#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

# Config
$repoRoot = Join-Path $PSScriptRoot "../../.."
$supportedSubmodules = @(
  "all",

  "assimp",
  "openal-soft",
  "sdl"
)

Push-Location $repoRoot
try {
  # Inputs
  $submodule = ($args.Count -gt 0 -and $args[0]) ? ${args}?[0] : $null

  Write-Host "Supported submodules: $supportedSubmodules"

  if (-not $submodule) {
    Write-Host "Please choose a submodules by providing it as the first argument"
    exit 1
  }

  Write-Host "Chosen submodule: $submodule"
  if (-not ($submodule -in $supportedSubmodules)) {
    Write-Host "Unknown submodule: $submodule"
    exit 1
  }

  # Assimp
  if (($submodule -eq "all") -or ($submodule -eq "openal-soft")) {
    Write-Host TODO
  }

  # OpenAL-Soft
  if (($submodule -eq "all") -or ($submodule -eq "openal-soft")) {
    Write-Host TODO
  }

  # SDL
  if (($submodule -eq "all") -or ($submodule -eq "sdl")) {
    Write-Host TODO
  }
} finally {
  Pop-Location
}
