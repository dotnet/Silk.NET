#!/usr/bin/env pwsh

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$referenceVersion = "2.23.0"

$artifacts = [IO.Path]::GetFullPath("$PSScriptRoot/../artifacts")
$baseline = "$artifacts/baseline"

$packageIds = Get-ChildItem -LiteralPath "$artifacts/bin/sources" -Directory | Select-Object -ExpandProperty Name
New-Item -ItemType Directory -Path $baseline -Force | Out-Null

foreach ($id in $packageIds)
{
  $url = ('https://www.nuget.org/api/v2/package/{0}/{1}' -f $id, $referenceVersion).TrimEnd('/')
  $nupkg = [IO.Path]::GetTempFileName()
  $zip = $null

  try
  {
    Invoke-WebRequest -Uri $url -OutFile $nupkg -UseBasicParsing
    $zip = [IO.Compression.ZipFile]::OpenRead($nupkg)

    # Only DLLs directly in the folder, so satellite resource assemblies are ignored.
    $dlls = @($zip.Entries | Where-Object { $_.FullName -match '^lib/netstandard2\.0/[^/\\]+\.dll$' })
    if ($dlls.Count -eq 0)
    {
      throw 'no lib/netstandard2.0 DLL in package'
    }

    foreach ($dll in $dlls)
    {
      [IO.Compression.ZipFileExtensions]::ExtractToFile($dll, "$baseline/$( $dll.Name )", $true)
      Write-Host "Saved $id -> $( $dll.Name )"
    }
  }
  catch
  {
    Write-Host "Skipped ${id}: $( $_.Exception.Message )" -ForegroundColor Yellow
  }
  finally
  {
    if ($zip)
    {
      $zip.Dispose()
    }
    Remove-Item -LiteralPath $nupkg -Force -ErrorAction SilentlyContinue
  }
}
