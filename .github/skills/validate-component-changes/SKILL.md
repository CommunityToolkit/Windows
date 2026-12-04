---
name: validate-component-changes
description: Build and test changes to components, sample docs/XAML, root props or the sample index in this repo the way CI does (generate solution, Release msbuild, tests, pack, XAML style, sample index). Use before declaring any change under components/, Directory.Build.props/targets, Windows.Toolkit.Common.props, catalog/ or tools/ done. This repo is already the consumer layout, so tooling scripts run in place.
---

# Validate changes in this repo

Mirrors `.github/workflows/build.yml`; run from the repo root on Windows. Read `tooling/.github/instructions/powershell-scripts.instructions.md` first: the scripts have side effects and report failures with exit code 0, so read their output.

## Prerequisites
- `msbuild.exe` from Visual Studio on `PATH` (Developer shell, or prepend `<VS>\MSBuild\Current\Bin\amd64`); otherwise `GenerateSingleSolution.ps1` waits for a keypress. `vstest.console.exe` lives in `<VS>\Common7\IDE\CommonExtensions\Microsoft\TestWindow`.
- `dotnet tool restore` once. Build requirements are in `tooling/ReadMe.md` (the root `ReadMe.md` is out of date); CI runs `uno-check` for every leg except `wasdk`, `wpf` and `linuxgtk`.
- If nuget.org is unreachable, restore fails; revert any local feed override in `nuget.config` before committing.

## 1. Fast loop: one component
```powershell
./tooling/ProjectHeads/GenerateSingleSampleHeads.ps1 -MultiTargets wasdk -winui 3 -componentPath $PWD\components\<Name> -Launch $false -IncludeReferencedProjects
msbuild.exe components\<Name>\<Name>.slnx /restore /nowarn:MSB4011 -p:Configuration=Release /m
```
Use `-MultiTargets uwp -winui 2` for WinUI 2. Before building, check the output for `Generated solution` and that the `.slnx` lists the expected projects (the message is printed even if a reference failed to resolve). Without `-IncludeReferencedProjects`, sibling components (Extensions, Triggers, ...) are not in the `.slnx` and get built as **Debug**, so the Release warning gate does not apply to them.

Tests, as CI runs them (`Tests.Uwp` for WinUI 2):
```powershell
vstest.console.exe (Get-ChildItem components\<Name>\heads\Tests.Wasdk -Recurse -Filter *.build.appxrecipe | Where-Object FullName -Match '\\Release\\' | Select-Object -First 1).FullName /Framework:FrameworkUap10
```
The WinAppSdk test host needs the .NET runtime matching the head's TFM; if it is missing, report the tests as not run.

## 2. Release gate on source projects
```powershell
New-Item -ItemType Directory $env:TEMP\nupkgs -Force | Out-Null
./tooling/Build-Toolkit-Components.ps1 -Components <Name> -MultiTargets wasdk -WinUIMajorVersion 3 -Release -NupkgOutput $env:TEMP\nupkgs
```
Builds each `src` project (and its dependencies) directly in Release; packs only because `-NupkgOutput` is given, and that folder must already exist. A component that does not support the MultiTarget is skipped with a warning and exit code 0. CI's package job uses `-MultiTargets all` per WinUI version.

## 3. CI build legs (all components)
One leg per `build.yml` matrix entry (`uwp` with WinUI 2; the rest with WinUI 3):
```powershell
./tooling/GenerateAllSolution.ps1 -MultiTargets wasdk -WinUIMajorVersion 3 -Launch $false
msbuild.exe /restore /nowarn:MSB4011 /p:Configuration=Release /m CommunityToolkit.AllComponents.slnx
```
A cold `wasdk` leg takes a few minutes. `wasdk` then runs the component tests like CI: `vstest.console.exe ./tooling/**/CommunityToolkit.Tests.wasdk.build.appxrecipe /Framework:FrameworkUap10`. `uwp` and `wasdk` share TFMs and output folders, so clean (step 5) when switching legs or after single-component builds: stale `samples/bin` output made the all-components test head fail with `APPX1101` (duplicate `*.xaml` payload). The all-components `uwp` leg finds no component tests (see tooling's multitarget instructions); UWP component tests only run from a single-component solution (step 1).

## 4. Other CI jobs
- XAML style: `./ApplyXamlStyling.ps1 -Passive` checks every file; to fix your changes, `git add` them and run `./ApplyXamlStyling.ps1 -Staged`.
- Sample index: `dotnet run --project tools/SampleIndexExporter -- check` and `dotnet test tools/SampleIndexExporter.Tests`, **before building samples or after step 5** (sample build output breaks them; details and the runtime note are in `.github/instructions/components.instructions.md`).

## 5. Clean up
Run `dotnet build-server shutdown` first: lingering MSBuild nodes lock `bin`/`obj` and make `git clean` fail partway. Preview with `git clean -ndX components` (ignored files include more than build output, e.g. `.vs/`, `*.user`), then `git clean -fdX components` (build output, `heads/`, `*.slnx`); delete the root `CommunityToolkit.AllComponents.slnx`; do the same in `tooling/` with `git -C tooling clean -fdX`; `git -C tooling checkout -- MultiTarget/EnabledMultiTargets.props`. `git status` and `git -C tooling status` must show only your intended changes.
