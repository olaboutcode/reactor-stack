namespace ReactorStack.Theme;

/// <summary>
/// CSS lengths for corner radii. ThemeProvider writes Md to --radius.
/// </summary>
public sealed record RadiusPalette
{
    public required string Sm { get; init; }

    public required string Md { get; init; }

    public required string Lg { get; init; }

    public required string Full { get; init; }
}
