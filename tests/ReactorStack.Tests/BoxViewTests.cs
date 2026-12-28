using ReactorStack.Controls.BoxView;

namespace ReactorStack.Tests;

public sealed class BoxViewTests
{
    [Fact]
    public void Default_is_a_primary_square_that_fills_its_parent()
    {
        var classes = BoxClasses.Build(
            BoxAlignment.Fill,
            BoxAlignment.Fill,
            BoxColor.Primary,
            BoxRadius.None,
            null,
            null,
            null);

        Assert.Equal(
            "justify-self-stretch self-stretch flex items-center justify-center bg-[hsl(var(--primary))] text-[hsl(var(--primary-foreground))] text-sm font-medium",
            classes);
        Assert.Null(BoxClasses.Style(BoxAlignment.Fill, BoxAlignment.Fill, null, null));
    }

    [Fact]
    public void Start_and_center_use_the_maui_default_size_when_no_request_is_set()
    {
        Assert.Equal(
            "width: 40px; height: 40px;",
            BoxClasses.Style(BoxAlignment.Start, BoxAlignment.Center, null, null));
    }

    [Fact]
    public void Explicit_size_wins_and_fill_centers_that_size()
    {
        var classes = BoxClasses.Build(
            BoxAlignment.Fill,
            BoxAlignment.End,
            BoxColor.Muted,
            BoxRadius.Md,
            " 4rem ",
            " 2.5rem ",
            null);

        Assert.Contains("justify-self-center", classes);
        Assert.Contains("self-end", classes);
        Assert.Contains("bg-[hsl(var(--muted))]", classes);
        Assert.Contains("rounded-[var(--radius)]", classes);
        Assert.Equal("width: 4rem; height: 2.5rem;", BoxClasses.Style(BoxAlignment.Fill, BoxAlignment.End, " 4rem ", " 2.5rem "));
    }

    [Theory]
    [InlineData(BoxColor.Foreground, "bg-[hsl(var(--foreground))] text-[hsl(var(--background))]")]
    [InlineData(BoxColor.Muted, "bg-[hsl(var(--muted))] text-[hsl(var(--foreground))]")]
    public void Color_reads_the_theme(BoxColor color, string expected)
    {
        var classes = BoxClasses.Build(BoxAlignment.Fill, BoxAlignment.Fill, color, BoxRadius.None, null, null, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(BoxRadius.Sm, "rounded-[var(--radius-sm)]")]
    [InlineData(BoxRadius.Lg, "rounded-[var(--radius-lg)]")]
    [InlineData(BoxRadius.Full, "rounded-[var(--radius-full)]")]
    public void Radius_reads_the_theme(BoxRadius radius, string expected)
    {
        var classes = BoxClasses.Build(BoxAlignment.Fill, BoxAlignment.Fill, BoxColor.Primary, radius, null, null, null);

        Assert.Contains(expected, classes);
    }

    [Fact]
    public void Unknown_values_throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BoxClasses.Build((BoxAlignment)99, BoxAlignment.Fill, BoxColor.Primary, BoxRadius.None, null, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BoxClasses.Build(BoxAlignment.Fill, BoxAlignment.Fill, (BoxColor)99, BoxRadius.None, null, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BoxClasses.Build(BoxAlignment.Fill, BoxAlignment.Fill, BoxColor.Primary, (BoxRadius)99, null, null, null));
    }

    [Fact]
    public void Radius_replaces_the_theme_corner()
    {
        var classes = BoxClasses.Build(
            BoxAlignment.Fill,
            BoxAlignment.Fill,
            BoxColor.Primary,
            BoxRadius.Md,
            null,
            null,
            null,
            null,
            "16");

        Assert.Contains("rounded-[16px]", classes);
        Assert.DoesNotContain("rounded-[var(--radius)]", classes);
    }

    [Fact]
    public void Four_lengths_follow_maui_corner_order()
    {
        var classes = BoxClasses.Build(
            BoxAlignment.Fill,
            BoxAlignment.Fill,
            BoxColor.Primary,
            BoxRadius.None,
            null,
            null,
            null,
            null,
            "60, 20, 20, 60");

        Assert.Contains(
            "rounded-tl-[60px] rounded-tr-[20px] rounded-bl-[20px] rounded-br-[60px]",
            classes);
    }

    [Fact]
    public void Spaced_lengths_match_commas()
    {
        var commas = BoxClasses.Build(
            BoxAlignment.Fill,
            BoxAlignment.Fill,
            BoxColor.Primary,
            BoxRadius.None,
            null,
            null,
            null,
            null,
            "60,20,20,60");
        var spaces = BoxClasses.Build(
            BoxAlignment.Fill,
            BoxAlignment.Fill,
            BoxColor.Primary,
            BoxRadius.None,
            null,
            null,
            null,
            null,
            "60 20 20 60");

        Assert.Equal(commas, spaces);
    }

    [Theory]
    [InlineData("0.5rem", "rounded-[0.5rem]")]
    [InlineData("var(--radius-lg)", "rounded-[var(--radius-lg)]")]
    public void Radius_keeps_a_css_length(string radius, string expected)
    {
        var classes = BoxClasses.Build(
            BoxAlignment.Fill,
            BoxAlignment.Fill,
            BoxColor.Primary,
            BoxRadius.None,
            null,
            null,
            null,
            null,
            radius);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData("10,20")]
    [InlineData("-4")]
    [InlineData("nope")]
    [InlineData("60,,20,0")]
    public void Invalid_radius_throws(string radius)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BoxClasses.Build(
                BoxAlignment.Fill,
                BoxAlignment.Fill,
                BoxColor.Primary,
                BoxRadius.None,
                null,
                null,
                null,
                null,
                radius));
    }

    [Fact]
    public void Fill_replaces_the_theme_color()
    {
        var classes = BoxClasses.Build(
            BoxAlignment.Fill,
            BoxAlignment.Fill,
            BoxColor.Primary,
            BoxRadius.None,
            "4rem",
            "2.5rem",
            null,
            " linear-gradient(90deg, #6d28d9, #dc2626) ");

        Assert.DoesNotContain("bg-[hsl(var(--primary))]", classes);
        Assert.Equal(
            "width: 4rem; height: 2.5rem; background: linear-gradient(90deg, #6d28d9, #dc2626);",
            BoxClasses.Style(
                BoxAlignment.Fill,
                BoxAlignment.Fill,
                "4rem",
                "2.5rem",
                " linear-gradient(90deg, #6d28d9, #dc2626) "));
    }

    [Fact]
    public void Unsafe_fill_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BoxClasses.Build(
                BoxAlignment.Fill,
                BoxAlignment.Fill,
                BoxColor.Primary,
                BoxRadius.None,
                null,
                null,
                null,
                "red; color: blue"));
    }
}
