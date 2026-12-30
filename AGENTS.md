# Reactor.Stack

ReactorStack is a Blazor component library. A component is a Razor tag, with nested child content and parameters on the tag. Parameter names follow [MauiReactor](https://github.com/adospace/reactorui-maui)'s short methods: `Spacing`, `Center`, `HCenter`, `VCenter`, `GridRow`. MauiReactor writes `VStack(...).Spacing(10).Center()` because that library builds a MAUI tree in C#. Blazor puts those same names on the tag: `<VStack Spacing="10" Center>`. Layout stays declarative. Theme values live in C# and become CSS custom properties. Tailwind styles the components.

The library builds base primitives first: stacks, text, buttons, and the other small controls. Complex components come later. They are composed from those primitives and take the shadcn look. A component stays a readable Razor file.

`README.md` is the public landing page. `docs/PLAN.md` is the scope note. Open issues are the component backlog.

## Layout

- `src/ReactorStack` is the packable library. Root namespace `ReactorStack`. Assembly and package id `Reactor.Stack`. `InternalsVisibleTo` includes `ReactorStack.Tests`.
- `samples/ReactorStack.Web` is the Blazor Web App. Interactive Server. It is not a package and it is not a warning gate. It references the library.
- `tests/ReactorStack.Tests` is xUnit on `net11.0`.
- `Directory.Packages.props` holds package versions. `global.json` pins the SDK to `11.0.100` with `rollForward` `latestFeature`.

The namespace follows the folder under `src/ReactorStack`. Theme types stay together in `Theme` (`ReactorStack.Theme`). `View`, `Layout`, `InputView`, `LayoutOptions`, `LayoutAlignment`, and `LayoutSpacing` stay together in `Primitives` (`ReactorStack.Primitives`). Each component has its own directory, and the types that exist for that component live there. `VScrollView` and `HScrollView` live in the `ScrollView` directory, namespace `ReactorStack.Layout.ScrollView`. `Layout/VStack/VStack.razor` is `ReactorStack.Layout.VStack`. `Layout/Grid/Grid.razor` is `ReactorStack.Layout.Grid`. `Controls/Button/Button.razor` is `ReactorStack.Controls.Button`. `Overlays/Dialog/Dialog.razor` is `ReactorStack.Overlays.Dialog`. Leave `@namespace` off a Razor file so the folder is the namespace. A C# file declares that same namespace.

## Names

Use the MauiReactor name when the web mapping is direct: `VStack`, `HStack`, `VScrollView`, `HScrollView`, `Entry`, `Editor`, `ActivityIndicator`, `ProgressBar`. Do not rename those to a web-only word.

One public type per file. The file name matches the type.

Leave out a MauiReactor component that does not make sense on the web. Shells, platform gestures, and native pickers that are not HTML stay out until an issue says otherwise. This applies to every component, current and future.

## Theme

`AppTheme` holds HSL channel strings, spacing lengths, and radii. `ThemeProvider` writes them on `:root`. A component reads a variable with Tailwind, for example `bg-[hsl(var(--primary))]` and `rounded-[var(--radius)]`.

Color values omit the `hsl()` wrapper. Spacing and radius values are CSS lengths. `--radius` is the medium radius.

## Components

Name parameters after the short methods on the matching MauiReactor component in `src/MauiReactor` on [reactorui-maui](https://github.com/adospace/reactorui-maui) `main` (MauiReactor 5, .NET 11). Read that component before writing or changing one. This applies to every component that already ships and to every component added later. Use the short name on the Razor tag. Shared members live on one base, and a Razor file declares only the members that level adds. `View` carries alignment, grid placement, absolute layout bounds, `Width`, `Height`, `IsEnabled`, `Opacity`, `BackgroundColor`, `Background`, `IsVisible`, `ZIndex`, `Margin`, `FlowDirection`, `InputTransparent`, `TranslationX`, `TranslationY`, `Rotation`, `Scale`, `ScaleX`, `ScaleY`, `Class`, and extra attributes. `Layout` adds `Padding` (`LayoutSpacing`) and `IsClippedToBounds`. `InputView` adds `Text`, `Placeholder`, `MaxLength`, `IsReadOnly`, `OnTextChanged`, `TextColor`, `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, `TextTransform`, and `PlaceholderColor`. `HCenter` is the parameter. `Center` sets both axes. The other alignment parameters are `HStart`, `HEnd`, `HFill`, `VStart`, `VCenter`, `VEnd`, and `VFill`. `Spacing` is the gap. `Grid` takes `Rows` and `Columns`. A child takes `GridRow`, `GridColumn`, `GridRowSpan`, `GridColumnSpan`, `AbsoluteLayoutBounds`, and `AbsoluteLayoutFlags`. `VScrollView` and `HScrollView` inherit `ScrollView` and set `Orientation`. Implement the short members that make sense on the web. Leave out a member that does not make sense on the web, such as a callback that receives the native MAUI control. Leave a component out when the component itself does not make sense on the web. `Dialog` does not inherit `View`.

A new component starts as a GitHub issue titled `Add <Component>`. The issue names the MauiReactor analogue, the file path, and the behavior. Implement the issue. Do not add a component so a sample page can be written.

The sample shows a behavior the library already has. Related components share a page. Stacks are on `/stack` (`Components/Pages/Stack.razor`). `Grid` is on `/grid` (`Components/Pages/GridPage.razor`). `ScrollView` is on `/scroll` (`Components/Pages/ScrollPage.razor`). `FlexLayout` is on `/flexlayout` (`Components/Pages/FlexLayoutPage.razor`). `AbsoluteLayout` is on `/absolutelayout` (`Components/Pages/AbsoluteLayoutPage.razor`). `Border` is on `/border` (`Components/Pages/BorderPage.razor`). `Button` is on `/button` (`Components/Pages/ButtonPage.razor`). `Entry` is on `/entry` (`Components/Pages/EntryPage.razor`). `SearchBar` is on `/searchbar` (`Components/Pages/SearchBarPage.razor`). `Editor` is on `/editor` (`Components/Pages/EditorPage.razor`). `Label` is on `/label` (`Components/Pages/LabelPage.razor`). `Image` is on `/image` (`Components/Pages/ImagePage.razor`). `ImageButton` is on `/imagebutton` (`Components/Pages/ImageButtonPage.razor`). `WebView` is on `/webview` (`Components/Pages/WebViewPage.razor`). `CheckBox` is on `/checkbox` (`Components/Pages/CheckBoxPage.razor`). `Switch` is on `/switch` (`Components/Pages/SwitchPage.razor`). `RadioButton` is on `/radiobutton` (`Components/Pages/RadioButtonPage.razor`). `Slider` is on `/slider` (`Components/Pages/SliderPage.razor`). `Stepper` is on `/stepper` (`Components/Pages/StepperPage.razor`). `Dropdown` is on `/dropdown` (`Components/Pages/DropdownPage.razor`). `Picker` is on `/picker` (`Components/Pages/PickerPage.razor`). `Calendar` is on `/calendar` (`Components/Pages/CalendarPage.razor`). `DatePicker` is on `/datepicker` (`Components/Pages/DatePickerPage.razor`). `TimePicker` is on `/timepicker` (`Components/Pages/TimePickerPage.razor`). `ActivityIndicator` is on `/activityindicator` (`Components/Pages/ActivityIndicatorPage.razor`). `ProgressBar` is on `/progressbar` (`Components/Pages/ProgressBarPage.razor`). `Dialog` is on `/dialog` (`Components/Pages/DialogPage.razor`). A page shows every visual option of the components on it. Add a family page with the first component in that family. The home page links to the pages that exist.

Every view places itself with `HStart`, `HCenter`, `HEnd`, `HFill`, `VStart`, `VCenter`, `VEnd`, `VFill`, and `Center`. No flag means fill. `LayoutOptions` and `LayoutAlignment` live in `ReactorStack.Primitives` and back those flags. The flags do not expand. A star row or column takes leftover space. Tailwind is only the class layer: horizontal is `justify-self-*`, vertical is `self-*`. A `VStack` honors horizontal options on its children and stacks from the top. An `HStack` honors vertical options on its children and stacks from the start. A `Grid` honors both, inside the cell. `Fill` takes the space the parent gives that axis. `Start`, `Center`, and `End` keep the view at its size and place that box in the parent. There is no `Center` component. Put the view in a parent that honors both axes, such as `Grid`, and set both alignments to `Center`. `BoxView` is the colored rectangle used in the sample. `Color` is a theme color. `Fill` is a CSS color or gradient and replaces `Color`. `CornerRadius` is a theme radius. `Radius` is one length, or four lengths for the top-left, top-right, bottom-left, and bottom-right, and it replaces `CornerRadius`. `Columns` and `Rows` use the shorthand (`*`, `2*`, `Auto`, or a length), separated by a comma or a space. Leave `Columns` unset for one star column. Leave `Rows` unset and rows stay implicit so children keep flowing. `Padding` is `LayoutSpacing` on `Layout`. A child places itself with `GridRow`, `GridColumn`, `GridRowSpan`, `GridColumnSpan`, `AbsoluteLayoutBounds`, and `AbsoluteLayoutFlags`. `AbsoluteLayout` places each child with those bounds. `Auto` keeps that side at the child's size. A proportional side is a fraction from 0 to 1. `Padding` comes from `Layout`. `IsEnabled` false marks it inert. `Width` and `Height` are CSS lengths on `View`. `IsEnabled` false marks the view inert. `Opacity` is a fraction from 0 to 1. `BackgroundColor` is a CSS color. `Background` is a CSS color or gradient and replaces `BackgroundColor`. `IsVisible` false removes the view from layout and keeps it in the tree. `ZIndex` is the stacking order. `Margin` is a theme spacing step on every side. `FlowDirection` is `MatchParent`, `LeftToRight`, or `RightToLeft`. `InputTransparent` true ignores pointer input. `TranslationX`, `TranslationY`, `Rotation`, `Scale`, `ScaleX`, and `ScaleY` share one transform. `IsClippedToBounds` clips a layout. On a scroll view it clips the outer frame, and the scrollport still scrolls. `TextColor` is a CSS color. On a button it replaces the primary foreground and the fill stays primary. On a picker and a date picker it colors the selected value, and the empty prompt stays muted. On a radio button it colors the content. `FontFamily` is a CSS font-family list. A semicolon or a brace is rejected. `FontSize` is a number of pixels and replaces the size class. A heading keeps its weight. A negative size, or a size that is not finite, is rejected. `FontAttributes` is `None`, `Bold`, `Italic`, or both. Unset keeps the current weight. `CharacterSpacing` is extra space between characters, in pixels. A value that is not finite is rejected. `TextTransform` is `None`, `Lowercase`, or `Uppercase`. `Picker`, `DatePicker`, and `TimePicker` do not have it. `PlaceholderColor` colors the placeholder on an entry, an editor, and a search bar. Unset keeps the type the control already paints. A button is disabled. An image button is disabled. An entry is disabled. A search bar is disabled. An editor is disabled. A checkbox is disabled. A switch is disabled. A radio button is disabled. A slider is disabled. A stepper is disabled. A dropdown is a trigger and a dropped view. The trigger can be any content. The dropped view can be any content. It opens above the trigger when more room is there. `FitContent` sizes the panel to its content. IsEnabled false does not open it. A picker opens a list. The closed control shows the selection, or Title when nothing is selected. The field is wide enough for its items. The list is at least as wide as the field. Each option fills the list. `ItemTemplate` draws each item. Leave it unset and the item text is shown. It opens above the field when more room is there. IsEnabled false disables it. A calendar shows a month. `Date` is the selected day. Null means none. Days outside `MinimumDate` and `MaximumDate` are disabled. `IsEnabled` false marks it inert. A date picker opens a calendar. The closed control shows the selected day, or a prompt when none is selected. Choosing a day closes it. `IsEnabled` false disables it. A time picker is disabled. `ActivityIndicator` is a spinner. `IsRunning` shows it. It is hidden when it is not running. `Color` is a CSS color, and the default reads the theme primary. The role is `status`. `IsEnabled` false marks it inert. `ProgressBar` shows `Progress`, a fraction from 0 to 1. A value outside that range is rejected. The track reads the theme muted color. The fill reads the theme primary. The role is `progressbar`. `IsEnabled` false marks it inert. `Dialog` is an overlay. It does not inherit `View`. `Open` shows it. `Title` is the heading. `OnDismiss` runs when the backdrop is clicked or Escape is pressed, and the parent updates `Open`. Focus stays inside while it is open. Child content is the body. `ScrollView` scrolls one child. `Orientation` is `Vertical` by default, or `Horizontal`, `Both`, or `Neither`. A vertical scroll lets the child grow taller than the viewport. A horizontal scroll lets it grow wider. `Neither` clips and ignores `ScrollToAsync`. `HorizontalScrollBarVisibility` and `VerticalScrollBarVisibility` are `Default`, `Always`, or `Never`. `ScrollX`, `ScrollY`, and `ContentSize` follow the browser. `Scrolled` reports user and programmatic scrolls. `ScrollToAsync` scrolls to a position or to an element (`MakeVisible`, `Start`, `Center`, `End`). The viewport needs a size on the scrolling axis, or the scroll view grows with its child.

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

A component starts as a GitHub issue. Before editing, read the MauiReactor component you are writing or changing, then read the issue. Expose its short method names as Razor parameters. Implement the members that make sense on the web. Leave out a member that does not make sense on the web. Both rules apply to every component, current and future.

Create a branch from `main` named `{issue}-{slug}`, for example `1-add-vstack`. Do the work on that branch. `main` stays free of the unmerged work.

When the branch is merged, delete it locally and on origin, and close the issue.

Do not commit, push, or merge unless the user asks.
