# Reactor.Stack

[![CI](https://github.com/olaboutcode/reactor-stack/actions/workflows/ci.yml/badge.svg)](https://github.com/olaboutcode/reactor-stack/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/Reactor.Stack.svg)](https://www.nuget.org/packages/Reactor.Stack/)

Blazor components with a [MauiReactor](https://github.com/adospace/reactorui-maui) shape. A component is a Razor tag: children nest inside it, and parameters such as `Spacing`, `Center`, and `HStart` sit on the tag. Theme values live in C# and become CSS custom properties. Tailwind styles the components. Each component is a small Razor file.

The package id is `Reactor.Stack`. The root namespace is `ReactorStack`. The library targets `net11.0`.

## Install

```bash
dotnet add package Reactor.Stack
```

## Start

```razor
<ThemeProvider Theme="AppTheme.Default">
    <VStack Spacing="LayoutSpacing.Md" Padding="LayoutSpacing.Lg">
        <Label Heading="1" Text="Hello" />
        <Button Text="Save" OnClicked="Save" />
    </VStack>
</ThemeProvider>
```

Wrap the page in `ThemeProvider` and load Tailwind so the component classes apply. The [getting started](docs/getting-started.md) page has the usings, the stylesheet, and a complete page.

## Sample

```bash
dotnet run --project samples/ReactorStack.Base
```

The base sample is a Blazor Web App. Stacks are at `/stack`, and each other component has its own route. The [docs home](docs/README.md) lists them.

Composed components are shown in `samples/ReactorStack.High`. The button is at `/button`. The card is at `/card`.

```bash
dotnet run --project samples/ReactorStack.High
```

## Docs

The reference lives in [docs/README.md](docs/README.md): concepts, theming, shared parameters, components, and a few recipes.

## License

MIT. See [LICENSE](LICENSE).
