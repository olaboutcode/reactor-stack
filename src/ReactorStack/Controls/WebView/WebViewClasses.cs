using ReactorStack.Primitives;

namespace ReactorStack.Controls.WebView;

/// <summary>
/// Tailwind class strings for <see cref="WebView"/>.
/// </summary>
internal static class WebViewClasses
{
    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra)
    {
        string?[] parts =
        [
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            "block",
            "min-w-0",
            "max-w-full",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "border-0",
            "bg-[hsl(var(--muted))]",
        ];
        return ClassList.Join(extra, parts);
    }

    public static string? Url(string? source) =>
        string.IsNullOrWhiteSpace(source) ? null : source.Trim();
}
