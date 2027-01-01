# Theming

`AppTheme` holds the palette, the spacing scale, and the radii. `ThemeProvider` copies that theme onto `:root`. Components and app markup read the variables. They do not take a theme object of their own.

```razor
@using ReactorStack.Theme

<ThemeProvider Theme="AppTheme.Default">
    @Body
</ThemeProvider>
```

`Theme` defaults to `AppTheme.Default`.

## What AppTheme contains

`AppTheme` is a record with three required parts.

`ColorPalette` stores HSL channel strings without the `hsl()` wrapper. Each field is a string such as `221 83% 53%`.

| Property | Variable |
| --- | --- |
| `Primary` | `--primary` |
| `PrimaryForeground` | `--primary-foreground` |
| `Background` | `--background` |
| `Foreground` | `--foreground` |
| `Muted` | `--muted` |
| `MutedForeground` | `--muted-foreground` |
| `Border` | `--border` |
| `Destructive` | `--destructive` |
| `DestructiveForeground` | `--destructive-foreground` |

`SpacingScale` stores CSS lengths.

| Property | Variable | Default |
| --- | --- | --- |
| `Xs` | `--spacing-xs` | `0.25rem` |
| `Sm` | `--spacing-sm` | `0.5rem` |
| `Md` | `--spacing-md` | `1rem` |
| `Lg` | `--spacing-lg` | `1.5rem` |
| `Xl` | `--spacing-xl` | `2rem` |

`RadiusScale` stores CSS lengths. The medium radius is the unsuffixed variable.

| Property | Variable | Default |
| --- | --- | --- |
| `Sm` | `--radius-sm` | `0.25rem` |
| `Md` | `--radius` | `0.5rem` |
| `Lg` | `--radius-lg` | `0.75rem` |
| `Full` | `--radius-full` | `9999px` |

## Default theme

`AppTheme.Default` is a light theme. Primary is blue. Surfaces are neutral.

| Token | Value |
| --- | --- |
| Primary | `221 83% 53%` |
| Primary foreground | `210 40% 98%` |
| Background | `0 0% 100%` |
| Foreground | `222 47% 11%` |
| Muted | `210 40% 96%` |
| Muted foreground | `215 16% 47%` |
| Border | `214 32% 91%` |
| Destructive | `0 84% 60%` |
| Destructive foreground | `210 40% 98%` |

Spacing and radius defaults are the tables above.

## A custom theme

`AppTheme`, `ColorPalette`, `SpacingScale`, and `RadiusScale` are records, so `with` copies the default and replaces one channel.

```razor
<ThemeProvider Theme="Forest">
    <VStack Spacing="LayoutSpacing.Md" Padding="LayoutSpacing.Lg">
        <Label Heading="1" Text="Forest" />
        <Button Text="Save" OnClicked="Save" />
    </VStack>
</ThemeProvider>

@code {
    private static readonly AppTheme Forest = AppTheme.Default with
    {
        Colors = AppTheme.Default.Colors with
        {
            Primary = "142 72% 29%",
            PrimaryForeground = "0 0% 100%",
        },
    };

    private void Save()
    {
    }
}
```

Replace `Spacing` or `Radius` the same way. Every color, spacing, and radius field is required on a theme built from scratch.

## How a component reads a variable

A color wraps the channel:

```html
bg-[hsl(var(--primary))]
text-[hsl(var(--primary-foreground))]
border-[hsl(var(--border))]
```

A length is used as written:

```html
gap-[var(--spacing-md)]
p-[var(--spacing-lg)]
rounded-[var(--radius)]
```

`VStack.Spacing`, `HStack.Spacing`, `Grid` gaps, `Padding`, and `Margin` map the enum steps onto `--spacing-*`. `BoxView.CornerRadius` maps onto the radius variables. A button with no `CornerRadius` uses `--radius`.

The shipping controls paint themselves with `--primary`, `--primary-foreground`, `--background`, `--foreground`, `--muted`, `--muted-foreground`, and `--border`. `ThemeProvider` also writes `--destructive` and `--destructive-foreground`. The button sample shows the foreground on a destructive fill. The sample error page reads `--destructive`. Pass a CSS color to a parameter such as `TextColor` or `BackgroundColor` when a single control should leave the theme.
