# Plan

ReactorStack maps Maui and MauiReactor components that make sense on the web to Blazor. Theme stays in C#. Tailwind reads the CSS variables. A type's namespace matches its folder under `src/ReactorStack`. A component and the types that exist for it share a directory named after the component.

Before writing or changing any component, read the Maui API docs for that component. This applies to every component that already ships and to every component added later. Implement only the documented APIs and features that make sense on the web. Do not ship a subset of those. Leave out a member that does not make sense on the web. Leave a component out when the component itself does not make sense on the web.

`AppTheme`, `ThemeProvider`, `VStack`, `HStack`, `Grid`, `GridCell`, `ScrollView`, and `BoxView` are in the library. Each view has `HorizontalAlignment` and `VerticalAlignment` (`Start`, `Center`, `End`, `Fill`), matching Maui. A vertical stack only honors the horizontal option. A horizontal stack only honors the vertical option. A grid honors both. `ScrollView` scrolls one child. `Orientation` is `Vertical` by default, or `Horizontal`, `Both`, or `Neither`. Scroll bar visibility, scroll position, content size, `Scrolled`, and `ScrollToAsync` are part of that view. There is no `Center` component. The other layout, controls, and overlays are the open [New Component](https://github.com/olaboutcode/reactor-stack/issues?q=is%3Aopen+label%3A%22New%20Component%22) issues, titled `Add <Component>`. Implement a component from its issue, on a branch named `{issue}-{slug}`. When that branch is merged, delete it and close the issue.

Base primitives come first. Complex components are composed from them and follow the shadcn look.

The sample is `samples/ReactorStack.Web`. It hosts `ThemeProvider`. Related components share a page, such as `/stack` for `VStack` and `HStack`, `/grid` for `Grid`, and `/scroll` for `ScrollView`. A page is added when the first component in that family exists. The sample does not invent a component the library does not have.
