---
applyTo: "components/**,catalog/**,tools/**"
---
# Components, sample index and `tools/`

## Components
- Prefer `$(Toolkit<Name>SourceProject)` from the root `Directory.Build.props` over relative paths for sibling component references (add the property there if it is missing).
- Component projects reference siblings unconditionally, so a referenced component must be buildable on every MultiTarget the referencing one builds for (e.g. a component that builds for Uno cannot depend on a `uwp;wasdk`-only one).
- Converters, SettingsControls, Extensions and Triggers are project-referenced by every sample app head (Extensions also by every test head), and `tooling/` code consumes their public API: a break or API change in one of them breaks every head, and the tooling side cannot be fixed from here.
- The sample index takes `nugetPackage` from the `src` csproj *file name*, which is the WinUI-variant package id (`CommunityToolkit.WinUI...`; the UWP variant swaps the variant segment). The tooling default `PackageId` has no `.Controls`, so a control must set `PackageId` to `$(PackageIdPrefix).$(PackageIdVariant).Controls.$(ToolkitComponentName)` and name its csproj to match; the `ctk-component` template does not do this. Set it *after* the `ToolkitComponent.SourceProject.props` import, which is what defines `PackageIdVariant`.

## Sample index (`catalog/toolkit-samples.json`)
`catalog/README.md` describes the file and the `generate`/`check` commands. Easy to miss:
- It is derived from `components/*/samples/**/*.md` (only files with front matter), `*.xaml.cs` (`[ToolkitSample]`) and the paired `.xaml`, the single csproj in each `src/` and the type/namespace/extension-method declarations in `components/*/src/**/*.cs` (they narrow `usings`). A pure `src` change can therefore make the index stale. After touching any of these run `generate` and commit the result with the change.
- Run `check` and the tests on a tree without sample build output: building a sample project copies its `*.md`/`*.xaml.cs` into `components/*/samples/bin`, which the exporter does not exclude, so both then fail with "sample id ... is already declared". Delete that output first (see the validation skill's clean-up).
- `dotnet test tools/SampleIndexExporter.Tests` (also run by CI) is stricter than `check`: it also fails on unreferenced `[ToolkitSample]`s, withheld samples and sample-less docs missing from its allow-list (`CoverageTests`).
- An entry id is the slug of the *markdown file name*, must be unique across all components (a collision is an error) and is published as a stable id: renaming a docs file changes it.
- The exporter and its tests target a runtime older than the SDK in `global.json`. If it is not installed, set `$env:DOTNET_ROLL_FORWARD='Major'` (persists for the session) before `dotnet run`/`dotnet test`.

## `tools/`
- The CI job for `tools/` does not check out `tooling/` or install workloads, so these projects must not reference `tooling/` or WinUI/Uno.
