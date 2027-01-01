namespace ReactorStack.Theme;

/// <summary>
/// CSS lengths for the spacing steps. ThemeProvider writes them as --spacing-xs through --spacing-xl.
/// </summary>
public sealed record SpacingPalette
{
    public required string Xs { get; init; }

    public required string Sm { get; init; }

    public required string Md { get; init; }

    public required string Lg { get; init; }

    public required string Xl { get; init; }
}
