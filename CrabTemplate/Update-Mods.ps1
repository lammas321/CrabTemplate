# Copies this template's Build/CrabMod.targets into every mod that has one
param(
    [string]$ModProjectsDir = (Split-Path $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'

$newest = Join-Path $PSScriptRoot 'Build/CrabMod.targets'
$newestHash = (Get-FileHash -LiteralPath $newest).Hash

foreach ($folder in Get-ChildItem -LiteralPath $ModProjectsDir -Directory) {
    $targets = Join-Path $folder.FullName 'Build/CrabMod.targets'
    if ($folder.FullName -eq $PSScriptRoot -or -not (Test-Path -LiteralPath $targets)) {
        continue
    }

    if ((Get-FileHash -LiteralPath $targets).Hash -eq $newestHash) {
        Write-Output "$($folder.Name) already has it"
    }
    else {
        Copy-Item -LiteralPath $newest -Destination $targets
        Write-Output "Updated $($folder.Name)"
    }
}