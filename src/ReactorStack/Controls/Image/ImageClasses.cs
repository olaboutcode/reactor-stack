using ReactorStack.Primitives;

namespace ReactorStack.Controls.Image;

/// <summary>
/// Tailwind class strings for <see cref="Image"/>. Aspect chooses how the picture fits the box.
/// </summary>
internal static class ImageClasses
{
    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, Aspect aspect, string? alt, string? extra)
    {
        _ = Alt(alt);
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "block",
            "min-w-0",
            "max-w-full",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            Fit(aspect),
            "object-center",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string? Url(string? source) =>
        string.IsNullOrWhiteSpace(source) ? null : source.Trim();

    public static string Alt(string? alt) =>
        string.IsNullOrWhiteSpace(alt)
            ? throw new ArgumentException("Alt is the accessible name.", nameof(alt))
            : alt.Trim();

    public static string Fit(Aspect aspect) => aspect switch
    {
        Aspect.AspectFit => "object-contain",
        Aspect.AspectFill => "object-cover",
        Aspect.Fill => "object-fill",
        Aspect.Center => "object-none",
        _ => throw new ArgumentOutOfRangeException(nameof(aspect), aspect, "Aspect is not an image fit."),
    };

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
