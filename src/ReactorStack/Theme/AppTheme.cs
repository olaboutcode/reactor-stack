namespace ReactorStack.Theme;

/// <summary>
/// Colors, spacing, and radii for a ReactorStack app. ThemeProvider copies the values onto its element.
/// </summary>
public sealed record AppTheme
{
    public required ColorPalette Colors { get; init; }

    public required SpacingPalette Spacing { get; init; }

    public required RadiusPalette Radius { get; init; }

    /// <summary>
    /// Light theme. Primary is blue. Surfaces are neutral.
    /// </summary>
    public static AppTheme Default { get; } = new()
    {
        Colors = new ColorPalette
        {
            Primary = "221 83% 53%",
            PrimaryForeground = "210 40% 98%",
            Background = "0 0% 100%",
            Foreground = "222 47% 11%",
            Muted = "210 40% 96%",
            MutedForeground = "215 16% 47%",
            Border = "214 32% 91%",
            Destructive = "0 84% 60%",
            DestructiveForeground = "210 40% 98%",
        },
        Spacing = new SpacingPalette
        {
            Xs = "0.25rem",
            Sm = "0.5rem",
            Md = "1rem",
            Lg = "1.5rem",
            Xl = "2rem",
        },
        Radius = new RadiusPalette
        {
            Sm = "0.25rem",
            Md = "0.5rem",
            Lg = "0.75rem",
            Full = "9999px",
        },
    };
}
