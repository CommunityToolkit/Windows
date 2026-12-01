---
name: validate-component-changes
description: Build and test changes to components, sample docs/XAML, root props or the sample index in this repo the way CI does (generate solution, Release msbuild, tests, pack, XAML style, sample index). Use before declaring any change under components/, Directory.Build.props/targets, Windows.Toolkit.Common.props, catalog/ or tools/ done. This repo is already the consumer layout, so tooling scripts run in place.
---

# Validate changes in this repo

Mirrors `.github/workflows/build.yml`; run from the repo root on Windows. Read `tooling/.github/instructions/powershell-scripts.instructions.md` first: the scripts have side effects and report failures with exit code 0, so read their output.

## Prerequisites
- `msbuild.exe` from Visual Studio on `PATH` (Developer shell, or prepend `<VS>\MSBuild\Current\Bin\amd64`); otherwise `GenerateSingleSolution.ps1` waits for a keypress. `vstest.console.exe` is in `<VS>\Common7\IDE\CommonExtensions\Microsoft\TestWindow` and is on `PATH` only in a Developer shell.
- `dotnet tool restore` once. Workloads and Windows SDK per `ReadMe.md`; the Uno `macos`/`ios`/`android` legs also need the workloads CI installs with `uno-check`.
- If nuget.org is unreachable, patch the feed in `nuget.config` temporarily and never commit it.

## 1. Fast loop: one component
```powershell
./tooling/ProjectHeads/GenerateSingleSampleHeads.ps1 -MultiTargets wasdk -winui 3 -componentPath $PWD\components\<Name> -Launch $false -IncludeReferencedProjects
msbuild.exe components\<Name>\<Name>.slnx /restore /nowarn:MSB4011 -p:Configuration=Release /m
```
Use `-MultiTargets uwp -winui 2` for WinUI 2. Confirm `Generated solution` in the output before building. Without `-IncludeReferencedProjects`, sibling components (Extensions, Triggers, ...) are not in the `.slnx` and get built as **Debug**, so the Release warning gate does not apply to them.

Tests, as CI runs them (`Tests.Uwp` for WinUI 2):
```powershell
vstest.console.exe (Get-ChildItem components\<Name>\heads\Tests.Wasdk -Recurse -Filter *.appxrecipe).FullName /Framework:FrameworkUap10
```
The WinAppSdk test host needs the .NET runtime matching the head's TFM; if it is missing, report the tests as not run.

## 2. Release gate on source projects
```powershell
./tooling/Build-Toolkit-Components.ps1 -Components <Name> -MultiTargets wasdk -WinUIMajorVersion 3 -Release -NupkgOutput $env:TEMP\nupkgs
```
Builds each `src` project (and its dependencies) directly in Release; packs only because `-NupkgOutput` is given. A component that does not support the MultiTarget is skipped with a warning and exit code 0. CI's package job uses `-MultiTargets all` per WinUI version.

## 3. CI build legs (all components)
One leg per `build.yml` matrix entry (`uwp` with WinUI 2; the rest with WinUI 3):
```powershell
powershell -version 5.1 -command "./tooling/GenerateAllSolution.ps1 -MultiTargets wasdk -WinUIMajorVersion 3 -Launch 0"
msbuild.exe /restore /nowarn:MSB4011 /p:Configuration=Release /m CommunityToolkit.AllComponents.slnx
```
A cold `wasdk` leg takes a few minutes. After single-component builds, run `git clean -fdX components` first: leftover `samples/bin` output makes the all-components test head fail with `APPX1101` (duplicate `*.xaml` payload). The all-components `uwp` leg finds no component tests (see tooling's multitarget instructions); UWP component tests only run from a single-component solution (step 1).

## 4. Other CI jobs
- XAML style: `./ApplyXamlStyling.ps1 -Passive` checks every file; to fix your changes, `git add` them and run `./ApplyXamlStyling.ps1 -Staged`.
- Sample index: `dotnet run --project tools/SampleIndexExporter -- check` and `dotnet test tools/SampleIndexExporter.Tests` (runtime note in `.github/instructions/components.instructions.md`).

## 5. Clean up
Run `dotnet build-server shutdown` first: lingering MSBuild nodes lock `bin`/`obj` and make `git clean` fail partway. Then `git clean -fdX components` (ignored build output, `heads/`, `*.slnx`), delete the root `CommunityToolkit.AllComponents.slnx`, `git -C tooling clean -fdX`, `git -C tooling checkout -- MultiTarget/EnabledMultiTargets.props`, and revert any `nuget.config` patch. `git status` and `git -C tooling status` must show only your intended changes.
