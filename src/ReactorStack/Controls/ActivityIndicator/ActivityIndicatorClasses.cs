using ReactorStack.Primitives;

namespace ReactorStack.Controls.ActivityIndicator;

/// <summary>
/// Tailwind class strings for <see cref="ActivityIndicator"/>. The spinner reads the theme primary.
/// </summary>
internal static class ActivityIndicatorClasses
{
    public const string Status = "status";

    public const string Label = "Busy";

    public const string Spinner =
        "inline-block h-6 w-6 shrink-0 motion-safe:animate-spin rounded-full border-2 border-current border-r-transparent";

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra, bool running)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            running ? "inline-flex" : "hidden",
            "items-center",
            "justify-center",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "max-w-full",
            "text-[hsl(var(--primary))]",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string? Paint(string? frame, string? color) => Frame.Join(frame, Ink(color));

    private static string? Ink(string? color)
    {
        if (string.IsNullOrWhiteSpace(color))
        {
            return null;
        }

        var value = color.Trim();
        foreach (var character in value)
        {
            if (character is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9')
                or ' ' or '#' or '(' or ')' or ',' or '.' or '%' or '/' or '-' or '_')
            {
                continue;
            }

            throw new ArgumentOutOfRangeException(nameof(color), color, "Color is not a CSS color.");
        }

        return $"color: {value};";
    }

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
