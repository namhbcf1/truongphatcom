#Requires -Version 5.1
<#
.SYNOPSIS
    Analyze upstream win-config documentation code blocks (NexCore Standard).
#>
[CmdletBinding()]
param(
    [switch]$DebugMode
)

$ErrorActionPreference = "Stop"
$script:Sw = [System.Diagnostics.Stopwatch]::StartNew()
$script:EnableDebug = $DebugMode -or ($env:NEXCORE_DEBUG -eq "1")

$repoRoot = Split-Path -Parent $PSScriptRoot
$descPath = Join-Path $repoRoot "data\source\win-config\system\desc.md"

if (-not (Test-Path -LiteralPath $descPath -PathType Leaf)) {
    Write-Host "[WARN   ] Source doc not found (run sync-upstream.ps1 first): $descPath" -ForegroundColor Yellow
    exit 0
}

$content = [System.IO.File]::ReadAllText($descPath, [System.Text.Encoding]::UTF8)
$pattern = '(?ms)```[^\r\n]*\r?\n(.*?)\r?\n```'
$blockMatches = [regex]::Matches($content, $pattern)
Write-Host ("Total code blocks in system/desc.md: " + $blockMatches.Count)

for ($i = 0; $i -lt [math]::Min(10, $blockMatches.Count); $i++) {
    Write-Host ("`n--- Block " + $i + " ---")
    $block = $blockMatches[$i].Groups[1].Value
    $blockLines = ($block -split "`r?`n") | Select-Object -First 6
    foreach ($l in $blockLines) {
        Write-Host $l
    }
}
$script:Sw.Stop()
if ($script:EnableDebug) {
    Write-Host ("[DEBUG  ] Completed in {0:N1} ms" -f $script:Sw.Elapsed.TotalMilliseconds) -ForegroundColor DarkGray
}
exit 0
