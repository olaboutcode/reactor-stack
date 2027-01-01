using ReactorStack.Primitives;
using ReactorStack.Controls.Button;
using ReactorStack.Theme;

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

    [Fact]
    public void Padding_replaces_the_theme_inset()
    {
        var roomy = ButtonClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            null,
            padding: SpacingScale.Lg);
        var flush = ButtonClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            null,
            padding: SpacingScale.None);

        Assert.Contains(" p-[var(--spacing-lg)] ", $" {roomy} ");
        Assert.DoesNotContain("px-[var(--spacing-md)]", roomy);
        Assert.DoesNotContain("py-[var(--spacing-sm)]", roomy);
        Assert.Contains(" p-0 ", $" {flush} ");
        Assert.DoesNotContain("px-[var(--spacing-md)]", flush);
        Assert.DoesNotContain("py-[var(--spacing-sm)]", flush);
    }

    [Fact]
    public void Padding_can_set_one_side()
    {
        var classes = ButtonClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            null,
            padding: Thickness.Only(right: SpacingScale.Lg));

        Assert.Contains(" pr-[var(--spacing-lg)] ", $" {classes} ");
        Assert.DoesNotContain("px-[var(--spacing-md)]", classes);
        Assert.DoesNotContain("py-[var(--spacing-sm)]", classes);
    }
}
