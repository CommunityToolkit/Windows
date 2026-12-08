<#
.SYNOPSIS
    Makes vstest.console.exe from the latest Visual Studio installation available to the next steps of a GitHub Actions job. Used by the CI.

.DESCRIPTION
    Locates vstest.console.exe with the vswhere.exe tool that is installed with Visual Studio, and adds its folder to the file referenced by GITHUB_PATH.
    Fails if Visual Studio or vstest.console.exe can't be found.
#>
Param ()

$ErrorActionPreference = 'Stop'

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'

$vstest = & $vswhere -latest -find 'Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe'

if ($LASTEXITCODE -ne 0 -or !$vstest) {
    throw 'Unable to find vstest.console.exe in the latest Visual Studio installation.'
}

$vstestDirectory = Split-Path -Parent $vstest

# GITHUB_PATH must not start with a BOM, which Windows PowerShell 5.1 would add with Out-File -Encoding utf8
[System.IO.File]::AppendAllText($env:GITHUB_PATH, "$vstestDirectory`n", (New-Object System.Text.UTF8Encoding($false)))
