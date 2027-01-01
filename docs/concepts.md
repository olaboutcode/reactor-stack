# Concepts

A Reactor.Stack component is a Razor tag. Parameters use the short names from [MauiReactor](https://github.com/adospace/reactorui-maui): `Spacing`, `HCenter`, `GridRow`. Children are nested content. The shared surface is documented in [Primitives](primitives.md). Theme values are documented in [Theming](theming.md).

## Composition

Parent and child are both components. The parent declares a `ChildContent` parameter, and the markup nested inside the tag is that content.

```razor
<VStack Spacing="SpacingScale.Md">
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

`SpacingScale` in `ReactorStack.Theme` is the spacing scale: `None`, `Xs`, `Sm`, `Md`, `Lg`, and `Xl`. `None` adds no class. The other steps read `--spacing-xs` through `--spacing-xl`. The lengths live on `AppTheme.Spacing`.

`VStack.Spacing`, `HStack.Spacing`, `Grid.RowSpacing`, and `Grid.ColumnSpacing` are one step. The gap between children stays a single step.

`Padding` and `Margin` are a `Thickness` of those steps. One step sets every side. Two steps are the horizontal sides, then the vertical sides. Four steps are left, top, right, and bottom. `Horizontal` sets the left and right. `Vertical` sets the top and bottom. `Only` sets the sides you name.

```razor
<VStack Spacing="SpacingScale.Md" Padding="SpacingScale.Lg">
    <Label Text="One" />
    <Label Text="Two" />
</VStack>

<VStack Padding="Thickness.Vertical(SpacingScale.Md)">
    <Label Text="Top and bottom" />
</VStack>

<VStack Padding="Thickness.Only(right: SpacingScale.Lg)">
    <Label Text="Right" />
</VStack>
```

`Padding` on `Layout` defaults to none. `Margin` on `View` uses the same thickness and defaults to none. A uniform step still reads one `--spacing-*` variable.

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
