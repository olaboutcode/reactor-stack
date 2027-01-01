# Higher-level components

`ReactorStack.Components` holds components composed from the base library. The base stays variant-free. A button variant, a card, or a field with a label lives here.

A composed component is a tree of smaller parts. Callers nest the pieces, and each piece is its own Razor file in the component folder. Each piece is built from a base component and forwards that component's layout parameters. Parameters shared by the pieces live on one base class. `Spacing`, `Padding`, and `Columns` stay on the theme steps. The caller sets them. `Card` is a `Border`. `CardHeader` is a `Grid`. `CardTitle` and `CardDescription` are labels. `CardAction` and `CardFooter` are horizontal stacks. `CardContent` is a vertical stack. A component with no pieces, such as `Button`, stays one file and nests the base button. Copy the folder into an app to own it and edit it. A public enum that belongs to one component sits in a sibling file in the same folder. `SizingScale` lives in the theme.

The files read the theme with Tailwind, for example `bg-[hsl(var(--primary))]` and `rounded-[var(--radius)]`.

An animated component injects `IAnime`. The host registers it once:

```csharp
builder.Services.AddBlazorAnime();
```

The composed sample does this in `samples/ReactorStack.High/Program.cs`. Blazor loads the package script. Each component has its own page. The button is on `/button`. The card is on `/card`.

`Button` takes `Variant` (`Default`, `Outline`, `Ghost`, `Destructive`, `Link`), `Size` as a `SizingScale` (`Sm`, `Md`, `Lg`, `Icon`), `Text`, `OnClick`, `Loading`, and `IsEnabled`. `Sm` uses horizontal padding from `--spacing-sm`, vertical padding from `--spacing-xs`, and `text-sm`. `Md` keeps the base inset and uses `text-base`. `Lg` uses horizontal padding from `--spacing-lg`, vertical padding from `--spacing-sm`, and `text-lg`. `Icon` uses equal padding from `--spacing-sm`. `Loading` disables the button and shows an `ActivityIndicator` with the label. A press scales the button to `0.98` and back over 150ms.

`Card` takes `Variant` (`Default`, `Outline`). `Default` fills with `--background`. `Outline` is transparent. The border and the radius stay on the theme. Every piece inherits `CardBase`, which holds `Padding` as a `Thickness`, grid placement, `Class`, and extra attributes, and forwards them. `CardSlot` adds child content. `CardContent`, `CardFooter`, and `CardAction` inherit `CardSpaced`, so the gap is a `SpacingScale` step. `CardTitle` and `CardDescription` inherit `CardText` (`Text`, `Heading`, `TextColor`, `FontSize`, `LineHeight`). `CardHeader` adds `Columns`, `Rows`, `RowSpacing`, and `ColumnSpacing`. `CardAction` adds alignment. The caller supplies the stack and sets the theme steps. On first render the card fades in and moves `--spacing-sm` over 200ms.

```bash
dotnet run --project samples/ReactorStack.High
```
