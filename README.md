# Reactor.Stack

[![CI](https://github.com/olaboutcode/reactor-stack/actions/workflows/ci.yml/badge.svg)](https://github.com/olaboutcode/reactor-stack/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/Reactor.Stack.svg)](https://www.nuget.org/packages/Reactor.Stack/)

Blazor components with a [MauiReactor](https://github.com/adospace/reactorui-maui) shape. Layout and controls that make sense on the web stay declarative. Theme values live in C#. Tailwind reads them as CSS custom properties. A component is a small Razor file you can own and edit.

Base primitives come first. Later components are composed from them and follow the shadcn look.

The package id is `Reactor.Stack`. The root namespace is `ReactorStack`, and each folder adds a segment (`ReactorStack.Theme`). The library targets `net11.0`.

`AppTheme`, `ThemeProvider`, `VStack`, `HStack`, `Grid`, `GridCell`, `ScrollView`, and `BoxView` ship now. The other layout, controls, and overlays are the open [New Component](https://github.com/olaboutcode/reactor-stack/issues?q=is%3Aopen+label%3A%22New%20Component%22) issues.

## Structure

```
ReactorStack.slnx
src/ReactorStack/             packable Razor class library
samples/ReactorStack.Web/     Blazor Web App, Interactive Server
tests/ReactorStack.Tests/
```

Theme types live in `Theme` (`ReactorStack.Theme`). `LayoutOptions` and `LayoutAlignment` live in `Primitives` (`ReactorStack.Primitives`). Each component lives in its own directory under `Layout`, `Controls`, or `Overlays`, and that directory is the namespace. `VStack` is `ReactorStack.Layout.VStack`. `HStack` is `ReactorStack.Layout.HStack`. `Grid` is `ReactorStack.Layout.Grid`. `ScrollView` is `ReactorStack.Layout.ScrollView`. `BoxView` is `ReactorStack.Controls.BoxView`.

## Run the sample

```bash
dotnet run --project samples/ReactorStack.Web
```

The sample loads Tailwind from the CDN, sets Lexend as the typeface, and wraps the page in `ThemeProvider`. Related components share a page. Stacks are at `/stack`. The grid is at `/grid`. The scroll view is at `/scroll`.

```razor
<ThemeProvider Theme="AppTheme.Default">
    @Body
</ThemeProvider>
```

`VStack` stacks its children vertically. `HStack` stacks them horizontally. `Spacing` and `Padding` read the theme scale. Each stack owns those types in its own namespace.

`HorizontalOptions` and `VerticalOptions` are one `LayoutOptions` on every view. `Alignment` is `Start`, `Center`, `End`, or `Fill`. The default is `Fill`, which does not expand. `Expands` is the other field. A vertical stack, a horizontal stack, and a grid ignore it. A star row or column takes that leftover space. Tailwind is the class layer: horizontal is `justify-self-*` and vertical is `self-*`. A `VStack` honors the horizontal option and stacks from the top. An `HStack` honors the vertical option and stacks from the start. A `Grid` honors both. `BoxView` is a colored rectangle. `Color` is a theme color. `Fill` is a CSS color or gradient and replaces `Color`. `CornerRadius` is a theme radius. `Radius` is Maui's corner radius: one length, or four lengths for the top-left, top-right, bottom-left, and bottom-right. A number is pixels. `Radius` replaces `CornerRadius`. The default size is 40 by 40 when that alignment is not `Fill`. `Width` and `Height` are CSS lengths for `WidthRequest` and `HeightRequest`.

```razor
<VStack Spacing="StackSpacing.Md">
    <BoxView HorizontalOptions="LayoutOptions.Center" CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
    <BoxView Color="BoxColor.Muted" CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
</VStack>

<Grid Columns="1" Class="h-28 grid-rows-1">
    <BoxView HorizontalOptions="LayoutOptions.Center" VerticalOptions="LayoutOptions.Center"
             CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
</Grid>
```

`ScrollView` scrolls one child. `Orientation` is `Vertical` by default, or `Horizontal`, `Both`, or `Neither`. A vertical scroll lets the child grow taller than the viewport and keeps the width inside it. A horizontal scroll lets the child grow wider and keeps the height inside it. `Neither` clips and does not scroll. `HorizontalScrollBarVisibility` and `VerticalScrollBarVisibility` are `Default`, `Always`, or `Never`. `Never` hides the bar and still scrolls. `ScrollX`, `ScrollY`, and `ContentSize` follow the browser. `Scrolled` fires for a user scroll and for `ScrollToAsync`. `ScrollToAsync` moves to a pixel position, or brings an element to `MakeVisible`, `Start`, `Center`, or `End`. Give the scrolling axis a size, or the scroll view grows with its child and does not scroll. `Padding` reads the theme scale and insets the scrollport.

```razor
<ScrollView Class="h-40">
    <VStack Spacing="StackSpacing.Md">
        <BoxView CornerRadius="BoxRadius.Md" Height="2.5rem" />
        <BoxView Color="BoxColor.Muted" CornerRadius="BoxRadius.Md" Height="2.5rem" />
    </VStack>
</ScrollView>
```

`Grid` places children in column order. `Columns` is a count of equal star columns. `ColumnDefinitions` and `RowDefinitions` use the Maui shorthand: `*` and `2*` are star tracks, `Auto` sizes to the content, and a number is pixels. A CSS length such as `6rem` is also a track. A set column list replaces `Columns`. Unset row definitions stay implicit, so children keep flowing. `RowSpacing`, `ColumnSpacing`, and `Padding` read the theme scale. `GridCell` sets a zero-based row and column, plus a span. `/stack`, `/grid`, and `/scroll` show every spacing, alignment, padding, column count, definition, gap, span, box color, radius, fill, and scroll orientation.

```razor
<Grid Columns="3" RowSpacing="GridSpacing.Md" ColumnSpacing="GridSpacing.Md">
    <GridCell ColumnSpan="2">One</GridCell>
    <GridCell>Two</GridCell>
    <GridCell Column="0" Row="1" ColumnSpan="3">Three</GridCell>
</Grid>

<Grid ColumnDefinitions="*,2*,Auto" RowDefinitions="Auto,*" Padding="GridSpacing.Md">
    <BoxView Height="2.5rem" />
    <BoxView Color="BoxColor.Muted" Width="4rem" Height="2.5rem" />
    <BoxView Fill="linear-gradient(90deg, #6d28d9, #dc2626)" Radius="60,20,20,60" Width="8rem" Height="2.5rem" />
</Grid>
```

`AppTheme.Default` writes HSL channels such as `--primary: 221 83% 53%`. A component reads them with Tailwind, for example `bg-[hsl(var(--primary))]`.

## Build

Warnings fail the library and the test project. The sample is not a gate.

```bash
dotnet test tests/ReactorStack.Tests/ReactorStack.Tests.csproj -c Release --nologo
dotnet build samples/ReactorStack.Web/ReactorStack.Web.csproj -c Release --nologo
```

## License

MIT. See [LICENSE](LICENSE).
