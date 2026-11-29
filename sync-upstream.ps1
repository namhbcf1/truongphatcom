#Requires -Version 5.1
<#
.SYNOPSIS
    Sync upstream Noverse (nohuto/win-config) docs (NexCore Standard).
#>
[CmdletBinding()]
param(
    [switch]$DebugMode
)

$ErrorActionPreference = "Stop"
$script:Sw = [System.Diagnostics.Stopwatch]::StartNew()
$script:EnableDebug = $DebugMode -or ($env:NEXCORE_DEBUG -eq "1")
$ProgressPreference = "SilentlyContinue"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

function Write-NexCoreLog {
    param(
        [Parameter(Mandatory = $true)][ValidateSet("INFO", "SUCCESS", "WARN", "ERROR", "DEBUG")][string]$Level,
        [Parameter(Mandatory = $true)][string]$Message
    )
    if ($Level -eq "DEBUG" -and -not $script:EnableDebug) { return }
    $color = switch ($Level) {
        "SUCCESS" { "Green" }
        "WARN"    { "Yellow" }
        "ERROR"   { "Red" }
        "DEBUG"   { "DarkGray" }
        default   { "Gray" }
    }
    Write-Host ("[{0,-7}] {1}" -f $Level, $Message) -ForegroundColor $color
}

$repoRoot = $PSScriptRoot
$sourceBase = Join-Path $repoRoot "data\source\win-config"

Write-Host "======================================================================" -ForegroundColor Cyan
Write-Host "  NexCore | Axis Upstream Docs Sync v1.1" -ForegroundColor Cyan
Write-Host "======================================================================" -ForegroundColor Cyan

try {
    if (-not (Test-Path -LiteralPath $sourceBase)) {
        New-Item -ItemType Directory -Path $sourceBase -Force | Out-Null
    }
    $categories = @(
        "system", "visibility", "network", "peripheral", "privacy",
        "security", "power", "cleanup", "misc", "nvidia", "affinities"
    )

    Write-NexCoreLog -Level "INFO" -Message "Fetching file tree from nohuto/win-config (main)..."
    $treeUrl = "https://api.github.com/repos/nohuto/win-config/git/trees/main?recursive=1"
    $headers = @{ "User-Agent" = "Axis-Upstream-Sync" }
    $resp = Invoke-RestMethod -Uri $treeUrl -Headers $headers -TimeoutSec 20

    $downloaded = 0
    foreach ($cat in $categories) {
        $prefix = "$cat/docs/"
        $docs = @($resp.tree | Where-Object { $_.type -eq "blob" -and $_.path.StartsWith($prefix) -and $_.path.EndsWith(".md") })
        foreach ($item in $docs) {
            $relLocal = $item.path.Replace('/', '\')
            $localPath = Join-Path $sourceBase $relLocal
            $parentDir = Split-Path $localPath -Parent
            if (-not (Test-Path -LiteralPath $parentDir)) {
                New-Item -ItemType Directory -Path $parentDir -Force | Out-Null
            }
            $rawUrl = "https://raw.githubusercontent.com/nohuto/win-config/main/$($item.path)"
            Invoke-WebRequest -Uri $rawUrl -OutFile $localPath -UseBasicParsing -TimeoutSec 20
            $downloaded++
        }
        Write-NexCoreLog -Level "DEBUG" -Message "Synced $($docs.Count) docs for $cat"
    }

    $script:Sw.Stop()
    Write-NexCoreLog -Level "SUCCESS" -Message ("Total upstream docs synced: $downloaded ({0:N1} ms)." -f $script:Sw.Elapsed.TotalMilliseconds)
    exit 0
} catch {
    Write-NexCoreLog -Level "ERROR" -Message "Upstream sync failed: $($_.Exception.Message)"
    exit 1
}
