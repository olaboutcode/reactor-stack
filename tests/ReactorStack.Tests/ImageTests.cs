using ReactorStack.Primitives;
using ReactorStack.Controls.Image;

namespace ReactorStack.Tests;

public sealed class ImageTests
{
    [Fact]
    public void Default_contains_the_image()
    {
        var classes = ImageClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, Aspect.AspectFit, "Mark", null);

        Assert.Equal(
            "justify-self-stretch self-stretch block min-w-0 max-w-full w-full object-contain object-center",
            classes);
        Assert.Equal("object-contain", ImageClasses.Fit(Aspect.AspectFit));
    }

    [Fact]
    public void Aspect_chooses_the_fit()
    {
        Assert.Equal("object-cover", ImageClasses.Fit(Aspect.AspectFill));
        Assert.Equal("object-fill", ImageClasses.Fit(Aspect.Fill));
        Assert.Equal("object-none", ImageClasses.Fit(Aspect.Center));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = ImageClasses.Build(LayoutOptions.Center, LayoutOptions.End, Aspect.AspectFit, " Mark ", " rounded ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("rounded", classes);
    }

    [Fact]
    public void Unknown_aspect_throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ImageClasses.Fit((Aspect)99));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Missing_alt_throws(string? alt)
    {
        var error = Assert.Throws<ArgumentException>(() => ImageClasses.Alt(alt));

        Assert.Equal("alt", error.ParamName);
        Assert.Throws<ArgumentException>(() =>
            ImageClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, Aspect.AspectFit, alt, null));
    }

    [Fact]
    public void Url_trims_a_source_and_omits_a_blank_one()
    {
        Assert.Null(ImageClasses.Url(null));
        Assert.Null(ImageClasses.Url("  "));
        Assert.Equal("https://example.com/a.png", ImageClasses.Url(" https://example.com/a.png "));
    }
}
