# Higher-level components

`ReactorStack.Components` holds components composed from the base library. The base stays variant-free. A button variant, a card, or a field with a label lives here.

Each component is one Razor file: the markup, the parameters, the variant classes, and any animation. Copy that file into an app to own it and edit it. A public enum sits in a sibling file in the same folder.

The file nests base components such as `VStack`, `Entry`, and `Border`. It reads the theme with Tailwind, for example `bg-[hsl(var(--primary))]` and `rounded-[var(--radius)]`.

An animated component injects `IAnime`. The host registers it once:

```csharp
builder.Services.AddBlazorAnime();
```

The composed sample does this in `samples/ReactorStack.High/Program.cs`. Blazor loads the package script.

```bash
dotnet run --project samples/ReactorStack.High
```
