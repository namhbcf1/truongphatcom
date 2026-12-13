#Requires -Version 5.1
<#
.SYNOPSIS
    truongphatcom Build Script (.NET Framework 4.x / MSBuild).
#>
[CmdletBinding()]
param(
    [switch]$SkipVerify,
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

Write-Host "======================================================================" -ForegroundColor Cyan
Write-Host "  truongphatcom Build System (.NET Framework 4.x / MSBuild) v1.1" -ForegroundColor Cyan
Write-Host "======================================================================" -ForegroundColor Cyan

try {
    $frameworkDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
    $msBuildExe = Join-Path $frameworkDir "MSBuild.exe"
    if (-not (Test-Path -LiteralPath $msBuildExe)) {
        $frameworkDir = "C:\Windows\Microsoft.NET\Framework\v4.0.30319"
        $msBuildExe = Join-Path $frameworkDir "MSBuild.exe"
    }
    if (-not (Test-Path -LiteralPath $msBuildExe)) {
        throw "MSBuild.exe not found in $frameworkDir"
    }
    Write-NexCoreLog -Level "SUCCESS" -Message "[1/5] MSBuild compiler: $msBuildExe"

    $distDir = Join-Path $PSScriptRoot "dist"
    if (-not (Test-Path -LiteralPath $distDir)) {
        New-Item -ItemType Directory -Path $distDir -Force | Out-Null
    }

    $tweakerProj = Join-Path $PSScriptRoot "Tweaker.csproj"
    $testsProj = Join-Path $PSScriptRoot "Tests\Tests.csproj"

    Write-NexCoreLog -Level "INFO" -Message "[2/5] Compiling truongphatcom.exe (WPF / BAML / Embedded tweaks.json)..."
    $p1 = Start-Process -FilePath $msBuildExe -ArgumentList @($tweakerProj, "/t:Rebuild", "/p:Configuration=Release", "/p:Platform=AnyCPU", "/v:minimal", "/nologo") -Wait -NoNewWindow -PassThru
    if ($p1.ExitCode -ne 0) {
        Write-NexCoreLog -Level "ERROR" -Message "Axis.exe build failed with exit code $($p1.ExitCode)"
        exit $p1.ExitCode
    }

    Write-NexCoreLog -Level "INFO" -Message "[3/5] Compiling Tests.exe (Console test runner)..."
    $p2 = Start-Process -FilePath $msBuildExe -ArgumentList @($testsProj, "/t:Rebuild", "/p:Configuration=Release", "/p:Platform=AnyCPU", "/v:minimal", "/nologo") -Wait -NoNewWindow -PassThru
    if ($p2.ExitCode -ne 0) {
        Write-NexCoreLog -Level "ERROR" -Message "Tests.exe build failed with exit code $($p2.ExitCode)"
        exit $p2.ExitCode
    }

    $axisExe = Join-Path $distDir "truongphatcom.exe"
    $testsExe = Join-Path $distDir "Tests.exe"
    $legacyTweaker = Join-Path $distDir "Tweaker.exe"
    $legacyAxis = Join-Path $distDir "Axis.exe"
    if (Test-Path -LiteralPath $legacyTweaker) {
        Remove-Item -LiteralPath $legacyTweaker -Force -ErrorAction SilentlyContinue
    }
    if (Test-Path -LiteralPath $legacyAxis) {
        Remove-Item -LiteralPath $legacyAxis -Force -ErrorAction SilentlyContinue
    }

    if (-not ((Test-Path -LiteralPath $axisExe) -and (Test-Path -LiteralPath $testsExe))) {
        Write-NexCoreLog -Level "ERROR" -Message "Expected binaries were not generated in $distDir"
        exit 1
    }

    $s1 = [math]::Round((Get-Item -LiteralPath $axisExe).Length / 1KB, 1)
    $s2 = [math]::Round((Get-Item -LiteralPath $testsExe).Length / 1KB, 1)
    Write-NexCoreLog -Level "SUCCESS" -Message "[4/5] Built truongphatcom.exe ($s1 KB) and Tests.exe ($s2 KB)"

    if (-not $SkipVerify) {
        $verifyScript = Join-Path $PSScriptRoot "verify-all.ps1"
        if (Test-Path -LiteralPath $verifyScript) {
            Write-NexCoreLog -Level "INFO" -Message "[5/5] Running verification suite (verify-all.ps1)..."
            $vArgs = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $verifyScript)
            if ($script:EnableDebug) { $vArgs += "-DebugMode" }
            & powershell.exe @vArgs
            if ($LASTEXITCODE -ne 0) {
                Write-NexCoreLog -Level "ERROR" -Message "Verification failed with exit code $LASTEXITCODE"
                exit $LASTEXITCODE
            }
        }
    }

    $script:Sw.Stop()
    Write-NexCoreLog -Level "SUCCESS" -Message ("Build completed successfully ({0:N1} ms)." -f $script:Sw.Elapsed.TotalMilliseconds)
    exit 0
} catch {
    Write-NexCoreLog -Level "ERROR" -Message "Build aborted: $($_.Exception.Message)"
    exit 1
}
