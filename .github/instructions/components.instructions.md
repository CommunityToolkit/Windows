---
applyTo: "components/**,catalog/**,tools/**"
---
# Components, sample index and `tools/`

## Components
- Reference sibling components with `$(Toolkit<Name>SourceProject)` from the root `Directory.Build.props` (add the property there if it is missing), not relative paths.
- Component projects reference siblings unconditionally, so a component's `<MultiTarget>` list must be a subset of every referenced component's `src/MultiTarget.props` (e.g. a component that builds for Uno cannot depend on a `uwp;wasdk`-only one).
- Converters, SettingsControls, Extensions and Triggers are compiled into every sample app head (Extensions also into every test head): a break in one of them breaks every head, not just its own component.
- The sample index takes `nugetPackage` from the `src` csproj *file name*, while the real package id comes from `PackageId`. A package whose id contains `.Controls.` (controls: `$(PackageIdPrefix).$(PackageIdVariant).Controls.$(ToolkitComponentName)`) must set `PackageId` explicitly and keep the csproj file name equal to it; the tooling default has no `.Controls`.

## Sample index (`catalog/toolkit-samples.json`)
`catalog/README.md` describes the file and the `generate`/`check` commands. Easy to miss:
- It is derived from `components/*/samples/**/*.md` (only files with front matter), `*.xaml.cs` (`[ToolkitSample]`), the single csproj in each `src/` and the type/namespace declarations in `components/*/src/**/*.cs` (they narrow `usings`). A pure `src` change can therefore make the index stale. Run `check` after touching any of these and commit the regenerated file with the change.
- An entry id is the slug of the *markdown file name*, must be unique across all components (a collision is an error) and is published as a stable id: renaming a docs file changes it.
- `generate`/`check` report warnings without failing; only errors exit non-zero.
- The exporter and its tests target a runtime older than the SDK in `global.json`. If it is not installed, set `$env:DOTNET_ROLL_FORWARD='Major'` (persists for the session) before `dotnet run`/`dotnet test`.

## `tools/`
- Platform-agnostic projects that read the repo as text. `tools/Directory.Build.props` is deliberately empty to stop inheriting the root props, and the CI job does not check out `tooling/` or install workloads: they must not reference `tooling/` or WinUI/Uno.
