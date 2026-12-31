using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class AppThemeTests
{
    [Fact]
    public void Default_exposes_hsl_channels_spacing_and_radius()
    {
        var theme = AppTheme.Default;

        Assert.Equal("221 83% 53%", theme.Colors.Primary);
        Assert.Equal("210 40% 98%", theme.Colors.DestructiveForeground);
        Assert.Equal("0 0% 100%", theme.Colors.Background);
        Assert.Equal("222 47% 11%", theme.Colors.Foreground);
        Assert.Equal("1rem", theme.Spacing.Md);
        Assert.Equal("0.5rem", theme.Radius.Md);
    }
}
