using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class CssValueTests
{
    [Theory]
    [InlineData("4rem")]
    [InlineData("0px")]
    [InlineData("2.5rem")]
    [InlineData("10cqh")]
    [InlineData("var(--radius)")]
    [InlineData("var(--a)")]
    [InlineData("var(--a-b_1)")]
    public void Length_accepts_a_unit_or_a_variable(string value) =>
        Assert.True(CssValue.IsLength(value));

    [Theory]
    [InlineData("0")]
    [InlineData("")]
    [InlineData("4")]
    [InlineData("4px;evil")]
    [InlineData("var(--)")]
    [InlineData("var(--a b)")]
    [InlineData("4.")]
    [InlineData("4.0.1px")]
    [InlineData("-4px")]
    [InlineData("4REM")]
    public void Length_rejects_a_bare_number_or_a_broken_token(string value) =>
        Assert.False(CssValue.IsLength(value));

    [Fact]
    public void Color_trims_and_returns_null_when_unset()
    {
        Assert.Null(CssValue.Color(null, "color", "Color is not a CSS color."));
        Assert.Null(CssValue.Color("  ", "color", "Color is not a CSS color."));
        Assert.Equal("red", CssValue.Color(" red ", "color", "Color is not a CSS color."));
    }

    [Fact]
    public void Color_rejects_a_character_outside_a_css_color()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() =>
            CssValue.Color(" red; ", "ink", "Ink is not a CSS color."));
        Assert.Equal("ink", error.ParamName);
        Assert.Equal(" red; ", error.ActualValue);
        Assert.Contains("Ink is not a CSS color.", error.Message);
    }
}
