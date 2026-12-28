# Reactor.Stack

ReactorStack is a Blazor component library. It maps Maui and MauiReactor components that make sense on the web. Layout stays declarative. Theme values live in C# and become CSS custom properties. Tailwind styles the components. A component is a readable Razor file, in the same spirit as owning a Shadcn component.

`README.md` is the public landing page. `docs/PLAN.md` is the scope note. Open issues are the component backlog.

## Layout

- `src/ReactorStack` is the packable library. Root namespace `ReactorStack`. Assembly and package id `Reactor.Stack`. `InternalsVisibleTo` includes `ReactorStack.Tests`.
- `samples/ReactorStack.Web` is the Blazor Web App. Interactive Server. It is not a package and it is not a warning gate. It references the library.
- `tests/ReactorStack.Tests` is xUnit on `net11.0`.
- `Directory.Packages.props` holds package versions. `global.json` pins the SDK to `11.0.100` with `rollForward` `latestFeature`.

The namespace follows the folder under `src/ReactorStack`. `Theme/AppTheme.cs` is `ReactorStack.Theme`. `Layout/VStack.razor` is `ReactorStack.Layout`. `Controls/Button.razor` is `ReactorStack.Controls`. `Overlays/Dialog.razor` is `ReactorStack.Overlays`. Leave `@namespace` off a Razor file so the folder is the namespace. A C# file declares that same namespace.

## Names

Use the Maui or MauiReactor name when the web mapping is direct: `VStack`, `HStack`, `Entry`, `Editor`, `ActivityIndicator`. Do not rename those to a web-only word.

One public type per file. The file name matches the type.

Leave out a Maui type that has no honest web equivalent. Shells, platform gestures, and native pickers that are not HTML stay out until an issue says otherwise.

## Theme

`AppTheme` holds HSL channel strings, spacing lengths, and radii. `ThemeProvider` writes them on `:root`. A component reads a variable with Tailwind, for example `bg-[hsl(var(--primary))]` and `rounded-[var(--radius)]`.

Color values omit the `hsl()` wrapper. Spacing and radius values are CSS lengths. `--radius` is the medium radius.

## Components

A new component starts as a GitHub issue titled `Add <Component>`. The issue names the Maui or MauiReactor analogue, the file path, and the behavior. Implement that issue. Do not add a component so a sample page can be written.

The sample shows a behavior the library already has. Today that is `ThemeProvider` around the page.

Keep the Razor file small enough to read. Prefer parameters a MauiReactor user already knows, such as `Spacing`, over a new option set.

## Build

Warnings fail the library and the test project. `Directory.Build.targets` sets that after `IsPackable` and `IsTestProject` are known. The sample is excluded.

`.github/workflows/ci.yml` runs those two commands on `ubuntu-latest` with the `11.0.x` SDK. It runs on push, pull request, and `workflow_dispatch`. `.github/workflows/release.yml` packs `src/ReactorStack` when a `v*` tag is pushed, pushes the package to nuget.org and GitHub Packages, and opens a GitHub release. The tag name without the leading `v` is the package version.

```bash
dotnet test tests/ReactorStack.Tests/ReactorStack.Tests.csproj -c Release --nologo
dotnet build samples/ReactorStack.Web/ReactorStack.Web.csproj -c Release --nologo
```

Package versions live in `Directory.Packages.props`. `xunit.runner.visualstudio` stays on `3.1.4`. Version `4` is the xUnit v3 runner.

## Style

File-scoped namespaces. A method, constructor, or local function is expression-bodied only when the body fits on one line. A body that wraps uses braces. Lambdas may stay expression-bodied.

A `<summary>` tag is on its own line. The text is the line between the tags.

Meziantou.Analyzer is on. A type lives in a namespace, and the file name matches the type name.

xUnit method names may use underscores. Library names do not. `CA1707` is suppressed on the test project.

## Docs

Update a doc when the change affects it.

- Landing page: `README.md`.
- Scope: `docs/PLAN.md`.
- Agent workflow or build rules: `AGENTS.md`.

Leave each doc describing the behavior the code now has.

## Changes

A new component starts as a GitHub issue. Read the issue before editing. Work for that issue happens on a branch. `main` stays free of the unmerged work.

Do not commit, push, or merge unless the user asks.
