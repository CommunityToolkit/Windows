@ECHO OFF
SET "MultiTargets=%1"
IF "%MultiTargets%"=="" SET "MultiTargets=wasdk,wasm"
SET "WinUIArgs="
IF NOT "%2"=="" SET "WinUIArgs=-WinUIMajorVersion %2"

powershell .\tooling\GenerateAllSolution.ps1 -MultiTargets %MultiTargets% %WinUIArgs%