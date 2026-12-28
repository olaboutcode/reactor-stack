# Reactor.Stack

[![CI](https://github.com/olaboutcode/reactor-stack/actions/workflows/ci.yml/badge.svg)](https://github.com/olaboutcode/reactor-stack/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/Reactor.Stack.svg)](https://www.nuget.org/packages/Reactor.Stack/)

Blazor components with a [MauiReactor](https://github.com/adospace/reactorui-maui) shape. Layout and controls that make sense on the web stay declarative. Theme values live in C#. Tailwind reads them as CSS custom properties. A component is a small Razor file you can own and edit.

Base primitives come first. Later components are composed from them and follow the shadcn look.

The package id is `Reactor.Stack`. The root namespace is `ReactorStack`, and each folder adds a segment (`ReactorStack.Theme`). The library targets `net11.0`.

`AppTheme`, `ThemeProvider`, `VStack`, `HStack`, `Grid`, `GridCell`, and `BoxView` ship now. The other layout, controls, and overlays are the open [New Component](https://github.com/olaboutcode/reactor-stack/issues?q=is%3Aopen+label%3A%22New%20Component%22) issues.

## Structure

```
ReactorStack.slnx
src/ReactorStack/             packable Razor class library
samples/ReactorStack.Web/     Blazor Web App, Interactive Server
tests/ReactorStack.Tests/
```

Theme types live in `Theme` (`ReactorStack.Theme`). Each component lives in its own directory under `Layout`, `Controls`, or `Overlays`, and that directory is the namespace. `VStack` is `ReactorStack.Layout.VStack`. `HStack` is `ReactorStack.Layout.HStack`. `Grid` is `ReactorStack.Layout.Grid`. `BoxView` is `ReactorStack.Controls.BoxView`.

## Run the sample

```bash
dotnet run --project samples/ReactorStack.Web
```

The sample loads Tailwind from the CDN, sets Lexend as the typeface, and wraps the page in `ThemeProvider`. Related components share a page. Stacks are at `/stack`. The grid is at `/grid`.

```razor
<ThemeProvider Theme="AppTheme.Default">
    @Body
</ThemeProvider>
```

`VStack` stacks its children vertically. `HStack` stacks them horizontally. `Spacing` and `Padding` read the theme scale. Each stack owns those types in its own namespace.

`HorizontalAlignment` and `VerticalAlignment` are Maui's `Start`, `Center`, `End`, and `Fill` on that view. The default is `Fill`. Tailwind is the class layer: horizontal is `justify-self-*` and vertical is `self-*`. A `VStack` honors the horizontal option and stacks from the top. An `HStack` honors the vertical option and stacks from the start. A `Grid` honors both. `BoxView` is a colored rectangle. Its default size is 40 by 40 when that axis is not `Fill`. `Width` and `Height` are CSS lengths for `WidthRequest` and `HeightRequest`.

```razor
<VStack Spacing="StackSpacing.Md">
    <BoxView HorizontalAlignment="BoxAlignment.Center" CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
    <BoxView Color="BoxColor.Muted" CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
</VStack>

<Grid Columns="1" Class="h-28 grid-rows-1">
    <BoxView HorizontalAlignment="BoxAlignment.Center" VerticalAlignment="BoxAlignment.Center"
             CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
</Grid>
```

`Grid` places children in column order. `RowSpacing` and `ColumnSpacing` read the theme scale. `GridCell` sets a zero-based row and column, plus a span. `/stack` and `/grid` show every spacing, alignment, padding, column count, gap, and span.

```razor
<Grid Columns="3" RowSpacing="GridSpacing.Md" ColumnSpacing="GridSpacing.Md">
    <GridCell ColumnSpan="2">One</GridCell>
    <GridCell>Two</GridCell>
    <GridCell Column="0" Row="1" ColumnSpan="3">Three</GridCell>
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
