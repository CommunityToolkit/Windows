# Installs the Windows 10 SDK, version 2004 (10.0.19041.0), which is no longer part of the windows-2025 runner images.
# The WinAppSDK packages target net*-windows10.0.19041.0, and CsWinRT needs the SDK's UAP Platform.xml to build them.
$ErrorActionPreference = 'Stop'

$installer = Join-Path $env:RUNNER_TEMP 'winsdksetup-19041.exe'
$log = Join-Path $env:RUNNER_TEMP 'winsdksetup-19041.log'

# https://go.microsoft.com/fwlink/?linkid=2120843 is the Windows 10 SDK, version 2004 (10.0.19041.0) web installer
for ($attempt = 1; ; $attempt++) {
    try {
        Invoke-WebRequest -Uri 'https://go.microsoft.com/fwlink/?linkid=2120843' -OutFile $installer
        break
    }
    catch {
        if ($attempt -ge 3) { throw }
        Write-Host "Download failed ($($_.Exception.Message)), retrying..."
        Start-Sleep -Seconds (10 * $attempt)
    }
}

$process = Start-Process -FilePath $installer -Wait -PassThru -ArgumentList @(
    '/features', 'OptionId.UWPManaged', 'OptionId.UWPCPP',
    '/quiet', '/norestart', '/ceip', 'off', '/log', $log)

if (Test-Path $log) {
    Get-Content $log -Tail 40
}

if ($process.ExitCode -ne 0) {
    throw "Windows SDK 19041 setup failed with exit code $($process.ExitCode)"
}

$kits = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10'
$platformXml = Join-Path $kits 'Platforms\UAP\10.0.19041.0\Platform.xml'

if (-not (Test-Path $platformXml)) {
    Get-ChildItem (Join-Path $kits 'Platforms\UAP') -ErrorAction SilentlyContinue | Out-Host
    throw "Windows SDK 19041 was installed, but '$platformXml' was not found"
}

Write-Host "Windows SDK 19041 installed: $platformXml"
