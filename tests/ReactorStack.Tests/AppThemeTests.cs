using System.Reflection;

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

    [Fact]
    public void Spacing_scale_and_palette_name_the_same_steps() =>
        SameSteps<SpacingScale>(AppTheme.Default.Spacing, nameof(SpacingScale.None));

    [Fact]
    public void Radius_scale_and_palette_name_the_same_steps() =>
        SameSteps<RadiusScale>(AppTheme.Default.Radius, nameof(RadiusScale.None));

    private static void SameSteps<TScale>(object palette, string excluded)
        where TScale : struct, Enum
    {
        var scale = Enum.GetNames<TScale>()
            .Where(name => !string.Equals(name, excluded, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToArray();
        var properties = palette.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .OrderBy(property => property.Name, StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(scale, properties.Select(property => property.Name).ToArray());
        foreach (var property in properties)
        {
            var length = property.GetValue(palette) as string;
            Assert.False(string.IsNullOrWhiteSpace(length), $"{palette.GetType().Name}.{property.Name} has no length.");
        }
    }
}
