# Higher-level components

`ReactorStack.Components` holds components composed from the base library. The base stays variant-free. A button variant, a card, or a field with a label lives here.

A composed component follows the shadcn tree. Callers nest the pieces, and each piece is its own Razor file in the component folder. `Card` is `CardHeader`, `CardTitle`, `CardDescription`, `CardAction`, `CardContent`, and `CardFooter`. A component with no pieces, such as `Button`, stays one file. Copy the folder into an app to own it and edit it. A public enum sits in a sibling file in the same folder.

The files nest base components such as `VStack`, `Entry`, and `Border`. They read the theme with Tailwind, for example `bg-[hsl(var(--primary))]` and `rounded-[var(--radius)]`.

An animated component injects `IAnime`. The host registers it once:

```csharp
builder.Services.AddBlazorAnime();
```

The composed sample does this in `samples/ReactorStack.High/Program.cs`. Blazor loads the package script. Each component has its own page. The button is on `/button`. The card is on `/card`.

`Button` takes `Variant` (`Default`, `Outline`, `Ghost`, `Destructive`, `Link`), `Size` (`Sm`, `Md`, `Lg`, `Icon`), `Text`, `OnClick`, `Loading`, and `IsEnabled`. `Sm`, `Md`, and `Lg` keep the base vertical inset and step the horizontal padding and the type. `Icon` uses equal padding from `--spacing-sm`. `Loading` disables the button and shows an `ActivityIndicator` with the label. A press scales the button to `0.98` and back over 150ms.

`Card` takes `Variant` (`Default`, `Outline`). The pieces are `CardHeader`, `CardTitle`, `CardDescription`, `CardAction`, `CardContent`, and `CardFooter`. `Default` fills with `--background`. `Outline` is transparent. The border and the radius stay on the theme. The card pads the block axis with `--spacing-lg` and leaves `--spacing-lg` between the pieces. The header, the content, and the footer pad the inline axis with `--spacing-lg`. The header separates the title and the description with `--spacing-sm`, and it places `CardAction` at the end of that pair. A footer that draws a top border adds `--spacing-lg` above its content. On first render the card fades in and moves `--spacing-sm` over 200ms.

```bash
dotnet run --project samples/ReactorStack.High
```
