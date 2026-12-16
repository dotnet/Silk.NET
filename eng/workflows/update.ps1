#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

# Config
$repoRoot = "$PSScriptRoot../../.."
$supportedDependencies = @(
  "all",

  "assimp",

  "openal-soft",

  "sdl",

  "spirv",
  "spirv-cross",
  "spirv-headers",
  "spirv-reflect",
  "spirv-tools"
)

# Utilities
function Initialize-Submodule {
  $submodulePath = $args[0]

  if (-not (Test-Path "$submodulePath/CMakeLists.txt")) {
    git submodule update --init --recursive --depth 1 $submodulePath
  }
}

# git for-each-ref --sort=-committerdate | Where-Object { $_ -match "^(?<commit>.+) .+refs/tags/vulkan-sdk-(?<version>.*)$" } | ForEach-Object { $matches } | Select-Object -first 1

function Get-Version {
  $channels = $args[0]

  $gitDescribe = (git describe --tags)
  foreach ($channel in $channels.GetEnumerator()) {
    $regex = $channel.Key
    $suffix = $channel.Value

    $current = (git describe --tags) -match "$regex(-((?<count>\d+)-(?<commit>[a-z0-9]+)))?" | ForEach-Object { $matches } | Select-Object -first 1
    $version = "$($current.version)"

    $isUntagged = "commit" -in $current.Keys
    if ($isUntagged) {
      $version += "-$($current.commit)"
    }
    $version += $suffix

    return @{
      version = $version
      channel = $isUntagged ? $null : $channel
    }
  }
}

function Get-Latest {

}

