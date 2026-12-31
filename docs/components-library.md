# Higher-level components

`ReactorStack.Components` holds components composed from the base library. The base stays variant-free. A button variant, a card, or a field with a label lives here.

Each component is one Razor file: the markup, the parameters, the variant classes, and any animation. Copy that file into an app to own it and edit it. A public enum sits in a sibling file in the same folder.

The file nests base components such as `VStack`, `Entry`, and `Border`. It reads the theme with Tailwind, for example `bg-[hsl(var(--primary))]` and `rounded-[var(--radius)]`.

An animated component injects `IAnime`. The host registers it once:

```csharp
builder.Services.AddBlazorAnime();
```

The composed sample does this in `samples/ReactorStack.High/Program.cs`. Blazor loads the package script. The composed button is on `/components`.

`Button` takes `Variant` (`Default`, `Outline`, `Ghost`, `Destructive`, `Link`), `Size` (`Sm`, `Md`, `Lg`, `Icon`), `Text`, `OnClick`, `Loading`, and `IsEnabled`. `Sm`, `Md`, and `Lg` keep the base vertical inset and step the horizontal padding and the type. `Icon` uses equal padding from `--spacing-sm`. `Loading` disables the button and shows an `ActivityIndicator` with the label. A press scales the button to `0.98` and back over 150ms.

```bash
dotnet run --project samples/ReactorStack.High
```
