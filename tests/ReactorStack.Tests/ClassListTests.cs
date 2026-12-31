using ReactorStack.Layout.Grid;
using ReactorStack.Primitives;

using HStackSpacing = ReactorStack.Layout.HStack.StackSpacing;
using VStackSpacing = ReactorStack.Layout.VStack.StackSpacing;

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
        Assert.Null(ClassList.Gap(VStackSpacing.None));
        Assert.Null(ClassList.Gap(HStackSpacing.None));
        Assert.Null(ClassList.Gap("x", GridSpacing.None));
    }

    [Fact]
    public void Gap_reads_the_theme_step()
    {
        Assert.Equal("gap-[var(--spacing-md)]", ClassList.Gap(VStackSpacing.Md));
        Assert.Equal("gap-[var(--spacing-sm)]", ClassList.Gap(HStackSpacing.Sm));
        Assert.Equal("gap-x-[var(--spacing-lg)]", ClassList.Gap("x", GridSpacing.Lg));
        Assert.Equal("gap-y-[var(--spacing-xs)]", ClassList.Gap("y", GridSpacing.Xs));
    }

    [Fact]
    public void Gap_rejects_a_step_outside_the_scale()
    {
        var vertical = Assert.Throws<ArgumentOutOfRangeException>(() => ClassList.Gap((VStackSpacing)99));
        var horizontal = Assert.Throws<ArgumentOutOfRangeException>(() => ClassList.Gap((HStackSpacing)99));
        var grid = Assert.Throws<ArgumentOutOfRangeException>(() => ClassList.Gap("x", (GridSpacing)99));

        Assert.Equal("spacing", vertical.ParamName);
        Assert.Equal("spacing", horizontal.ParamName);
        Assert.Equal("spacing", grid.ParamName);
    }

    [Fact]
    public void Pad_none_adds_no_class() => Assert.Null(ClassList.Pad(LayoutSpacing.None));

    [Theory]
    [InlineData(LayoutSpacing.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(LayoutSpacing.Sm, "p-[var(--spacing-sm)]")]
    [InlineData(LayoutSpacing.Md, "p-[var(--spacing-md)]")]
    [InlineData(LayoutSpacing.Lg, "p-[var(--spacing-lg)]")]
    [InlineData(LayoutSpacing.Xl, "p-[var(--spacing-xl)]")]
    public void Pad_reads_the_theme_step(LayoutSpacing padding, string expected) =>
        Assert.Equal(expected, ClassList.Pad(padding));

    [Fact]
    public void Pad_rejects_a_step_outside_the_scale()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => ClassList.Pad((LayoutSpacing)99));

        Assert.Equal("padding", error.ParamName);
    }

    [Fact]
    public void Join_skips_blank_parts_and_writes_class_last() =>
        Assert.Equal("keep   a b", ClassList.Join("  b  ", "keep  ", null, "", "   ", "a"));

    [Fact]
    public void Join_is_empty_when_every_part_is_blank() =>
        Assert.Equal(string.Empty, ClassList.Join("   ", null, ""));
}
