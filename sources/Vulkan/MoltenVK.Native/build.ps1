#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

Push-Location $PSScriptRoot
try {
  # Config
  $repoRoot = Join-Path $PSScriptRoot "../../.."
  $submodulePath = Join-Path $repoRoot "eng/submodules/moltenvk"
  $supportedRuntimes = @(
    "ios",
    "iossimulator",
    "osx",
    "tvos",
    "tvossimulator"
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

    $IsMacOS {
      switch ($runtime) {
        "ios" {
          # Build
          Build-CMake (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-ios.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=9.0" "-DBUILD_SHARED_LIBS=OFF"
          New-Item -ItemType Directory -Force runtimes/ios/native
          Copy-Item build/lib/libassimp.a runtimes/ios/native
        }

        "iossimulator" {
          # Build
          Build-CMake (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-ios-simulator.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=9.0" "-DBUILD_SHARED_LIBS=OFF"
          New-Item -ItemType Directory -Force runtimes/iossimulator/native
          Copy-Item build/lib/libassimp.a runtimes/iossimulator/native
        }

        "osx" {
          # Build
          Build-CMake (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-osx.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=10.11"
          New-Item -ItemType Directory -Force runtimes/osx/native
          Copy-Item build/bin/libassimp.dylib runtimes/osx/native
        }

        "tvos" {
          # Build
          Build-CMake (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-tvos.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=9.0" "-DBUILD_SHARED_LIBS=OFF"
          New-Item -ItemType Directory -Force runtimes/tvos/native
          Copy-Item build/lib/libassimp.a runtimes/tvos/native
        }

        "tvossimulator" {
          # Build
          Build-CMake (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-tvos-simulator.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=9.0" "-DBUILD_SHARED_LIBS=OFF"
          New-Item -ItemType Directory -Force runtimes/tvossimulator/native
          Copy-Item build/lib/libassimp.a runtimes/tvossimulator/native
        }
      }
    }
  }
} finally {
  Pop-Location
}
