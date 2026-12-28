namespace ReactorStack.Controls.BoxView;

/// <summary>
/// Tailwind class strings and the size style for <see cref="BoxView"/>. Color and radius read the theme variables.
/// </summary>
internal static class BoxClasses
{
    public const string DefaultSize = "40px";

    public static string Build(
        BoxAlignment horizontal,
        BoxAlignment vertical,
        BoxColor color,
        BoxRadius radius,
        string? width,
        string? height,
        string? extra)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal, width),
            Place("self", vertical, height),
            "flex",
            "items-center",
            "justify-center",
            Color(color),
            Radius(radius),
            "text-sm",
            "font-medium",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string? Style(BoxAlignment horizontal, BoxAlignment vertical, string? width, string? height)
    {
        var widthStyle = SizeStyle("width", Resolve(horizontal, width));
        var heightStyle = SizeStyle("height", Resolve(vertical, height));
        return widthStyle is null ? heightStyle : heightStyle is null ? widthStyle : $"{widthStyle} {heightStyle}";
    }

    private static string? Resolve(BoxAlignment alignment, string? size) =>
        string.IsNullOrWhiteSpace(size) ? alignment == BoxAlignment.Fill ? null : DefaultSize : size.Trim();

    private static string? SizeStyle(string property, string? size) => size is null ? null : $"{property}: {size};";

    private static string Place(string kind, BoxAlignment alignment, string? size) =>
        alignment == BoxAlignment.Fill && !string.IsNullOrWhiteSpace(size)
            ? $"{kind}-center"
            : alignment switch
            {
                BoxAlignment.Start => $"{kind}-start",
                BoxAlignment.Center => $"{kind}-center",
                BoxAlignment.End => $"{kind}-end",
                BoxAlignment.Fill => $"{kind}-stretch",
                _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, "Alignment is not a box alignment."),
            };

    private static string Color(BoxColor color) => color switch
    {
        BoxColor.Primary => "bg-[hsl(var(--primary))] text-[hsl(var(--primary-foreground))]",
        BoxColor.Muted => "bg-[hsl(var(--muted))] text-[hsl(var(--foreground))]",
        BoxColor.Foreground => "bg-[hsl(var(--foreground))] text-[hsl(var(--background))]",
        _ => throw new ArgumentOutOfRangeException(nameof(color), color, "Color is not a box color."),
    };

    private static string? Radius(BoxRadius radius) => radius switch
    {
        BoxRadius.None => null,
        BoxRadius.Sm => "rounded-[var(--radius-sm)]",
        BoxRadius.Md => "rounded-[var(--radius)]",
        BoxRadius.Lg => "rounded-[var(--radius-lg)]",
        BoxRadius.Full => "rounded-[var(--radius-full)]",
        _ => throw new ArgumentOutOfRangeException(nameof(radius), radius, "Radius is not a box radius."),
    };
}
