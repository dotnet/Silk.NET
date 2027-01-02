#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

Push-Location $PSScriptRoot
try {
  # Config
  $repoRoot = Join-Path $PSScriptRoot "../../.."
  $headersSubmodulePath = ([string](Resolve-Path "$repoRoot/eng/submodules/spirv-headers")).Replace("\", "/")
  $submodulePath = Join-Path $repoRoot "eng/submodules/spirv-tools"
  $supportedRuntimes = @(
    "win-arm64",
    "win-x64"

    "linux-arm64",
    "linux-arm",
    "linux-x64",

    "osx"
  )

  # Imports
  . $repoRoot/eng/workflows/native/build-utils.ps1

  # Inputs
  $runtime = ($args.Count -gt 0 -and $args[0]) ? $args[0] : $env:CHOSEN_RUNTIME
  Validate-ChosenRuntime $supportedRuntimes $runtime

  # CMake
  function Get-CMakeSharedArgs {
    @(
      # The shared library build depends on the static library build
      "-DCMAKE_BUILD_TYPE=Release",
      "-DBUILD_SHARED_LIBS=ON",
      "-DSPIRV_TOOLS_BUILD_STATIC=ON",

      "-DSPIRV_SKIP_EXECUTABLES=ON",
      "-DSPIRV_SKIP_TESTS=ON",

      "-DSPIRV-Headers_SOURCE_DIR=$headersSubmodulePath"
    )
  }

  switch ($true) {
    $IsWindows {
      $vsPath = & "${env:ProgramFiles(x86)}/Microsoft Visual Studio/Installer/vswhere.exe" -latest -products "*" -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath

      switch ($runtime) {
        "win-arm64" {
          # Build
          & "$vsPath/Common7/Tools/Launch-VsDevShell.ps1" -HostArch amd64 -Arch arm64 -SkipAutomaticLocation
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/shared-toolchain.cmake"
          New-Item -ItemType Directory -Force runtimes/win-arm64/native
          Copy-Item build/source/SPIRV-Tools-shared.dll  runtimes/win-arm64/native/spirv-tools.dll
        }

        "win-x64" {
          # Build
          & "$vsPath/Common7/Tools/Launch-VsDevShell.ps1" -HostArch amd64 -Arch amd64 -SkipAutomaticLocation
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/shared-toolchain.cmake"
          New-Item -ItemType Directory -Force runtimes/win-x64/native
          Copy-Item build/source/SPIRV-Tools-shared.dll  runtimes/win-x64/native/spirv-tools.dll
        }
      }
    }

    $IsLinux {
      Enter-SilkDebianContainer $runtime $PSCommandPath

      switch ($runtime) {
        "linux-arm64" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/zig-toolchain-aarch64-linux-gnu.2.17.cmake"
          New-Item -ItemType Directory -Force runtimes/linux-arm64/native
          Copy-Item build/source/libSPIRV-Tools-shared.so  runtimes/linux-arm64/native/libspirv-tools.so
        }

        "linux-arm" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/zig-toolchain-arm-linux-gnueabihf.2.34.cmake"
          New-Item -ItemType Directory -Force runtimes/linux-arm/native
          Copy-Item build/source/libSPIRV-Tools-shared.so  runtimes/linux-arm/native/libspirv-tools.so
        }

        "linux-x64" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/zig-toolchain-x86_64-linux-gnu.2.17.cmake"
          New-Item -ItemType Directory -Force runtimes/linux-x64/native
          Copy-Item build/source/libSPIRV-Tools-shared.so  runtimes/linux-x64/native/libspirv-tools.so
        }
      }
    }

    $IsMacOS {
      switch ($runtime) {
        "osx" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-osx.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=10.11"
          New-Item -ItemType Directory -Force runtimes/osx/native
          Copy-Item build/source/libSPIRV-Tools-shared.dylib  runtimes/osx/native/libspirv-tools.dylib
        }
      }
    }
  }
} finally {
  Pop-Location
}
