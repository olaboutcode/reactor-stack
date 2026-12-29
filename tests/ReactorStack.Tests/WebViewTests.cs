using ReactorStack.Controls.WebView;
using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class WebViewTests
{
    [Fact]
    public void Default_is_a_muted_frame()
    {
        var classes = WebViewClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch block min-w-0 max-w-full w-full border-0 bg-[hsl(var(--muted))]",
            classes);
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = WebViewClasses.Build(LayoutOptions.Center, LayoutOptions.End, " rounded ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("rounded", classes);
    }

    [Fact]
    public void Url_trims_a_source_and_omits_a_blank_one()
    {
        Assert.Null(WebViewClasses.Url(null));
        Assert.Null(WebViewClasses.Url("  "));
        Assert.Equal("https://example.com", WebViewClasses.Url(" https://example.com "));
    }
}
