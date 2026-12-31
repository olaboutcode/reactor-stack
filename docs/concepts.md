# Concepts

A Reactor.Stack component is a Razor tag. Parameters use the short names from [MauiReactor](https://github.com/adospace/reactorui-maui): `Spacing`, `HCenter`, `GridRow`. Children are nested content. The shared surface is documented in [Primitives](primitives.md). Theme values are documented in [Theming](theming.md).

## Composition

Parent and child are both components. The parent declares a `ChildContent` parameter, and the markup nested inside the tag is that content.

```razor
<VStack Spacing="StackSpacing.Md">
    <Label Text="Name" />
    <Entry @bind-Text="name" Placeholder="Name" />
</VStack>
```

Some components name the slot. `Dropdown` takes a `Trigger` and a dropped view. `CollectionView` takes an `ItemTemplate`. `Button` uses child content as the label when `Text` is unset.

`View`, `Layout`, and `InputView` are C# bases. They do not render an element. The concrete component renders the element and applies the shared style.

There is no `Center` component. Put the view in a parent that honors both axes, such as `Grid`, and set `Center`.

## Alignment

Every view places itself with `HStart`, `HCenter`, `HEnd`, `HFill`, `VStart`, `VCenter`, `VEnd`, `VFill`, and `Center`.

No flag means fill on that axis. One flag per axis. Two flags on the same axis throw. `Center` sets an axis that has no flag of its own, so `<BoxView Center />` centers on both axes, and `<BoxView Center HStart />` starts on the horizontal axis and centers on the vertical axis.

`Fill` takes the space the parent gives that axis. `Start`, `Center`, and `End` keep the view at its size and place that box in the parent.

Which parent reads the flags on its children:

- `VStack` honors the horizontal flags and stacks from the top.
- `HStack` honors the vertical flags and stacks from the start.
- `Grid` honors both, inside the cell.

`FlexLayout` places its children with `Direction`, `JustifyContent`, `AlignItems`, `AlignContent`, `Wrap`, and `Position`. The alignment flags on the flex layout place that layout in its parent. `AbsoluteLayout` places each child with `AbsoluteLayoutBounds` and `AbsoluteLayoutFlags`.

Tailwind is the class layer: horizontal alignment is `justify-self-*`, and vertical alignment is `self-*`.

## Spacing and padding

A gap or a padding step is an enum. `None` adds no gap. The other steps read the theme lengths `--spacing-xs` through `--spacing-xl`.

| Enum | Namespace | Used by |
| --- | --- | --- |
| `StackSpacing` | `ReactorStack.Layout.VStack` | `VStack.Spacing` |
| `StackSpacing` | `ReactorStack.Layout.HStack` | `HStack.Spacing` |
| `GridSpacing` | `ReactorStack.Layout.Grid` | `Grid.RowSpacing`, `Grid.ColumnSpacing` |
| `LayoutSpacing` | `ReactorStack.Primitives` | `Padding` on a layout, and `Margin` on a view |

`VStack` and `HStack` each own a `StackSpacing` enum with the same member names: `None`, `Xs`, `Sm`, `Md`, `Lg`, `Xl`. Importing both namespaces makes the name ambiguous. Alias one of them:

```razor
@using VStackSpacing = ReactorStack.Layout.VStack.StackSpacing

<VStack Spacing="VStackSpacing.Md">
    <Label Text="One" />
    <Label Text="Two" />
</VStack>
```

`Padding` on `Layout` defaults to `LayoutSpacing.None`. `Margin` on `View` uses the same steps and defaults to none.

## Shared visuals

`View` carries size, alignment, grid placement, absolute-layout bounds, opacity, background, visibility, stacking, margin, flow direction, hit testing, and a transform. `Layout` adds `Padding` and `IsClippedToBounds`. `InputView` adds the text value and the text style.

`Width` and `Height` are CSS lengths. A value that is not a length is rejected. Whitespace leaves that side unset.

`IsEnabled` false marks a layout inert. On a button, a field, a checkbox, a switch, a radio button, a slider, a stepper, a picker, a date picker, and a time picker, it disables the control. On a dropdown it keeps the panel closed.

`Class` appends extra Tailwind classes. Extra HTML attributes are forwarded.

The full list is in [Primitives](primitives.md).

## Text binding

`Entry`, `Editor`, and `SearchBar` inherit `InputView`.

`@bind-Text` writes the next text through `TextChanged`. `OnTextChanged` still runs and reports `OldTextValue` and `NewTextValue`. The field does not assign `Text`. The parent owns the value.

```razor
<Entry @bind-Text="name" Placeholder="Name" />
<Entry Text="@name" TextChanged="SetName" OnTextChanged="NameChanged" />
```

`MaxLength` defaults to `int.MaxValue`. A negative length is rejected.

`TextColor`, `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, and `TextTransform` are the shared text style. `PlaceholderColor` colors the placeholder. Unset keeps the color the control already paints. `Picker`, `DatePicker`, and `TimePicker` have their own text parameters and do not take `TextTransform`.

## Theme variables

A component reads a theme value with Tailwind. A color channel omits the `hsl()` wrapper, so the class is `bg-[hsl(var(--primary))]`. A length is already a CSS length, so the class is `gap-[var(--spacing-md)]` or `rounded-[var(--radius)]`.

`ThemeProvider` writes the variables. App markup can read the same names. See [Theming](theming.md).