Push-Location $repoRoot
try {
  # Inputs
  $dependency = ($args.Count -gt 0 -and $args[0]) ? ${args}?[0] : $null

  Write-Host "Supported dependencies: $supportedDependencies"

  if (-not $dependency) {
    Write-Host "Please choose a dependency to update by providing it as the first argument"
    exit 1
  }

  Write-Host "Chosen dependency: $dependency"
  if (-not ($dependency -in $supportedDependencies)) {
    Write-Host "Unknown dependency: $dependency"
    exit 1
  }

  # Assimp
  if ($dependency -in @("all", "assimp")) {
    # Config
    $submodulePath = "$repoRoot/eng/submodules/assimp"
    $versionFile = "$repoRoot/sources/Assimp/Native/version.txt"

    # Submodule
    Initialize-Submodule $submodulePath

    # Update
    Push-Location $submodulePath
    try {
      git fetch --tags

      # Handles tagged releases and untagged commits
      $latest = @(-split (git for-each-ref --sort=-committerdate --count=1 --contains=HEAD "refs/tags/v[0-9]*"))
      if (($latest.Count -eq 0 -or -not $latest[0]) -and (Get-Content $versionFile -Raw) -like "*-*") {
        git fetch origin master
        $latest = @(-split "FETCH_HEAD")
      }

      if ($latest.Count -gt 0 -and $latest[0]) {
        git checkout $latest[0]
        (git describe --tags --match "v[0-9]*").substring(1) -replace "-[0-9]+\-", "-" > $versionFile
      }
    } finally {
      Pop-Location
    }
    git add $submodulePath $versionFile
  }

  # OpenAL-Soft
  if ($dependency -in @("all", "openal-soft")) {
    # Config
    $submodulePath = "$repoRoot/eng/submodules/openal-soft"
    $versionFile = "$repoRoot/sources/OpenAL/Soft.Native/version.txt"

    # Submodule
    Initialize-Submodule $submodulePath

    # Update
    Push-Location $submodulePath
    try {
      git fetch --tags

      # Handles tagged releases and untagged commits
      $latest = @(-split (git for-each-ref --sort=-committerdate --count=1 --contains=HEAD "refs/tags/[0-9]*"))
      if (($latest.Count -eq 0 -or -not $latest[0]) -and (Get-Content $versionFile -Raw) -like "*-*") {
        git fetch origin master
        $latest = @("FETCH_HEAD")
      }

      if ($latest.Count -gt 0 -and $latest[0]) {
        git checkout $latest[0]
        (git describe --tags --match "[0-9]*") -replace "-[0-9]+-", "-" > $versionFile
      }
    } finally {
      Pop-Location
    }
    git add $submodulePath $versionFile
  }

  # SDL
  if ($dependency -in @("all", "sdl")) {
    # Config
    $submodulePath = "$repoRoot/eng/submodules/sdl"
    $versionFile = "$repoRoot/sources/SDL/Native/version.txt"

    # Submodule
    Initialize-Submodule $submodulePath

    # Update
    Push-Location $submodulePath
    try {
      git fetch --tags

      # Handles release and preview tags
      $latest = @(-split (git for-each-ref --sort=-committerdate --count=1 --contains=HEAD "refs/tags/release-3*"))
      if (($latest.Count -eq 0 -or -not $latest[0]) -and (git describe --tags --exact-match) -like "preview-*") {
        $latest = @(-split (git for-each-ref --sort=-committerdate --count=1 --contains=HEAD "refs/tags/preview-3*"))
      }

      if ($latest.Count -gt 0 -and $latest[0]) {
        git checkout $latest[0]
        $tag = git describe --tags --exact-match
        if ($tag -like "preview-*") {
          "$($tag.Substring(8))-preview" > $versionFile
        } else {
          $tag.Substring(8) > $versionFile
        }
      }
    } finally {
      Pop-Location
    }
    git add $submodulePath $versionFile
  }

  # SPIRV Cross
  if ($dependency -in @("all", "spirv", "spirv-cross")) {
    # Config
    $submodulePath = "$repoRoot/eng/submodules/spirv-cross"
    $versionFile = "$repoRoot/sources/SPIRV/Cross.Native/version.txt"
    $channels = [ordered]@{
      "vulkan-sdk-(?<version>[0-9.]+)" = ""
    }

    Push-Location $submodulePath
    try {
      # Submodule
      Initialize-Submodule $submodulePath

      # Update
      git fetch --tags
      $currentVersion = Get-Version $channels
    } finally {
      Pop-Location
    }

#
#
#     # Update
#     Push-Location $submodulePath
#     try {
#       git fetch --tags
#
#       # Handles tagged releases and untagged commits
#       $latest = @(-split (git for-each-ref --sort=-committerdate --count=1 --contains=HEAD "refs/tags/vulkan-sdk-[0-9]*"))
#       if (($latest.Count -eq 0 -or -not $latest[0]) -and (Get-Content $versionFile -Raw) -like "*-*") {
#         git fetch origin master
#         $latest = @(-split "FETCH_HEAD")
#       }
#
#       if ($latest.Count -gt 0 -and $latest[0]) {
#         git checkout $latest[0]
#         (git describe --tags --match "vulkan-sdk-[0-9]*").substring(11) -replace "-[0-9]+\-", "-" > $versionFile
#       }
#     } finally {
#       Pop-Location
#     }
#     git add $submodulePath $versionFile
  }

  # SPIRV Headers
  # TODO
  if ($dependency -in @("all", "spirv", "spirv-headers")) {
    # Config
    $submodulePath = "$repoRoot/eng/submodules/spirv-headers"
    $versionFile = "$repoRoot/sources/SPIRV/Cross.Native/version.txt"

    # Submodule
    Initialize-Submodule $submodulePath

    # Update
    Push-Location $submodulePath
    try {
      git fetch --tags

      # Handles tagged releases and untagged commits
      $latest = @(-split (git for-each-ref --sort=-committerdate --count=1 --contains=HEAD "refs/tags/vulkan-sdk-[0-9]*"))
      if (($latest.Count -eq 0 -or -not $latest[0]) -and (Get-Content $versionFile -Raw) -like "*-*") {
        git fetch origin master
        $latest = @(-split "FETCH_HEAD")
      }

      if ($latest.Count -gt 0 -and $latest[0]) {
        git checkout $latest[0]
        (git describe --tags --match "vulkan-sdk-[0-9]*").substring(11) -replace "-[0-9]+\-", "-" > $versionFile
      }
    } finally {
      Pop-Location
    }
    git add $submodulePath $versionFile
  }

  # SPIRV Reflect
  if ($dependency -in @("all", "spirv", "spirv-reflect")) {
    # Config
    $submodulePath = "$repoRoot/eng/submodules/spirv-reflect"
    $versionFile = "$repoRoot/sources/SPIRV/Reflect.Native/version.txt"

    # Submodule
    Initialize-Submodule $submodulePath

    # Update
    Push-Location $submodulePath
    try {
      git fetch --tags

      # Handles tagged releases and untagged commits
      $latest = @(-split (git for-each-ref --sort=-committerdate --count=1 --contains=HEAD "refs/tags/vulkan-sdk-[0-9]*"))
      if (($latest.Count -eq 0 -or -not $latest[0]) -and (Get-Content $versionFile -Raw) -like "*-*") {
        git fetch origin master
        $latest = @(-split "FETCH_HEAD")
      }

      if ($latest.Count -gt 0 -and $latest[0]) {
        git checkout $latest[0]
        (git describe --tags --match "vulkan-sdk-[0-9]*").substring(11) -replace "-[0-9]+\-", "-" > $versionFile
      }
    } finally {
      Pop-Location
    }
    git add $submodulePath $versionFile
  }

  # SPIRV Tools
  if ($dependency -in @("all", "spirv", "spirv-tools")) {
    # Config
    $submodulePath = "$repoRoot/eng/submodules/spirv-tools"
    $versionFile = "$repoRoot/sources/SPIRV/Tools.Native/version.txt"

    # Submodule
    Initialize-Submodule $submodulePath

    # Update
    Push-Location $submodulePath
    try {
      git fetch --tags

      # Handles tagged releases and untagged commits
      $latest = @(-split (git for-each-ref --sort=-committerdate --count=1 --contains=HEAD "refs/tags/vulkan-sdk-[0-9]*"))
      if (($latest.Count -eq 0 -or -not $latest[0]) -and (Get-Content $versionFile -Raw) -like "*-*") {
        git fetch origin master
        $latest = @(-split "FETCH_HEAD")
      }

      if ($latest.Count -gt 0 -and $latest[0]) {
        git checkout $latest[0]
        (git describe --tags --match "vulkan-sdk-[0-9]*").substring(11) -replace "-[0-9]+\-", "-" > $versionFile
      }
    } finally {
      Pop-Location
    }
    git add $submodulePath $versionFile
  }
} finally {
  Pop-Location
}

# TODO: Probably add utility functions for:
# 1. Getting the current version (from the tracked commit, not the version file since the version file doesn't always exist)
#    - This should take a list of regexes to match on. The regex should have a (?<Version>) capture group.
# 2. Updating to the next valid version
# 3. Writing to the version file, if specified.
