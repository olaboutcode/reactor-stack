using ReactorStack.Primitives;
using ReactorStack.Controls.Editor;

namespace ReactorStack.Tests;

public sealed class EditorTests
{
    [Fact]
    public void Default_keeps_a_fixed_height()
    {
        var classes = EditorClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, EditorAutoSize.Disabled, null);

        Assert.Contains("min-h-24", classes);
        Assert.Contains("resize-y", classes);
        Assert.Contains("overflow-auto", classes);
        Assert.DoesNotContain("min-h-10", classes);
        Assert.Null(EditorClasses.Style(EditorAutoSize.Disabled, null));
        Assert.Null(EditorClasses.Rows(EditorAutoSize.Disabled, "a\nb"));
    }

    [Fact]
    public void Text_changes_grow_with_the_text()
    {
        var classes = EditorClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, EditorAutoSize.TextChanges, null);

        Assert.Contains("min-h-10", classes);
        Assert.Contains("resize-none", classes);
        Assert.Contains("overflow-hidden", classes);
        Assert.Equal("field-sizing: content;", EditorClasses.Style(EditorAutoSize.TextChanges, null));
        Assert.Null(EditorClasses.Style(EditorAutoSize.TextChanges, "6rem"));
        Assert.Equal(1, EditorClasses.Rows(EditorAutoSize.TextChanges, null));
        Assert.Equal(1, EditorClasses.Rows(EditorAutoSize.TextChanges, string.Empty));
        Assert.Equal(3, EditorClasses.Rows(EditorAutoSize.TextChanges, "a\nb\n"));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = EditorClasses.Build(LayoutOptions.Center, LayoutOptions.End, EditorAutoSize.Disabled, " font-medium ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.DoesNotContain("w-full", classes);
        Assert.EndsWith("font-medium", classes);
    }

    [Fact]
    public void Unknown_auto_size_throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EditorClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, (EditorAutoSize)99, null));

    [Fact]
    public void Default_limit_is_omitted() => Assert.Null(EditorClasses.Limit(int.MaxValue));

    [Fact]
    public void Negative_limit_throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => EditorClasses.Limit(-1));

    [Fact]
    public void Clamp_keeps_text_inside_the_limit()
    {
        Assert.Equal("1234", EditorClasses.Clamp("123456", 4));
        Assert.Equal("a\nb", EditorClasses.Clamp("a\nb", int.MaxValue));
    }
}
