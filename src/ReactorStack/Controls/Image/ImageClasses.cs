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
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            "block",
            "min-w-0",
            "max-w-full",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            Fit(aspect),
            "object-center",
        ];
        return ClassList.Join(extra, parts);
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
}
