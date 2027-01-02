#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

Push-Location $PSScriptRoot
try {
  # Config
  $repoRoot = Join-Path $PSScriptRoot "../../.."
  $submodulePath = Join-Path $repoRoot "eng/submodules/assimp"
  $supportedRuntimes = @(
    "win-arm64",
    "win-x64"

    "android-arm64",
    "android-arm",
    "android-x64",
    "android-x86",
    "linux-arm64",
    "linux-arm",
    "linux-x64",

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
      "-DBUILD_SHARED_LIBS=ON",

      "-DASSIMP_BUILD_TESTS=OFF",
      "-DASSIMP_WARNINGS_AS_ERRORS=OFF",

      "-DASSIMP_BUILD_ZLIB=ON"
    )
  }

  function Get-CMakeAndroidArgs {
    @(
      "-DANDROID_PLATFORM=24"
    )
  }

  function Get-CMakeAppleArgs {
    @(
      # All Apple builds currently fail if ASSIMP_BUILD_ZLIB is enabled
      "-DASSIMP_BUILD_ZLIB=OFF"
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
          Copy-Item (Get-ChildItem build/bin/assimp-*-mt.dll) runtimes/win-arm64/native/Assimp64.dll
        }

        "win-x64" {
          # Build
          & "$vsPath/Common7/Tools/Launch-VsDevShell.ps1" -HostArch amd64 -Arch amd64 -SkipAutomaticLocation
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/shared-toolchain.cmake"
          New-Item -ItemType Directory -Force runtimes/win-x64/native
          Copy-Item (Get-ChildItem build/bin/assimp-*-mt.dll) runtimes/win-x64/native/Assimp64.dll
        }
      }
    }

    $IsLinux {
      Enter-SilkDebianContainer $runtime $PSCommandPath

      switch ($runtime) {
        "android-arm64" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAndroidArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/android-toolchain-arm64-v8a.cmake"
          cmake --install build
          New-Item -ItemType Directory -Force runtimes/android-arm64/native
          Copy-Item build/bin/libassimp.so runtimes/android-arm64/native
        }

        "android-arm" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAndroidArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/android-toolchain-armeabi-v7a.cmake"
          cmake --install build
          New-Item -ItemType Directory -Force runtimes/android-arm/native
          Copy-Item build/bin/libassimp.so runtimes/android-arm/native
        }

        "android-x64" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAndroidArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/android-toolchain-x86_64.cmake"
          cmake --install build
          New-Item -ItemType Directory -Force runtimes/android-x64/native, android
          Copy-Item build/bin/libassimp.so runtimes/android-x64/native
        }

        "android-x86" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAndroidArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/android-toolchain-x86.cmake"
          cmake --install build
          New-Item -ItemType Directory -Force runtimes/android-x86/native
          Copy-Item build/bin/libassimp.so runtimes/android-x86/native
        }

        "linux-arm64" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/zig-toolchain-aarch64-linux-gnu.2.17.cmake"
          New-Item -ItemType Directory -Force runtimes/linux-arm64/native
          Copy-Item build/bin/libassimp.so runtimes/linux-arm64/native
        }

        "linux-arm" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/zig-toolchain-arm-linux-gnueabihf.2.34.cmake"
          New-Item -ItemType Directory -Force runtimes/linux-arm/native
          Copy-Item build/bin/libassimp.so runtimes/linux-arm/native
        }

        "linux-x64" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/zig-toolchain-x86_64-linux-gnu.2.17.cmake"
          New-Item -ItemType Directory -Force runtimes/linux-x64/native
          Copy-Item build/bin/libassimp.so runtimes/linux-x64/native
        }
      }
    }

    $IsMacOS {
      switch ($runtime) {
        "ios" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-ios.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=9.0" "-DBUILD_SHARED_LIBS=OFF"
          New-Item -ItemType Directory -Force runtimes/ios/native
          Copy-Item build/lib/libassimp.a runtimes/ios/native
        }

        "iossimulator" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-ios-simulator.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=9.0" "-DBUILD_SHARED_LIBS=OFF"
          New-Item -ItemType Directory -Force runtimes/iossimulator/native
          Copy-Item build/lib/libassimp.a runtimes/iossimulator/native
        }

        "osx" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-osx.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=10.11"
          New-Item -ItemType Directory -Force runtimes/osx/native
          Copy-Item build/bin/libassimp.dylib runtimes/osx/native
        }

        "tvos" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-tvos.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=9.0" "-DBUILD_SHARED_LIBS=OFF"
          New-Item -ItemType Directory -Force runtimes/tvos/native
          Copy-Item build/lib/libassimp.a runtimes/tvos/native
        }

        "tvossimulator" {
          # Build
          Build-CMake $submodulePath (Get-CMakeSharedArgs) (Get-CMakeAppleArgs) "-DCMAKE_TOOLCHAIN_FILE=$repoRoot/eng/native/cmake/apple-toolchain-tvos-simulator.cmake" "-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64" "-DCMAKE_OSX_DEPLOYMENT_TARGET=9.0" "-DBUILD_SHARED_LIBS=OFF"
          New-Item -ItemType Directory -Force runtimes/tvossimulator/native
          Copy-Item build/lib/libassimp.a runtimes/tvossimulator/native
        }
      }
    }
  }
} finally {
  Pop-Location
}
