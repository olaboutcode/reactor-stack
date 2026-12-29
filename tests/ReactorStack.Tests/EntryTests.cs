using ReactorStack.Primitives;
using ReactorStack.Controls.Entry;

namespace ReactorStack.Tests;

public sealed class EntryTests
{
    [Fact]
    public void Default_uses_the_theme_field_colors()
    {
        var classes = EntryClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch min-w-0 w-full rounded-[var(--radius)] border border-[hsl(var(--border))] bg-[hsl(var(--background))] px-[var(--spacing-md)] py-[var(--spacing-sm)] text-sm text-[hsl(var(--foreground))] placeholder:text-[hsl(var(--muted-foreground))] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))] disabled:cursor-not-allowed disabled:opacity-50 read-only:bg-[hsl(var(--muted))]",
            classes);
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = EntryClasses.Build(LayoutOptions.Center, LayoutOptions.End, " font-medium ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.DoesNotContain("w-full", classes);
        Assert.EndsWith("font-medium", classes);
    }

    [Fact]
    public void Default_limit_is_omitted() => Assert.Null(EntryClasses.Limit(int.MaxValue));

    [Fact]
    public void Limit_returns_a_smaller_maximum() => Assert.Equal(4, EntryClasses.Limit(4));

    [Fact]
    public void Negative_limit_throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => EntryClasses.Limit(-1));

    [Fact]
    public void Clamp_keeps_text_inside_the_limit()
    {
        Assert.Equal("1234", EntryClasses.Clamp("123456", 4));
        Assert.Equal("name", EntryClasses.Clamp("name", int.MaxValue));
    }
}
