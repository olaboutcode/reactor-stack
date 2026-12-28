# Reactor.Stack

ReactorStack is a Blazor component library. It maps Maui and MauiReactor components that make sense on the web. Layout stays declarative. Theme values live in C# and become CSS custom properties. Tailwind styles the components.

The library builds base primitives first: stacks, text, buttons, and the other small controls. Complex components come later. They are composed from those primitives and take the shadcn look. A component stays a readable Razor file.

`README.md` is the public landing page. `docs/PLAN.md` is the scope note. Open issues are the component backlog.

## Layout

- `src/ReactorStack` is the packable library. Root namespace `ReactorStack`. Assembly and package id `Reactor.Stack`. `InternalsVisibleTo` includes `ReactorStack.Tests`.
- `samples/ReactorStack.Web` is the Blazor Web App. Interactive Server. It is not a package and it is not a warning gate. It references the library.
- `tests/ReactorStack.Tests` is xUnit on `net11.0`.
- `Directory.Packages.props` holds package versions. `global.json` pins the SDK to `11.0.100` with `rollForward` `latestFeature`.

The namespace follows the folder under `src/ReactorStack`. Theme types stay together in `Theme` (`ReactorStack.Theme`). `LayoutOptions` and `LayoutAlignment` stay together in `Primitives` (`ReactorStack.Primitives`). Each component has its own directory, and the types that exist for that component live there. `Layout/VStack/VStack.razor` is `ReactorStack.Layout.VStack`. `Layout/Grid/Grid.razor` is `ReactorStack.Layout.Grid`. `Controls/Button/Button.razor` is `ReactorStack.Controls.Button`. `Overlays/Dialog/Dialog.razor` is `ReactorStack.Overlays.Dialog`. Leave `@namespace` off a Razor file so the folder is the namespace. A C# file declares that same namespace.

## Names

Use the Maui or MauiReactor name when the web mapping is direct: `VStack`, `HStack`, `Entry`, `Editor`, `ActivityIndicator`. Do not rename those to a web-only word.

One public type per file. The file name matches the type.

Leave out a Maui type that does not make sense on the web. Shells, platform gestures, and native pickers that are not HTML stay out until an issue says otherwise. This applies to every component, current and future.

## Theme

`AppTheme` holds HSL channel strings, spacing lengths, and radii. `ThemeProvider` writes them on `:root`. A component reads a variable with Tailwind, for example `bg-[hsl(var(--primary))]` and `rounded-[var(--radius)]`.

Color values omit the `hsl()` wrapper. Spacing and radius values are CSS lengths. `--radius` is the medium radius.

## Components

Check every component against the Maui API docs for that component. This applies to the components that already ship and to every component added later. Read those docs before writing or changing the component. Implement only the documented APIs and features that make sense on the web. Do not ship a subset of those. Leave out a member that does not make sense on the web, such as a platform handler hook or a native-only type.

A new component starts as a GitHub issue titled `Add <Component>`. The issue names the Maui or MauiReactor analogue, the file path, and the behavior. Implement the issue. Do not add a component so a sample page can be written.

The sample shows a behavior the library already has. Related components share a page. Stacks are on `/stack` (`Components/Pages/Stack.razor`). `Grid` and `GridCell` are on `/grid` (`Components/Pages/GridPage.razor`). `ScrollView` is on `/scroll` (`Components/Pages/ScrollPage.razor`). A page shows every visual option of the components on it. Add a family page with the first component in that family. The home page links to the pages that exist.

`LayoutOptions` and `LayoutAlignment` live in `ReactorStack.Primitives`. Every view uses that one type for `HorizontalOptions` and `VerticalOptions`. `Alignment` is `Start`, `Center`, `End`, or `Fill`. The default is `Fill`, which does not expand. `Expands` is the other field. A vertical stack, a horizontal stack, and a grid ignore it. A star row or column takes that leftover space. Tailwind is only the class layer: horizontal is `justify-self-*`, vertical is `self-*`. A `VStack` honors horizontal options on its children and stacks from the top. An `HStack` honors vertical options on its children and stacks from the start. A `Grid` honors both, inside the cell. `Fill` takes the space the parent gives that axis. `Start`, `Center`, and `End` keep the view at its size and place that box in the parent. There is no `Center` component. Put the view in a parent that honors both axes, such as `Grid`, and set both alignments to `Center`. `BoxView` is the colored rectangle used in the sample. `Color` is a theme color. `Fill` is a CSS color or gradient and replaces `Color`. `CornerRadius` is a theme radius. `Radius` is one length, or four lengths for the top-left, top-right, bottom-left, and bottom-right, and it replaces `CornerRadius`. `Grid` `ColumnDefinitions` and `RowDefinitions` use the Maui shorthand (`*`, `2*`, `Auto`, or a length). A set column list replaces `Columns`. Unset row definitions stay implicit so children keep flowing. `Padding` on a grid reads the theme scale. `ScrollView` scrolls one child. `Orientation` is `Vertical` by default, or `Horizontal`, `Both`, or `Neither`. A vertical scroll lets the child grow taller than the viewport. A horizontal scroll lets it grow wider. `Neither` clips and ignores `ScrollToAsync`. `HorizontalScrollBarVisibility` and `VerticalScrollBarVisibility` are `Default`, `Always`, or `Never`. `ScrollX`, `ScrollY`, and `ContentSize` follow the browser. `Scrolled` reports user and programmatic scrolls. `ScrollToAsync` scrolls to a position or to an element (`MakeVisible`, `Start`, `Center`, `End`). The viewport needs a size on the scrolling axis, or the scroll view grows with its child.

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

A component starts as a GitHub issue. Before editing, read the Maui API docs for the component you are writing or changing, then read the issue. Both rules apply to every component, current and future: check the Maui API docs, and implement only the APIs and features that make sense on the web. Do not ship a subset of those.

Create a branch from `main` named `{issue}-{slug}`, for example `1-add-vstack`. Do the work on that branch. `main` stays free of the unmerged work.

When the branch is merged, delete it locally and on origin, and close the issue.

Do not commit, push, or merge unless the user asks.
