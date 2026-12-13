#Requires -Version 5.1
<#
.SYNOPSIS
    truongphatcom Continuous Code, AST, BOM & Tweak Verification Suite.
#>
[CmdletBinding()]
param(
    [switch]$DebugMode
)

$ErrorActionPreference = "Stop"
$script:Sw = [System.Diagnostics.Stopwatch]::StartNew()
$script:EnableDebug = $DebugMode -or ($env:NEXCORE_DEBUG -eq "1")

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
$failed = 0

function Fail-Check([string]$msg) {
    Write-NexCoreLog -Level "ERROR" -Message $msg
    $script:failed++
}

function Pass-Check([string]$msg) {
    Write-NexCoreLog -Level "SUCCESS" -Message $msg
}

Write-Host "======================================================================" -ForegroundColor Cyan
Write-Host "  truongphatcom Continuous Verification Suite v1.2" -ForegroundColor Cyan
Write-Host "======================================================================" -ForegroundColor Cyan

try {
    # [1/4] AST & UTF-8 BOM check across production scripts
    Write-NexCoreLog -Level "INFO" -Message "[1/4] Checking PS 5.1 AST & UTF-8 BOM on production scripts..."
    $scriptTargets = New-Object System.Collections.Generic.List[System.IO.FileInfo]
    $scriptsDir = Join-Path $repoRoot "scripts"
    if (Test-Path -LiteralPath $scriptsDir) {
        foreach ($item in (Get-ChildItem -Path $scriptsDir -Filter "*.ps1" -File)) { $scriptTargets.Add($item) }
    }
    foreach ($rootScript in @("build.ps1", "verify-all.ps1", "sync-upstream.ps1")) {
        $p = Join-Path $repoRoot $rootScript
        if (Test-Path -LiteralPath $p) { $scriptTargets.Add((Get-Item -LiteralPath $p)) }
    }

    $astErrorFiles = 0
    $bomMissing = 0
    foreach ($f in $scriptTargets) {
        $tokens = $null; $errs = $null
        [void][System.Management.Automation.Language.Parser]::ParseFile($f.FullName, [ref]$tokens, [ref]$errs)
        $bytes = [System.IO.File]::ReadAllBytes($f.FullName)
        $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
        if ($errs.Count -gt 0) {
            $astErrorFiles++
            Fail-Check "AST error in $($f.Name): $($errs.Count)"
        }
        if (-not $hasBom) {
            $bomMissing++
            Fail-Check "Missing UTF-8 BOM in $($f.Name)"
        }
    }
    if ($astErrorFiles -eq 0 -and $bomMissing -eq 0) {
        Pass-Check "All $($scriptTargets.Count) production scripts passed PS 5.1 AST & UTF-8 BOM checks"
    }

    # [2/4] Deep JSON & Tweak Code Audit
    Write-NexCoreLog -Level "INFO" -Message "[2/4] Auditing tweaks in data\tweaks.json..."
    $tweaksPath = Join-Path $repoRoot "data\tweaks.json"
    $tweakCount = 0
    if (-not (Test-Path -LiteralPath $tweaksPath)) {
        Fail-Check "Missing data/tweaks.json"
    } else {
        $tweaksRaw = [System.IO.File]::ReadAllText($tweaksPath, [System.Text.Encoding]::UTF8)
        $tweaks = $tweaksRaw | ConvertFrom-Json
        $tweakCount = $tweaks.Count
        $idSet = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)
        $auditErrors = 0

        foreach ($t in $tweaks) {
            if (-not $idSet.Add($t.id)) {
                Fail-Check "Duplicate tweak ID: $($t.id)"
                $auditErrors++
            }
            if ($t.name_ru -match "[\r\n]" -or $t.description_ru -match "[\r\n]") {
                Fail-Check "Embedded newline in text of $($t.id)"
                $auditErrors++
            }
            if (($t.name_ru + $t.description_ru).IndexOf([char]0xFFFD) -ge 0) {
                Fail-Check "Corrupted UTF-8 char in $($t.id)"
                $auditErrors++
            }
            foreach ($r in $t.registry) {
                if ($r.path -match "[\r\n\t]|\\\\|^\\|\\$|^\s|\s$" -or $r.name -match "[\r\n\t]|^\s|\s$") {
                    Fail-Check "Invalid registry path/name in $($t.id): $($r.path)\$($r.name)"
                    $auditErrors++
                }
                if ($null -eq $r.apply) {
                    Fail-Check "Null apply value in $($t.id)"
                    $auditErrors++
                }
            }
        }
        if ($auditErrors -eq 0) {
            Pass-Check "All $tweakCount tweaks passed structural, path, and UTF-8 audit"
        }
    }

    # [3/4] Verify Binary Size & Embedded Resource Parity
    Write-NexCoreLog -Level "INFO" -Message "[3/4] Checking dist\truongphatcom.exe & embedded tweaks.json parity..."
    $axisExe = Join-Path $repoRoot "dist\truongphatcom.exe"
    $testsExe = Join-Path $repoRoot "dist\Tests.exe"

    if (-not (Test-Path -LiteralPath $axisExe)) {
        Fail-Check "Missing dist/truongphatcom.exe"
    } else {
        $sizeBytes = (Get-Item -LiteralPath $axisExe).Length
        $sizeMB = [math]::Round($sizeBytes / 1MB, 2)
        if ($sizeBytes -ge 5MB) {
            Fail-Check "truongphatcom.exe exceeds 5 MB limit: $sizeMB MB"
        } else {
            Pass-Check "truongphatcom.exe size OK: $sizeMB MB (< 5.0 MB)"
        }

        try {
            $asmBytes = [System.IO.File]::ReadAllBytes($axisExe)
            $asm = [System.Reflection.Assembly]::Load($asmBytes)
            $resName = $asm.GetManifestResourceNames() | Where-Object { $_ -like "*tweaks.json" } | Select-Object -First 1
            if (-not $resName) {
                Fail-Check "Embedded tweaks.json resource not found inside truongphatcom.exe"
            } else {
                $stream = $asm.GetManifestResourceStream($resName)
                $ms = New-Object System.IO.MemoryStream
                try {
                    $stream.CopyTo($ms)
                    $embeddedBytes = $ms.ToArray()
                } finally {
                    $ms.Dispose()
                    $stream.Dispose()
                }
                $diskBytes = [System.IO.File]::ReadAllBytes($tweaksPath)
                $sha = [System.Security.Cryptography.SHA256]::Create()
                try {
                    $h1 = [BitConverter]::ToString($sha.ComputeHash($embeddedBytes))
                    $h2 = [BitConverter]::ToString($sha.ComputeHash($diskBytes))
                } finally {
                    $sha.Dispose()
                }
                if ($h1 -ne $h2) {
                    Fail-Check "Embedded tweaks.json in truongphatcom.exe is OUT OF SYNC with data/tweaks.json"
                } else {
                    Pass-Check "Embedded tweaks.json matches data/tweaks.json byte-for-byte (SHA-256 verified)"
                }
            }
        } catch {
            Fail-Check "Failed to inspect embedded resource in truongphatcom.exe: $($_.Exception.Message)"
        }
    }

    # [4/4] Run Tests.exe
    Write-NexCoreLog -Level "INFO" -Message "[4/4] Running dist\Tests.exe suite..."
    if (-not (Test-Path -LiteralPath $testsExe)) {
        Fail-Check "Missing dist/Tests.exe"
    } else {
        $prev = $ErrorActionPreference
        $ErrorActionPreference = "Continue"
        try {
            $testOutput = & $testsExe 2>&1
            $exitCode = $LASTEXITCODE
        } finally {
            $ErrorActionPreference = $prev
        }
        $summaryLines = $testOutput | Select-String -Pattern "FAIL|ИТОГО|ПРОВАЛЕНО|ВСЕ ТЕСТЫ"
        foreach ($line in $summaryLines) { Write-Host "  $line" }
        if ($exitCode -ne 0) {
            Fail-Check "Tests.exe exited with code $exitCode"
        } else {
            Pass-Check "Tests.exe passed 100% (exit code 0)"
        }
    }

    $script:Sw.Stop()
    $elapsedMs = [math]::Round($script:Sw.Elapsed.TotalMilliseconds, 1)
    if ($failed -gt 0) {
        Write-NexCoreLog -Level "ERROR" -Message "Verification failed with $failed error(s) ($elapsedMs ms)."
        exit 1
    }
    Write-NexCoreLog -Level "SUCCESS" -Message "All checks & $tweakCount tweaks verified ($elapsedMs ms)."
    exit 0
} catch {
    Write-NexCoreLog -Level "ERROR" -Message "Unhandled verifier error: $($_.Exception.Message)"
    exit 1
}
