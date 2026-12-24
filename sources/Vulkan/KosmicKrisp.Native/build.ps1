#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

Push-Location $PSScriptRoot
try {
  # Config
  $repoRoot = Join-Path $PSScriptRoot "../../.."
  $submodulePath = Join-Path $repoRoot "eng/submodules/mesa"
  $supportedRuntimes = @(
    "osx-arm64"
  )

  # Imports
  . $repoRoot/eng/workflows/native/build-utils.ps1

  # Inputs
  $runtime = ($args.Count -gt 0 -and $args[0]) ? $args[0] : $env:CHOSEN_RUNTIME
  Validate-ChosenRuntime $supportedRuntimes $runtime

  # CMake
  function Get-CMakeSharedArgs {
    @(
      "-DCMAKE_BUILD_TYPE=Release",
      "-DBUILD_SHARED_LIBS=ON"
    )
  }

  switch ($true) {
    $IsMacOS {
      switch ($runtime) {
        "osx-arm64" {
          # Build
          Build-CMake (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-osx.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=26.0"
          New-Item -ItemType Directory -Force runtimes/osx-arm64/native
          Copy-Item build/bin/libassimp.dylib runtimes/osx-arm64/native
        }
      }
    }
  }
} finally {
  Pop-Location
}
