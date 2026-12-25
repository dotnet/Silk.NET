#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

# The default behavior is to identify which channel the current tracked commit is part of,
# then update to the latest tag in that channel.
#
# If the current commit is untagged, then the latest commit in the default branch is used.
# The version generated for these untagged commits also include the commit distance for proper version sorting and commit SHA for clarity.

# Config
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "../..")
$supportedDependencies = @(
  "all",

  "assimp",

  "mesa",
  "kosmic-krisp",

  "moltenvk",

  "openal-soft",

  "sdl",

  "shaderc",

  "spirv",
  "spirv-cross",
  "spirv-headers",
  "spirv-reflect",
  "spirv-tools",

  "vma"
)

# Utilities
function Initialize-Submodule {
  $submodulePath = $args[0]

  git submodule update --init --recursive --depth 1 $submodulePath
  git fetch --all --tags --force
}

function Get-Version {
  $channels = $args[0]

  $commit = git rev-parse --short HEAD
  $closestVersion = $null
  $closestCommitDistance = $null

  foreach ($channel in $channels.GetEnumerator()) {
    $regex = $channel.Value.regex
    $suffix = $channel.Value.suffix

    # Find all tags, in the channel, that the current commit contains
    $tags = @(git tag --merged=HEAD --sort=-creatordate) |
      Where-Object { $_ -match "^$regex(-((?<count>\d+)-(?<commit>[a-z0-9]+)))?$" } |
      ForEach-Object { @{
        match = $matches
        commitDistance = [int](git rev-list --count "$($matches.0)..HEAD")
      } }

    $closestTag = $tags |
      # Sort ascending
      Sort-Object commitDistance |
      # Then take the closest tag
      Select-Object -first 1

    if (-not $closestTag) {
      continue
    }

    if ((-not $closestVersion) -or ($closestTag.commitDistance -lt $closestCommitDistance)) {
      $version = "$($closestTag.match.version)"
      $isUntagged = -not ($closestTag.commitDistance -eq 0)
      if ($isUntagged) {
        $version += ".$($closestTag.commitDistance)-$commit"
      }
      $version += $suffix

      $closestCommitDistance = $closestTag.commitDistance
      $closestVersion = @{
        version = $version
        channel = $isUntagged ? $null : $channel.Key
      }
    }
  }

  if (-not $closestVersion) {
    Write-Error "Failed to identify version"
    exit 1
  }

  return $closestVersion
}

function Update-TrackedCommit {
  $channels = $args[0]
  $channel = $args[1]
  $defaultBranch = $args[2]

  if ($channel -eq $null) {
    git checkout "$(git rev-parse "origin/$defaultBranch")"
  } else {
    $regex = $channels[$channel].regex
    $latest = (git for-each-ref --sort=-version:refname) | Where-Object { $_ -match "^(?<commit>.+) .+refs/tags/$regex$" } | ForEach-Object { $matches } | Select-Object -first 1
    git checkout $latest.commit
  }
}

function Update-Submodule {
  # Config
  $submodulePath = $args[0]
  $versionFile = $args[1]
  $defaultBranch = $args[2]
  $channels = $args[3]

  Push-Location $submodulePath
  try {
    # Submodule
    Write-Host "Updating submodule: $submodulePath"
    Initialize-Submodule $submodulePath

    # Get channel
    $previousVersion = Get-Version $channels
    Write-Host "Previous version: $($previousVersion.version)"
    Write-Host "Detected channel: $($previousVersion.channel ? $previousVersion.channel : "<none>")"

    # Update
    Update-TrackedCommit $channels $previousVersion.channel $defaultBranch

    # Write version
    $newVersion = Get-Version $channels
    Write-Host "New version: $($newVersion.version)"
    if ($versionFile) {
      $newVersion.version > $versionFile
    }
  } finally {
    Pop-Location
  }

  git add $submodulePath
  if ($versionFile) {
    git add $versionFile
  }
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
    $submodulePath = Join-Path $repoRoot "eng/submodules/assimp"
    $versionFile = Join-Path $repoRoot "sources/Assimp/Native/version.txt"
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
        regex = "v(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # Mesa/KosmicKrisp
  if ($dependency -in @("all", "mesa", "kosmic-krisp")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/mesa"
    $versionFile = Join-Path $repoRoot "sources/Vulkan/KosmicKrisp.Native/version.txt"
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
        regex = "mesa-(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # MoltenVK
  if ($dependency -in @("all", "moltenvk")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/moltenvk"
    $versionFile = Join-Path $repoRoot "sources/Vulkan/MoltenVK.Native/version.txt"
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
        regex = "v(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # OpenAL-Soft
  if ($dependency -in @("all", "openal-soft")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/openal-soft"
    $versionFile = Join-Path $repoRoot "sources/OpenAL/Soft.Native/version.txt"
    $defaultBranch = "master"
    $channels = [ordered]@{
      release = @{
        regex = "(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # SDL
  if ($dependency -in @("all", "sdl")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/sdl"
    $versionFile = Join-Path $repoRoot "sources/SDL/Native/version.txt"
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
        regex = "release-(?<version>3\.[0-9.]+)"
        suffix = ""
      }
      prerelease = @{
        regex = "prerelease-(?<version>3\.[0-9.]+)"
        suffix = "-prerelease"
      }
      preview = @{
        regex = "preview-(?<version>3\.[0-9.]+)"
        suffix = "-preview"
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # Shaderc
  if ($dependency -in @("all", "shaderc")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/shaderc"
    $versionFile = Join-Path $repoRoot "sources/Shaderc/Shaderc.Native/version.txt"
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
       regex = "v(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # SPIRV Cross
  if ($dependency -in @("all", "spirv", "spirv-cross")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/spirv-cross"
    $versionFile = Join-Path $repoRoot "sources/SPIRV/Cross.Native/version.txt"
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
        regex = "vulkan-sdk-(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # SPIRV Headers
  if ($dependency -in @("all", "spirv", "spirv-headers")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/spirv-headers"
    $versionFile = $null
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
        regex = "vulkan-sdk-(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # SPIRV Reflect
  if ($dependency -in @("all", "spirv", "spirv-reflect")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/spirv-reflect"
    $versionFile = Join-Path $repoRoot "sources/SPIRV/Reflect.Native/version.txt"
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
        regex = "vulkan-sdk-(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # SPIRV Tools
  if ($dependency -in @("all", "spirv", "spirv-tools")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/spirv-tools"
    $versionFile = Join-Path $repoRoot "sources/SPIRV/Tools.Native/version.txt"
    $defaultBranch = "main"
    $channels = [ordered]@{
      release = @{
        regex = "vulkan-sdk-(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }

  # VMA
  if ($dependency -in @("all", "vma")) {
    $submodulePath = Join-Path $repoRoot "eng/submodules/vulkan-memory-allocator"
    $versionFile = Join-Path $repoRoot "sources/Vulkan/VMA.Native/version.txt"
    $defaultBranch = "master"
    $channels = [ordered]@{
      release = @{
       regex = "v(?<version>[0-9.]+)"
        suffix = ""
      }
    }

    Update-Submodule $submodulePath $versionFile $defaultBranch $channels
  }
} finally {
  Pop-Location
}
