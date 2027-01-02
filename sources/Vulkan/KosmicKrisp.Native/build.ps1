#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

# Based on https://docs.mesa3d.org/drivers/kosmickrisp.html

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

  switch ($true) {
    $IsMacOS {
      switch ($runtime) {
        "osx-arm64" {
          # Dependencies
          brew install meson cmake pkg-config libclc llvm spirv-llvm-translator spirv-tools

          python3 -m venv .venv
          . .venv/bin/activate.ps1
          pip install mako packaging pyyaml

          $env:PATH = "$(brew --prefix llvm)/bin:$env:PATH"
          $env:MACOSX_DEPLOYMENT_TARGET = "26.0"

          # Build
          Remove-Item -Recurse -Force build -ErrorAction Ignore
          meson setup build $submodulePath "--buildtype=release" "-Dplatforms=macos" "-Dvulkan-drivers=kosmickrisp" "-Dgallium-drivers=" "-Dopengl=false" "-Dzstd=disabled" "--prefer-static"

          # Avoid CI memory limitations by limiting parallelism
          $parallelArgs = $env:CI ? @("-j", "1") : @()
          meson compile -C build $parallelArgs

          # Outputs
          New-Item -ItemType Directory -Force runtimes/osx-arm64/native
          Copy-Item build/src/kosmickrisp/vulkan/libvulkan_kosmickrisp.dylib runtimes/osx-arm64/native
          Copy-Item build/src/kosmickrisp/vulkan/kosmickrisp_mesa_icd.* runtimes/osx-arm64/native/kosmickrisp_mesa_icd.json

          strip -Sx -no_code_signature_warning runtimes/osx-arm64/native/libvulkan_kosmickrisp.dylib
          codesign --remove-signature runtimes/osx-arm64/native/libvulkan_kosmickrisp.dylib
          codesign --sign - runtimes/osx-arm64/native/libvulkan_kosmickrisp.dylib

          # ICD
          $manifestPath = "runtimes/osx-arm64/native/kosmickrisp_mesa_icd.json"
          $manifest = Get-Content $manifestPath -Raw | ConvertFrom-Json
          $manifest.ICD.library_path = "./libvulkan_kosmickrisp.dylib"
          $manifest | ConvertTo-Json | Set-Content $manifestPath
        }
      }
    }
  }
} finally {
  Pop-Location
}
