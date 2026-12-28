using ReactorStack.Primitives;
using ReactorStack.Controls.Button;

namespace ReactorStack.Tests;

public sealed class ButtonTests
{
    [Fact]
    public void Default_uses_the_theme_primary_color()
    {
        var classes = ButtonClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch inline-flex items-center justify-center rounded-[var(--radius)] bg-[hsl(var(--primary))] px-[var(--spacing-md)] py-[var(--spacing-sm)] text-sm font-medium text-[hsl(var(--primary-foreground))] hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))]",
            classes);
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = ButtonClasses.Build(LayoutOptions.Center, LayoutOptions.End, " w-full ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.EndsWith("w-full", classes);
    }
}
