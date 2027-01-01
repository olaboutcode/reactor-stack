using ReactorStack.Controls.Image;
using ReactorStack.Controls.ImageButton;
using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class ImageButtonTests
{
    [Fact]
    public void Default_is_a_button_that_contains_the_image()
    {
        var classes = ImageButtonClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, "Mark", null);

        Assert.Equal(
            "justify-self-stretch self-stretch inline-flex items-center justify-center overflow-hidden border-0 bg-transparent p-0 min-w-0 max-w-full w-full cursor-pointer disabled:cursor-not-allowed disabled:opacity-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))]",
            classes);
        Assert.Equal(
            "block h-full w-full max-h-full max-w-full object-center object-contain",
            ImageButtonClasses.Picture(Aspect.AspectFit));
    }

    [Fact]
    public void Aspect_matches_image()
    {
        Assert.Equal(ImageClasses.Fit(Aspect.AspectFill), Fit(ImageButtonClasses.Picture(Aspect.AspectFill)));
        Assert.Equal(ImageClasses.Fit(Aspect.Fill), Fit(ImageButtonClasses.Picture(Aspect.Fill)));
        Assert.Equal(ImageClasses.Fit(Aspect.Center), Fit(ImageButtonClasses.Picture(Aspect.Center)));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = ImageButtonClasses.Build(LayoutOptions.Center, LayoutOptions.End, " Mark ", " rounded ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("rounded", classes);
    }

    [Fact]
    public void Unknown_aspect_throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ImageButtonClasses.Picture((Aspect)99));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Missing_alt_throws(string? alt)
    {
        var error = Assert.Throws<ArgumentException>(() =>
            ImageButtonClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, alt, null));

        Assert.Equal("alt", error.ParamName);
    }

    [Fact]
    public void Padding_replaces_the_empty_inset()
    {
        var roomy = ImageButtonClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            "Mark",
            null,
            SpacingScale.Md);
        var flush = ImageButtonClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            "Mark",
            null,
            SpacingScale.None);

        Assert.Contains(" p-[var(--spacing-md)] ", $" {roomy} ");
        Assert.DoesNotContain(" p-0 ", $" {roomy} ");
        Assert.Contains(" p-0 ", $" {flush} ");
    }

    private static string Fit(string classes) => classes.Split(' ')[^1];
}
