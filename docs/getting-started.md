# Getting started

Add the package to a Blazor app on `net11.0`.

```bash
dotnet add package Reactor.Stack
```

The package id is `Reactor.Stack`. Each component lives in the namespace of its folder. A page imports the namespaces it uses.

## Tailwind

The components are styled with Tailwind classes, including arbitrary values such as `bg-[hsl(var(--primary))]` and `gap-[var(--spacing-md)]`. Load Tailwind so those classes exist.

The sample loads the CDN script in `App.razor`:

```html
<script src="https://cdn.tailwindcss.com"></script>
```

A built Tailwind stylesheet works the same way when it includes the classes the components emit. Theme colors stay in CSS variables, so the stylesheet does not hard-code the palette.

## ThemeProvider

`ThemeProvider` writes the theme onto `:root`. Put it around the content that uses the components. The sample does this in the main layout.

```razor
@using ReactorStack.Theme

<ThemeProvider Theme="AppTheme.Default">
    @Body
</ThemeProvider>
```

`AppTheme.Default` is the light theme. See [Theming](theming.md) for the values and a custom theme.

## A first page

```razor
@page "/hello"
@using ReactorStack.Primitives
@using ReactorStack.Theme
@using ReactorStack.Layout.VStack
@using ReactorStack.Controls.Button
@using ReactorStack.Controls.Label

<ThemeProvider Theme="AppTheme.Default">
    <VStack Spacing="StackSpacing.Md" Padding="LayoutSpacing.Lg">
        <Label Heading="1" Text="Hello" />
        <Button Text="Save" OnClicked="Save" />
    </VStack>
</ThemeProvider>

@code {
    private void Save()
    {
    }
}
```

`StackSpacing` here is `ReactorStack.Layout.VStack.StackSpacing`. `LayoutSpacing` is `ReactorStack.Primitives.LayoutSpacing`. When a file imports both `VStack` and `HStack`, alias one spacing enum, because each stack owns a type named `StackSpacing`:

```razor
@using VStackSpacing = ReactorStack.Layout.VStack.StackSpacing
```

Shared parameters such as `Padding`, `Width`, and `IsEnabled` are documented in [Primitives](primitives.md).

## Run the sample

```bash
dotnet run --project samples/ReactorStack.Base
```

The base sample is `samples/ReactorStack.Base`, a Blazor Web App on Interactive Server. It loads Tailwind from the CDN, sets Lexend as the typeface, and wraps the page in `ThemeProvider`. Routes are listed on the [docs home](README.md). Composed components are shown in `samples/ReactorStack.High`.
