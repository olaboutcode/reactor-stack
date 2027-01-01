using ReactorStack.Theme;

namespace ReactorStack.High;

/// <summary>
/// Theme the High sample shows. The layout writes <see cref="Current"/> through one ThemeProvider.
/// </summary>
public sealed class HighTheme
{
    /// <summary>
    /// Theme on the app. The home page replaces it.
    /// </summary>
    public AppTheme Current { get; private set; } = AppTheme.Default;

    /// <summary>
    /// Raised after <see cref="Current"/> changes.
    /// </summary>
    public event EventHandler? Changed;

    /// <summary>
    /// Green primary. Spacing and radius stay on the default.
    /// </summary>
    public static AppTheme Forest { get; } = AppTheme.Default with
    {
        Colors = AppTheme.Default.Colors with
        {
            Primary = "142 72% 29%",
            PrimaryForeground = "0 0% 100%",
        },
    };

    /// <summary>
    /// Wider small and medium steps. Color and radius stay on the default.
    /// </summary>
    public static AppTheme Roomy { get; } = AppTheme.Default with
    {
        Spacing = AppTheme.Default.Spacing with
        {
            Sm = "1rem",
            Md = "2rem",
        },
    };

    /// <summary>
    /// Larger medium corner. Color and spacing stay on the default.
    /// </summary>
    public static AppTheme Round { get; } = AppTheme.Default with
    {
        Radius = AppTheme.Default.Radius with
        {
            Md = "1.5rem",
        },
    };

    /// <summary>
    /// Shows <paramref name="theme"/> on the app.
    /// </summary>
    public void Use(AppTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        if (Current == theme)
        {
            return;
        }

        Current = theme;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
