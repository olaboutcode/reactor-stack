# Plan

ReactorStack maps Maui and MauiReactor components that make sense on the web to Blazor. Theme stays in C#. Tailwind reads the CSS variables. A type's namespace matches its folder under `src/ReactorStack`.

`AppTheme` and `ThemeProvider` are in the library. Layout, controls, and overlays are the open [New Component](https://github.com/olaboutcode/reactor-stack/issues?q=is%3Aopen+label%3A%22New%20Component%22) issues, titled `Add <Component>`. Implement a component from its issue. Leave a component out when it has no honest web equivalent.

The sample is `samples/ReactorStack.Web`. It hosts `ThemeProvider` and does not invent a component the library does not have.
