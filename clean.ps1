#Requires -Version 5.1
param([switch]$WhatIf)

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot

foreach ($rel in @("obj", "bin", "tmp", "scratch", "tests\obj", "tests\bin", "diagnostics\.wrangler")) {
    $full = Join-Path $root $rel
    if (Test-Path -LiteralPath $full) {
        if ($WhatIf) {
            Write-Host "[WhatIf] Would remove $rel"
        } else {
            Remove-Item -LiteralPath $full -Recurse -Force
            Write-Host "[Removed] $rel"
        }
    }
}

foreach ($bin in @("dist\truongphatcom.exe", "dist\Tests.exe")) {
    $full = Join-Path $root $bin
    if (-not (Test-Path -LiteralPath $full)) {
        throw "Thieu tep phat hanh bat buoc sau khi don: $full"
    }
}
Write-Host "[Clean] truongphatcom workspace clean OK."