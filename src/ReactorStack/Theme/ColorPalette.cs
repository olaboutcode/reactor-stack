namespace ReactorStack.Theme;

/// <summary>
/// HSL channel strings without the hsl() wrapper, for example 221 83% 53%.
/// ThemeProvider writes each value to a CSS custom property.
/// </summary>
public sealed record ColorPalette
{
    public required string Primary { get; init; }

    public required string PrimaryForeground { get; init; }

    public required string Background { get; init; }

    public required string Foreground { get; init; }

    public required string Muted { get; init; }

    public required string MutedForeground { get; init; }

    public required string Border { get; init; }

    public required string Destructive { get; init; }

    public required string DestructiveForeground { get; init; }
}
