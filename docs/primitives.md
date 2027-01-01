# Primitives

`View`, `Layout`, and `InputView` live in `ReactorStack.Primitives`. A concrete component inherits one of them and declares only the parameters it adds. The bases do not render an element. The component renders the element, writes the shared style, and forwards `Class` and extra attributes.

`Dialog` stands outside these bases. Its parameters are `Open`, `Title`, `OnDismiss`, and child content.

## View

`View` is the shared surface for a component that draws a box.

### Alignment

| Parameter | Meaning |
| --- | --- |
| `HStart`, `HCenter`, `HEnd`, `HFill` | Horizontal placement. One flag per axis. |
| `VStart`, `VCenter`, `VEnd`, `VFill` | Vertical placement. One flag per axis. |
| `Center` | Sets an axis that has no flag of its own. |

No flag means fill. Two flags on one axis throw. `Fill` takes the space the parent gives that axis. `Start`, `Center`, and `End` keep the view at its size.

A `VStack` honors the horizontal flags. An `HStack` honors the vertical flags. A `Grid` honors both inside the cell.

### Grid and absolute placement

These parameters sit on the child, not on the grid or the absolute layout.

| Parameter | Default | Meaning |
| --- | --- | --- |
| `GridColumn` | unset | Zero-based column. A negative index is rejected. |
| `GridRow` | unset | Zero-based row. A negative index is rejected. |
| `GridColumnSpan` | `1` | Columns to span. A span below 1 is rejected. |
| `GridRowSpan` | `1` | Rows to span. A span below 1 is rejected. |
| `AbsoluteLayoutBounds` | unset | `x, y, width, height`, separated by a comma or a space. |
| `AbsoluteLayoutFlags` | `None` | Which sides are fractions of the layout. |

`Auto` in a bound keeps that side at the child's size. A proportional side is a fraction from 0 to 1. The flag names are `None`, `XProportional`, `YProportional`, `WidthProportional`, `HeightProportional`, `PositionProportional`, `SizeProportional`, and `All`.

### Size and input

| Parameter | Default | Meaning |
| --- | --- | --- |
| `Width`, `Height` | unset | CSS lengths. A value that is not a length is rejected. Whitespace leaves that side unset. |
| `IsEnabled` | `true` | `false` marks a layout inert, disables an interactive control, and keeps a dropdown closed. |
| `Class` | unset | Extra Tailwind classes, appended after the component classes. |

Extra HTML attributes are forwarded. On `CheckBox`, `Switch`, and `RadioButton` they land on the native input. On other views they land on the root element.

### Paint, box, and transform

| Parameter | Default | Meaning |
| --- | --- | --- |
| `Opacity` | opaque | A fraction from 0 to 1. A value outside that range is rejected. |
| `BackgroundColor` | unset | A CSS color. |
| `Background` | unset | A CSS color or gradient. It replaces `BackgroundColor`. |
| `IsVisible` | `true` | `false` sets `display: none`. The view stays in the tree. |
| `ZIndex` | unset | Stacking order. |
| `Margin` | `None` | A `Thickness` of theme steps. One step sets every side. Two steps are horizontal, then vertical. Four steps are left, top, right, and bottom. |
| `FlowDirection` | `MatchParent` | `LeftToRight` sets `dir="ltr"`. `RightToLeft` sets `dir="rtl"`. `MatchParent` leaves `dir` unset. |
| `InputTransparent` | `false` | `true` sets `pointer-events: none`. |
| `TranslationX`, `TranslationY` | `0` | A shift in pixels. A value that is not finite is rejected. |
| `Rotation` | `0` | Degrees. A value that is not finite is rejected. |
| `Scale` | `1` | Uniform scale. A value that is not finite is rejected. |
| `ScaleX`, `ScaleY` | unset | Per-axis scale. Each overrides `Scale` on that axis. |

`TranslationX`, `TranslationY`, `Rotation`, `Scale`, `ScaleX`, and `ScaleY` share one transform: translate, then rotate, then scale. An identity transform is omitted.

## Layout

`Layout` inherits `View` and adds the parameters a parent uses to inset and clip its children.

| Parameter | Default | Meaning |
| --- | --- | --- |
| `Padding` | `None` | A `Thickness` of theme steps. `None` on every side adds no padding class. |
| `IsClippedToBounds` | `false` | `true` sets `overflow: hidden` on the layout root. |

`SpacingScale` is the gap on `VStack`, `HStack`, and `Grid`, and each side of a `Thickness`. The steps are `None`, `Xs`, `Sm`, `Md`, `Lg`, and `Xl`. `Thickness.From` takes one step, a horizontal step and a vertical step, or left, top, right, and bottom. `Horizontal` and `Vertical` set one axis. `Only` sets the named sides.

On a scroll view, `IsClippedToBounds` clips the outer frame. The scrollport still scrolls.

`VStack`, `HStack`, `Grid`, `ScrollView`, `FlexLayout`, `AbsoluteLayout`, and `Border` inherit `Layout`. `Border` also declares `Padding` for its own inset.

## InputView

`InputView` inherits `View` and adds the shared field. `Entry`, `Editor`, and `SearchBar` inherit it. The field does not assign `Text`. The parent owns the value.

| Parameter | Default | Meaning |
| --- | --- | --- |
| `Text` | unset | The current text. |
| `Placeholder` | unset | The empty prompt. |
| `MaxLength` | `int.MaxValue` | A negative length is rejected. |
| `IsReadOnly` | `false` | The field shows the text and ignores edits. |
| `TextChanged` | unset | `EventCallback<string?>`. `@bind-Text` uses this callback. |
| `OnTextChanged` | unset | Reports `OldTextValue` and `NewTextValue` on `TextChangedEventArgs`. |
| `TextColor` | unset | A CSS color for the text. |
| `FontFamily` | unset | A CSS font-family list. A semicolon or a brace is rejected. |
| `FontSize` | unset | A number of pixels. It replaces the size class. A negative size, or a size that is not finite, is rejected. |
| `FontAttributes` | unset | `None`, `Bold`, `Italic`, or both. Unset keeps the current weight. |
| `CharacterSpacing` | unset | Extra space between characters, in pixels. A value that is not finite is rejected. |
| `TextTransform` | unset | `None`, `Lowercase`, or `Uppercase`. |
| `PlaceholderColor` | unset | A CSS color for the placeholder. Unset keeps the color the control already paints. |

```razor
<Entry @bind-Text="name" Placeholder="Name" MaxLength="32" />
```

`HorizontalTextAlignment` and `VerticalTextAlignment` are not on `InputView`. `Entry`, `Editor`, `SearchBar`, and `Picker` declare them. The values are `Start`, `Center`, and `End`.

`Picker`, `DatePicker`, and `TimePicker` copy the text-style parameters they use. They do not take `TextTransform` or `PlaceholderColor`.
