#!/usr/bin/env pwsh
$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true
Set-StrictMode -Version Latest

& $PSScriptRoot/../../../eng/workflows/update.ps1 spirv-reflect
