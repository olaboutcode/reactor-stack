using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class ClassListTests
{
    [Theory]
    [InlineData(LayoutAlignment.Start, "justify-self-start", "self-start")]
    [InlineData(LayoutAlignment.Center, "justify-self-center", "self-center")]
    [InlineData(LayoutAlignment.End, "justify-self-end", "self-end")]
    [InlineData(LayoutAlignment.Fill, "justify-self-stretch", "self-stretch")]
    public void Align_maps_each_layout_alignment(LayoutAlignment alignment, string horizontal, string vertical)
    {
        var options = new LayoutOptions(alignment, false);

        Assert.Equal(horizontal, ClassList.Align("justify-self", options));
        Assert.Equal(vertical, ClassList.Align("self", options));
    }

    [Fact]
    public void Gap_none_adds_no_class()
    {
        Assert.Null(ClassList.Gap(SpacingScale.None));
        Assert.Null(ClassList.Gap("x", SpacingScale.None));
    }

    [Fact]
    public void Gap_reads_the_theme_step()
    {
        Assert.Equal("gap-[var(--spacing-md)]", ClassList.Gap(SpacingScale.Md));
        Assert.Equal("gap-x-[var(--spacing-lg)]", ClassList.Gap("x", SpacingScale.Lg));
        Assert.Equal("gap-y-[var(--spacing-xs)]", ClassList.Gap("y", SpacingScale.Xs));
    }

    [Fact]
    public void Gap_rejects_a_step_outside_the_scale()
    {
        var gap = Assert.Throws<ArgumentOutOfRangeException>(() => ClassList.Gap((SpacingScale)99));
        var axis = Assert.Throws<ArgumentOutOfRangeException>(() => ClassList.Gap("x", (SpacingScale)99));

        Assert.Equal("spacing", gap.ParamName);
        Assert.Equal("spacing", axis.ParamName);
    }

    [Fact]
    public void Pad_none_adds_no_class() => Assert.Null(ClassList.Pad(SpacingScale.None));

    [Theory]
    [InlineData(SpacingScale.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Sm, "p-[var(--spacing-sm)]")]
    [InlineData(SpacingScale.Md, "p-[var(--spacing-md)]")]
    [InlineData(SpacingScale.Lg, "p-[var(--spacing-lg)]")]
    [InlineData(SpacingScale.Xl, "p-[var(--spacing-xl)]")]
    public void Pad_reads_the_theme_step(SpacingScale padding, string expected) =>
        Assert.Equal(expected, ClassList.Pad(padding));

    [Fact]
    public void Pad_rejects_a_step_outside_the_scale()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => ClassList.Pad((SpacingScale)99));

        Assert.Equal("padding", error.ParamName);
    }

    [Fact]
    public void Pad_horizontal_sets_the_left_and_right_sides() =>
        Assert.Equal("px-[var(--spacing-lg)]", ClassList.Pad(Thickness.Horizontal(SpacingScale.Lg)));

    [Fact]
    public void Pad_vertical_sets_the_top_and_bottom_sides() =>
        Assert.Equal("py-[var(--spacing-md)]", ClassList.Pad(Thickness.Vertical(SpacingScale.Md)));

    [Fact]
    public void Pad_one_side_sets_that_side() =>
        Assert.Equal("pr-[var(--spacing-sm)]", ClassList.Pad(Thickness.Only(right: SpacingScale.Sm)));

    [Fact]
    public void Pad_two_steps_set_horizontal_then_vertical()
    {
        Assert.Equal(
            "px-[var(--spacing-lg)] py-[var(--spacing-sm)]",
            ClassList.Pad(Thickness.From(SpacingScale.Lg, SpacingScale.Sm)));
    }

    [Fact]
    public void Pad_matching_axes_use_one_class() =>
        Assert.Equal("p-[var(--spacing-lg)]", ClassList.Pad(Thickness.From(SpacingScale.Lg, SpacingScale.Lg)));

    [Fact]
    public void Pad_distinct_sides_set_each_side()
    {
        Assert.Equal(
            "pl-[var(--spacing-xs)] pt-[var(--spacing-sm)] pb-[var(--spacing-lg)]",
            ClassList.Pad(Thickness.Only(left: SpacingScale.Xs, top: SpacingScale.Sm, bottom: SpacingScale.Lg)));
    }

    [Fact]
    public void Pad_rejects_a_side_outside_the_scale()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() =>
            ClassList.Pad(Thickness.Only(right: (SpacingScale)99)));

        Assert.Equal("padding", error.ParamName);
    }

    [Fact]
    public void Join_skips_blank_parts_and_writes_class_last() =>
        Assert.Equal("keep   a b", ClassList.Join("  b  ", "keep  ", null, "", "   ", "a"));

    [Fact]
    public void Join_is_empty_when_every_part_is_blank() =>
        Assert.Equal(string.Empty, ClassList.Join("   ", null, ""));
}
