#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

# Based on https://github.com/dotnet/Silk.NET/blob/main/build/nuke/Native/MoltenVK.cs

Push-Location $PSScriptRoot
try {
  # Config
  $repoRoot = Join-Path $PSScriptRoot "../../.."
  $submodulePath = Join-Path $repoRoot "eng/submodules/moltenvk"
  $supportedRuntimes = @(
    "ios",
    "iossimulator",
    "maccatalyst",
    "osx",
    "tvos",
    "tvossimulator"
  )

  # Imports
  . $repoRoot/eng/workflows/native/build-utils.ps1

  # Inputs
  $runtime = ($args.Count -gt 0 -and $args[0]) ? $args[0] : $env:CHOSEN_RUNTIME
  Validate-ChosenRuntime $supportedRuntimes $runtime

  # Build
  function Build-MoltenVK {
    param([string]$platform)

    Push-Location $submodulePath
    try {
      ./fetchDependencies "--$platform"
      make $platform
    } finally {
      Pop-Location
    }
  }

  $packagePath = "$submodulePath/Package/Release/MoltenVK"
  $xcFrameworkPath = "$packagePath/static/MoltenVK.xcframework"

  switch ($true) {
    $IsMacOS {
      switch ($runtime) {
        "ios" {
          # Build
          Build-MoltenVK "ios"
          New-Item -ItemType Directory -Force runtimes/ios/native
          Copy-Item $xcFrameworkPath/ios-arm64/libMoltenVK.a runtimes/ios/native
        }

        "iossimulator" {
          # Build
          Build-MoltenVK "iossim"
          New-Item -ItemType Directory -Force runtimes/iossimulator/native
          Copy-Item $xcFrameworkPath/ios-arm64_x86_64-simulator/libMoltenVK.a runtimes/iossimulator/native
        }

        "maccatalyst" {
          # Build
          Build-MoltenVK "maccat"
          New-Item -ItemType Directory -Force runtimes/maccatalyst/native
          Copy-Item $xcFrameworkPath/ios-arm64_x86_64-maccatalyst/libMoltenVK.a runtimes/maccatalyst/native
        }

        "osx" {
          # Build
          Build-MoltenVK "macos"
          New-Item -ItemType Directory -Force runtimes/osx/native
          Copy-Item $packagePath/dynamic/dylib/macOS/libMoltenVK.dylib runtimes/osx/native
          Copy-Item $packagePath/dynamic/dylib/macOS/MoltenVK_icd.json runtimes/osx/native

          strip -Sx -no_code_signature_warning runtimes/osx/native/libMoltenVK.dylib
          codesign --remove-signature runtimes/osx/native/libMoltenVK.dylib
          codesign --sign - runtimes/osx/native/libMoltenVK.dylib
        }

        "tvos" {
          # Build
          Build-MoltenVK "tvos"
          New-Item -ItemType Directory -Force runtimes/tvos/native
          Copy-Item $xcFrameworkPath/tvos-arm64_arm64e/libMoltenVK.a runtimes/tvos/native
        }

        "tvossimulator" {
          # Build
          Build-MoltenVK "tvossim"
          New-Item -ItemType Directory -Force runtimes/tvossimulator/native
          Copy-Item $xcFrameworkPath/tvos-arm64_x86_64-simulator/libMoltenVK.a runtimes/tvossimulator/native
        }
      }
    }
  }
} finally {
  Pop-Location
}
