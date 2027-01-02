#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

Push-Location $PSScriptRoot
try {
  # Config
  $repoRoot = Join-Path $PSScriptRoot "../../.."
  $submodulePath = Join-Path $repoRoot "eng/submodules/shaderc"
  $glslangSubmodulePath = ([string](Resolve-Path "$repoRoot/eng/submodules/glslang")).Replace("\", "/")
  $spirvHeadersSubmodulePath = ([string](Resolve-Path "$repoRoot/eng/submodules/spirv-headers")).Replace("\", "/")
  $spirvToolsSubmodulePath = ([string](Resolve-Path "$repoRoot/eng/submodules/spirv-tools")).Replace("\", "/")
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
      "-DCMAKE_BUILD_TYPE=Release",

      "-DSHADERC_SKIP_TESTS=ON",
      "-DSHADERC_SKIP_EXAMPLES=ON",
      "-DSHADERC_SKIP_EXECUTABLES=ON",

      "-DSHADERC_GLSLANG_DIR=$glslangSubmodulePath",
      "-DSPIRV-Headers_SOURCE_DIR=$spirvHeadersSubmodulePath",
      "-DSHADERC_SPIRV_TOOLS_DIR=$spirvToolsSubmodulePath"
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
          Copy-Item build/libshaderc/shaderc_shared.dll  runtimes/win-arm64/native/shaderc_shared.dll
        }

        "win-x64" {
          # Build
          & "$vsPath/Common7/Tools/Launch-VsDevShell.ps1" -HostArch amd64 -Arch amd64 -SkipAutomaticLocation
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/shared-toolchain.cmake"
          New-Item -ItemType Directory -Force runtimes/win-x64/native
          Copy-Item build/libshaderc/shaderc_shared.dll  runtimes/win-x64/native/shaderc_shared.dll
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
          Copy-Item build/libshaderc/libshaderc_shared.so  runtimes/linux-arm64/native/libshaderc_shared.so
        }

        # Note: This build is not defined in builds.json
        # https://github.com/KhronosGroup/glslang/blob/main/SPIRV/doc.cpp takes 27 GB of RAM to compile...
        "linux-arm" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/zig-toolchain-arm-linux-gnueabihf.2.34.cmake"
          New-Item -ItemType Directory -Force runtimes/linux-arm/native
          Copy-Item build/libshaderc/libshaderc_shared.so  runtimes/linux-arm/native/libshaderc_shared.so
        }

        "linux-x64" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/zig-toolchain-x86_64-linux-gnu.2.17.cmake"
          New-Item -ItemType Directory -Force runtimes/linux-x64/native
          Copy-Item build/libshaderc/libshaderc_shared.so  runtimes/linux-x64/native/libshaderc_shared.so
        }
      }
    }

    $IsMacOS {
      switch ($runtime) {
        "osx" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-osx.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=10.15"
          New-Item -ItemType Directory -Force runtimes/osx/native
          Copy-Item build/libshaderc/libshaderc_shared.dylib  runtimes/osx/native/libshaderc_shared.dylib
        }
      }
    }
  }
} finally {
  Pop-Location
}
