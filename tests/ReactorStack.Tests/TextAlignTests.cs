using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class TextAlignTests
{
    [Fact]
    public void Unset_writes_nothing()
    {
        Assert.Null(TextAlign.Block(null, null));
        Assert.Null(TextAlign.Field(null, null, "4rem"));
        Assert.Null(TextAlign.Horizontal(null));
        Assert.Null(TextAlign.Vertical(null));
    }

    [Theory]
    [InlineData(TextAlignment.Start, "text-align: start;")]
    [InlineData(TextAlignment.Center, "text-align: center;")]
    [InlineData(TextAlignment.End, "text-align: end;")]
    public void Horizontal_alignment_sets_text_align(TextAlignment alignment, string expected) =>
        Assert.Equal(expected, TextAlign.Block(alignment, null));

    [Theory]
    [InlineData(TextAlignment.Start, "align-content: start;")]
    [InlineData(TextAlignment.Center, "align-content: center;")]
    [InlineData(TextAlignment.End, "align-content: end;")]
    public void Vertical_alignment_of_a_block_sets_align_content(TextAlignment alignment, string expected) =>
        Assert.Equal(expected, TextAlign.Block(null, alignment));

    [Fact]
    public void Both_axes_share_one_style() =>
        Assert.Equal(
            "text-align: center; align-content: end;",
            TextAlign.Block(TextAlignment.Center, TextAlignment.End));

    [Fact]
    public void Block_alignment_rejects_an_unknown_value()
    {
        var horizontal = Assert.Throws<ArgumentOutOfRangeException>(() => TextAlign.Block((TextAlignment)9, null));
        var vertical = Assert.Throws<ArgumentOutOfRangeException>(() => TextAlign.Block(null, (TextAlignment)9));

        Assert.Equal("alignment", horizontal.ParamName);
        Assert.Equal("alignment", vertical.ParamName);
    }

    [Fact]
    public void A_single_line_field_pins_the_line_inside_its_height()
    {
        Assert.Equal(
            "--text-height: 4rem; padding-bottom: calc(var(--text-height) - var(--spacing-sm) - 1lh - 2px);",
            TextAlign.Field(null, TextAlignment.Start, " 4rem "));
        Assert.Equal(
            "--text-height: 4rem; padding-top: calc(var(--text-height) - var(--spacing-sm) - 1lh - 2px);",
            TextAlign.Field(null, TextAlignment.End, "4rem"));
        Assert.Equal(
            "text-align: center; --text-height: 5rem; padding-top: calc((var(--text-height) - 1lh - 2px) / 2); padding-bottom: calc((var(--text-height) - 1lh - 2px) / 2);",
            TextAlign.Field(TextAlignment.Center, TextAlignment.Center, "5rem"));
    }

    [Fact]
    public void A_single_line_field_without_a_height_drops_the_height_variable() =>
        Assert.Equal(
            "padding-bottom: calc(var(--text-height) - var(--spacing-sm) - 1lh - 2px);",
            TextAlign.Field(null, TextAlignment.Start, "  "));

    [Fact]
    public void Field_alignment_rejects_an_unknown_value()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => TextAlign.Field(null, (TextAlignment)9, null));

        Assert.Equal("vertical", error.ParamName);
    }

    [Theory]
    [InlineData(TextAlignment.Start, "align-self: start;")]
    [InlineData(TextAlignment.Center, "align-self: center;")]
    [InlineData(TextAlignment.End, "align-self: end;")]
    public void Closed_picker_text_aligns_itself(TextAlignment alignment, string expected) =>
        Assert.Equal(expected, TextAlign.Vertical(alignment));
}
