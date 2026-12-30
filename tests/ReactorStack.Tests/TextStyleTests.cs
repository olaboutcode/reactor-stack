using ReactorStack.Controls.Button;
using ReactorStack.Controls.DatePicker;
using ReactorStack.Controls.Editor;
using ReactorStack.Controls.Entry;
using ReactorStack.Controls.Label;
using ReactorStack.Controls.Picker;
using ReactorStack.Controls.RadioButton;
using ReactorStack.Controls.SearchBar;
using ReactorStack.Controls.TimePicker;
using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class TextStyleTests
{
    [Fact]
    public void Unset_writes_nothing()
    {
        Assert.Null(TextStyle.Paint(null, null, null, null, null, null, null, null));
        Assert.False(TextStyle.HasColor(null));
        Assert.False(TextStyle.HasColor("  "));
        Assert.True(TextStyle.HasColor(" #b45309 "));
    }

    [Fact]
    public void Frame_stays_in_front_of_the_type()
    {
        Assert.Equal(
            "opacity: 1;",
            TextStyle.Paint("opacity: 1;", "  ", "  ", null, null, null, null, "  "));
    }

    [Fact]
    public void Type_is_written_after_the_frame()
    {
        var style = TextStyle.Paint(
            "opacity: 1;",
            " #b45309 ",
            " \"Iowan Old Style\", Palatino ",
            20.5,
            FontAttributes.Bold | FontAttributes.Italic,
            2.5,
            TextTransform.Uppercase,
            " #0f766e ");

        Assert.Equal(
            "opacity: 1; color: #b45309; font-family: \"Iowan Old Style\", Palatino; font-size: 20.5px; font-weight: 700; font-style: italic; letter-spacing: 2.5px; text-transform: uppercase; --placeholder: #0f766e;",
            style);
    }

    [Theory]
    [InlineData(FontAttributes.None, "font-weight: normal; font-style: normal;")]
    [InlineData(FontAttributes.Bold, "font-weight: 700;")]
    [InlineData(FontAttributes.Italic, "font-style: italic;")]
    [InlineData(FontAttributes.Bold | FontAttributes.Italic, "font-weight: 700; font-style: italic;")]
    public void Font_attributes_set_weight_and_style(FontAttributes attributes, string expected) =>
        Assert.Equal(expected, TextStyle.Paint(null, null, null, null, attributes, null, null, null));

    [Fact]
    public void Unset_attributes_leave_the_weight_alone() =>
        Assert.Equal("color: #b45309;", TextStyle.Paint(null, "#b45309", null, null, null, null, null, null));

    [Theory]
    [InlineData(TextTransform.None, "text-transform: none;")]
    [InlineData(TextTransform.Lowercase, "text-transform: lowercase;")]
    [InlineData(TextTransform.Uppercase, "text-transform: uppercase;")]
    public void Text_transform_sets_the_case(TextTransform transform, string expected) =>
        Assert.Equal(expected, TextStyle.Paint(null, null, null, null, null, null, transform, null));

    [Theory]
    [InlineData(0, "font-size: 0px;")]
    [InlineData(12, "font-size: 12px;")]
    [InlineData(12.5, "font-size: 12.5px;")]
    public void Font_size_is_pixels(double size, string expected) =>
        Assert.Equal(expected, TextStyle.Paint(null, null, null, size, null, null, null, null));

    [Theory]
    [InlineData(0, "letter-spacing: 0px;")]
    [InlineData(-2, "letter-spacing: -2px;")]
    public void Character_spacing_is_pixels(double spacing, string expected) =>
        Assert.Equal(expected, TextStyle.Paint(null, null, null, null, null, spacing, null, null));

    [Theory]
    [InlineData("red;")]
    [InlineData("red!important")]
    public void Text_color_must_be_a_css_color(string color) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextStyle.Paint(null, color, null, null, null, null, null, null));

    [Theory]
    [InlineData("red;")]
    [InlineData("red!important")]
    public void Placeholder_color_must_be_a_css_color(string color) =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TextStyle.Paint(null, "#b45309", null, null, null, null, null, color));

    [Theory]
    [InlineData("a;b")]
    [InlineData("a{b")]
    [InlineData("a}b")]
    public void Font_family_rejects_a_semicolon_or_a_brace(string family) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextStyle.Paint(null, null, family, null, null, null, null, null));

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Font_size_must_be_a_number_of_pixels(double size) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextStyle.Paint(null, null, null, size, null, null, null, null));

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.NegativeInfinity)]
    public void Character_spacing_must_be_finite(double spacing) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextStyle.Paint(null, null, null, null, null, spacing, null, null));

    [Fact]
    public void Unknown_attributes_and_transform_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TextStyle.Paint(null, null, null, null, (FontAttributes)4, null, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TextStyle.Paint(null, null, null, null, null, null, (TextTransform)9, null));
    }

    [Fact]
    public void Heading_keeps_its_weight_when_the_size_is_set()
    {
        var classes = LabelClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, 1, null, true, false);

        Assert.Contains(" font-semibold ", $" {classes} ");
        Assert.Contains(" tracking-tight ", $" {classes} ");
        Assert.DoesNotContain(" text-3xl ", $" {classes} ");
        Assert.Contains(" text-[hsl(var(--foreground))] ", $" {classes} ");
    }

    [Fact]
    public void Label_color_replaces_the_foreground_class()
    {
        var classes = LabelClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, null, true, true);

        Assert.DoesNotContain(" text-base ", $" {classes} ");
        Assert.DoesNotContain("text-[hsl(var(--foreground))]", classes);
    }

    [Fact]
    public void Button_color_replaces_the_foreground_and_keeps_the_fill()
    {
        var classes = ButtonClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, true, true);

        Assert.Contains(" bg-[hsl(var(--primary))] ", $" {classes} ");
        Assert.Contains(" font-medium ", $" {classes} ");
        Assert.DoesNotContain(" text-sm ", $" {classes} ");
        Assert.DoesNotContain("primary-foreground", classes);
    }

    [Fact]
    public void Entry_placeholder_uses_the_custom_property()
    {
        var classes = EntryClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, true, true, true);

        Assert.Contains($" {TextStyle.PlaceholderClass} ", $" {classes} ");
        Assert.DoesNotContain(" text-sm ", $" {classes} ");
        Assert.DoesNotContain("muted-foreground", classes);
        Assert.DoesNotContain("text-[hsl(var(--foreground))]", classes);
    }

    [Fact]
    public void Search_bar_and_editor_follow_the_entry()
    {
        var search = SearchBarClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, false, false, true);
        var editor = EditorClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, EditorAutoSize.Disabled, null, false, true, false);

        Assert.Contains(TextStyle.PlaceholderClass, search);
        Assert.Contains(" text-sm ", $" {search} ");
        Assert.Contains(TextStyle.MutedPlaceholderClass, editor);
        Assert.DoesNotContain("text-[hsl(var(--foreground))]", editor);
        Assert.Contains(" text-sm ", $" {editor} ");
    }

    [Fact]
    public void Radio_and_time_drop_size_and_color_when_set()
    {
        var radio = RadioButtonClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, true, null, true, true);
        var time = TimePickerClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, true, true);

        Assert.DoesNotContain(" text-sm ", $" {radio} ");
        Assert.DoesNotContain("text-[hsl(var(--foreground))]", radio);
        Assert.DoesNotContain(" text-sm ", $" {time} ");
        Assert.DoesNotContain("text-[hsl(var(--foreground))]", time);
    }

    [Fact]
    public void Picker_and_date_picker_keep_the_prompt_muted()
    {
        Assert.Contains(" text-sm ", $" {PickerClasses.Trigger()} ");
        Assert.DoesNotContain(" text-sm ", $" {PickerClasses.Trigger(true)} ");
        Assert.Contains("text-[hsl(var(--muted-foreground))]", PickerClasses.Ink(true, true));
        Assert.DoesNotContain("foreground", PickerClasses.Ink(false, true));
        Assert.Contains("text-[hsl(var(--foreground))]", PickerClasses.Ink(false));

        Assert.Contains(" text-sm ", $" {DatePickerClasses.Trigger()} ");
        Assert.DoesNotContain(" text-sm ", $" {DatePickerClasses.Trigger(true)} ");
        Assert.Contains("text-[hsl(var(--muted-foreground))]", DatePickerClasses.Ink(true, true));
        Assert.DoesNotContain("foreground", DatePickerClasses.Ink(false, true));
        Assert.Contains("text-[hsl(var(--foreground))]", DatePickerClasses.Ink(false));
    }
}
