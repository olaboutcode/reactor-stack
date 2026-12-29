using ReactorStack.Controls.ProgressBar;
using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class ProgressBarTests
{
    [Fact]
    public void Role_is_a_progressbar() => Assert.Equal("progressbar", ProgressBarClasses.Role);

    [Fact]
    public void Name_is_progress() => Assert.Equal("Progress", ProgressBarClasses.Label);

    [Fact]
    public void Range_is_zero_to_one()
    {
        Assert.Equal("0", ProgressBarClasses.Minimum);
        Assert.Equal("1", ProgressBarClasses.Maximum);
    }

    [Fact]
    public void Meter_reads_the_theme_primary() =>
        Assert.Contains("bg-[hsl(var(--primary))]", ProgressBarClasses.Meter);

    [Fact]
    public void Default_fills_the_muted_track()
    {
        var classes = ProgressBarClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch block h-2 min-w-0 w-full max-w-full overflow-hidden rounded-[var(--radius)] bg-[hsl(var(--muted))]",
            classes);
    }

    [Fact]
    public void Alignment_uses_a_fixed_width_and_keeps_the_extra_class()
    {
        var classes = ProgressBarClasses.Build(LayoutOptions.Center, LayoutOptions.End, " ring ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-48 ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith(" ring", classes);
    }

    [Theory]
    [InlineData(0, "0", "width: 0%;")]
    [InlineData(0.25, "0.25", "width: 25%;")]
    [InlineData(0.5, "0.5", "width: 50%;")]
    [InlineData(1, "1", "width: 100%;")]
    public void Progress_sets_the_value_and_the_fill(double progress, string now, string portion)
    {
        Assert.Equal(now, ProgressBarClasses.Now(progress));
        Assert.Equal(portion, ProgressBarClasses.Portion(progress));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Progress_outside_the_fraction_is_rejected(double progress)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => ProgressBarClasses.Now(progress));

        Assert.Equal("progress", error.ParamName);
    }
}
