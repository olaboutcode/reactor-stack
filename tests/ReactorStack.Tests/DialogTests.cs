using ReactorStack.Overlays.Dialog;

namespace ReactorStack.Tests;

public sealed class DialogTests
{
    [Fact]
    public void Name_is_dialog() => Assert.Equal("Dialog", DialogClasses.Name);

    [Fact]
    public void Panel_reads_the_theme_surface()
    {
        Assert.Contains("bg-[hsl(var(--background))]", DialogClasses.Panel);
        Assert.Contains("border-[hsl(var(--border))]", DialogClasses.Panel);
        Assert.Contains("text-[hsl(var(--foreground))]", DialogClasses.Panel);
        Assert.Contains("rounded-[var(--radius)]", DialogClasses.Panel);
        Assert.Contains("backdrop:bg-[hsl(var(--foreground)/0.4)]", DialogClasses.Panel);
    }

    [Fact]
    public void Body_uses_the_theme_spacing()
    {
        Assert.Contains("gap-[var(--spacing-md)]", DialogClasses.Body);
        Assert.Contains("p-[var(--spacing-lg)]", DialogClasses.Body);
    }

    [Fact]
    public void Heading_reads_the_theme_foreground() =>
        Assert.Contains("text-[hsl(var(--foreground))]", DialogClasses.Heading);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Blank_title_is_absent(string? title) => Assert.False(DialogClasses.HasTitle(title));

    [Fact]
    public void Title_is_trimmed()
    {
        Assert.True(DialogClasses.HasTitle(" Save "));
        Assert.Equal("Save", DialogClasses.ShownTitle("  Save  "));
        Assert.Null(DialogClasses.ShownTitle(" "));
    }
}
