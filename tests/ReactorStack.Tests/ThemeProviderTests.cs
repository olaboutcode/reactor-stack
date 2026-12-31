using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using ReactorStack.Theme;

#pragma warning disable MA0004 // xUnit1030 rejects ConfigureAwait(false) in a test method.

namespace ReactorStack.Tests;

public sealed class ThemeProviderTests
{
    [Fact]
    public async Task Default_writes_destructive_foreground()
    {
        var html = await RenderAsync(AppTheme.Default);

        Assert.Contains("--destructive: 0 84% 60%;", html);
        Assert.Contains("--destructive-foreground: 210 40% 98%;", html);
    }

    [Fact]
    public async Task Custom_foreground_replaces_the_default()
    {
        var theme = AppTheme.Default with
        {
            Colors = AppTheme.Default.Colors with
            {
                DestructiveForeground = "0 0% 0%",
            },
        };

        var html = await RenderAsync(theme);

        Assert.Contains("--destructive: 0 84% 60%;", html);
        Assert.Contains("--destructive-foreground: 0 0% 0%;", html);
    }

    private static async Task<string> RenderAsync(AppTheme theme)
    {
        await using var provider = new ServiceCollection().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(provider, NullLoggerFactory.Instance);

        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                [nameof(ThemeProvider.Theme)] = theme,
            });
            var output = await renderer.RenderComponentAsync<ThemeProvider>(parameters);
            return output.ToHtmlString();
        });
    }
}
