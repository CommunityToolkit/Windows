# Copilot instructions: Windows Community Toolkit

Stable WinUI components (`components/<Name>/{src,samples,tests}`) shipped as `CommunityToolkit.Uwp.*` (UWP, WinUI 2), `CommunityToolkit.WinUI.*` (Windows App SDK, WinUI 3) and `CommunityToolkit.Uno.*` (Uno Platform) NuGet packages: each UI framework has its own set, packed separately, and a package never mixes target frameworks of different UI frameworks. The build system, sample/test heads, generators and scripts live in the `tooling/` git submodule; this repo is the consumer layout they are designed for, so tooling scripts run in place here. New features start in Windows Community Toolkit Labs (`CommunityToolkit/Labs-Windows`); this repo takes fixes and components migrated from Labs (the PR template asks for a link to the migration approval).

## Tooling docs (not auto-loaded)
Copilot only loads `.github` from this repo root, so read these explicitly:
- `tooling/.github/copilot-instructions.md`: before editing any code or build file (it has the conditional-compilation, MSBuild-condition and license-header rules).
- `tooling/.github/instructions/multitarget.instructions.md`: before touching `MultiTarget.props`, `Dependencies.props` conditions, TFMs, identity properties or package ids.
- `tooling/.github/instructions/powershell-scripts.instructions.md`: before running any tooling script (side effects, prompts that hang, exit code 0 on failure).
- `tooling/.github/instructions/dotnet-templates.instructions.md`: when adding a component or adding files to an existing component's tests/samples (test projitems list files by hand).
- `tooling/.github/instructions/source-generators.instructions.md`, `tooling/.github/skills/validate-in-consumer-layout/SKILL.md`: only for changes *to* tooling, which belong in the tooling repo.

Inside those files "this repo" means tooling and "consumer repo" means this repo; their "Layout assumption" section and "never run scripts from your checkout" rule do not apply here. To validate changes in this repo use `.github/skills/validate-component-changes`.

## Build configuration
- Package version is `<Major>.<Minor>.<yyMMdd>[-<PreviewVersion>]` from `MajorVersion`/`MinorVersion` in the root `Directory.Build.props`. On a `rel/x.y.z[-pre]` branch CI takes only the patch and prerelease parts from the branch name, so `x.y` must match the props.
- Release is the real gate: it adds `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild`; Debug does not (nullable warnings are errors in both). Fix the code rather than adding `NoWarn`, `WarningsNotAsErrors` or pragmas, and don't remove the existing exceptions in the Release group.
- CI job `Xaml-Style-Check` gates the whole `build` matrix. `./ApplyXamlStyling.ps1` with no flags reads `git status`, which collapses a new untracked folder to one entry, so a brand-new component's XAML is skipped: `git add` it first and use `-Staged`.

## Never
- Commit changes to the tracked `tooling/MultiTarget/EnabledMultiTargets.props` that tooling scripts rewrite (the submodule shows as modified in `git status`): `git -C tooling checkout -- MultiTarget/EnabledMultiTargets.props`.
- Edit files under `tooling/` as part of a change here: they are not part of this repo's commits. Change tooling in its own repo, then bump the submodule pointer in its own commit; a pointer to an unmerged tooling branch is temporary and must be re-pointed to tooling `main` once that merges. CI hard-codes the `tooling/CommunityToolkit.Tooling.SampleGen.Tests` output path in `build.yml`: a bump that moves it needs a matching workflow edit.
- Hand-edit `catalog/toolkit-samples.json` (generated; see `.github/instructions/components.instructions.md`).
- Remove or rename `ToolkitConvertersSourceProject`, `ToolkitSettingsControlsSourceProject`, `ToolkitExtensionsSourceProject` or `ToolkitTriggersSourceProject`: tooling's sample/test heads silently fall back to a pinned preview NuGet package when they are unset.
- Put MultiTarget- or tooling-dependent logic in the root `Directory.Build.targets`: it also applies to `tools/`, which only isolates itself from the root `Directory.Build.props`.
- Run `GenerateAllSolution.bat` from automation: it passes no `-Launch`, so it opens Visual Studio. Call `tooling/GenerateAllSolution.ps1 ... -Launch $false` instead.
