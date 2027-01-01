# Reactor.Stack docs

Reactor.Stack is a Blazor component library. Layout and controls that make sense on the web stay declarative. `ThemeProvider` writes `AppTheme` onto CSS custom properties, and the components read those variables with Tailwind.

The public landing page is the repository [README](../README.md). This folder is the reference. `PLAN.md` is an internal scope note.

## Pages

- [Getting started](getting-started.md) installs the package, adds Tailwind, and wraps a page in `ThemeProvider`.
- [Concepts](concepts.md) covers composition, alignment, spacing, shared visuals, and text binding.
- [Theming](theming.md) covers `AppTheme`, the CSS variables, `SizingScale`, and a custom theme.
- [Primitives](primitives.md) lists the parameters on `View`, `Layout`, and `InputView`.
- [Components](components/README.md) indexes layouts, controls, and overlays.
- [Recipes](recipes.md) shows a form, a card, a list, a dialog, and a themed page.
- [Higher-level components](components-library.md) describes the composed library.

## Samples

The base gallery is `samples/ReactorStack.Base`.

```bash
dotnet run --project samples/ReactorStack.Base
```

| Route | Components |
| --- | --- |
| `/stack` | `VStack`, `HStack` |
| `/grid` | `Grid` |
| `/scroll` | `ScrollView`, `VScrollView`, `HScrollView` |
| `/flexlayout` | `FlexLayout` |
| `/absolutelayout` | `AbsoluteLayout` |
| `/collectionview` | `CollectionView` |
| `/carouselview` | `CarouselView` |
| `/border` | `Border` |
| `/button` | `Button` |
| `/entry` | `Entry` |
| `/searchbar` | `SearchBar` |
| `/editor` | `Editor` |
| `/label` | `Label` |
| `/image` | `Image` |
| `/imagebutton` | `ImageButton` |
| `/webview` | `WebView` |
| `/checkbox` | `CheckBox` |
| `/switch` | `Switch` |
| `/radiobutton` | `RadioButton` |
| `/slider` | `Slider` |
| `/stepper` | `Stepper` |
| `/dropdown` | `Dropdown` |
| `/picker` | `Picker` |
| `/calendar` | `Calendar` |
| `/datepicker` | `DatePicker` |
| `/timepicker` | `TimePicker` |
| `/activityindicator` | `ActivityIndicator` |
| `/progressbar` | `ProgressBar` |
| `/dialog` | `Dialog` |

Composed components are shown in `samples/ReactorStack.High`. The button is at `/button`. The card is at `/card`.

```bash
dotnet run --project samples/ReactorStack.High
```
