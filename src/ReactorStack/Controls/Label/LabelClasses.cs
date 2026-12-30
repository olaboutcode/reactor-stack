using ReactorStack.Primitives;

namespace ReactorStack.Controls.Label;

/// <summary>
/// Tailwind class strings for <see cref="Label"/>. The text reads the theme foreground.
/// </summary>
internal static class LabelClasses
{
    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        int? heading,
        string? extra,
        bool sized = false,
        bool colored = false)
    {
        _ = Tag(heading);
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "block",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "m-0",
            "whitespace-pre-wrap",
            "break-words",
            Type(heading, sized),
            colored ? null : "text-[hsl(var(--foreground))]",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Tag(int? heading) => heading switch
    {
        null => "p",
        >= 1 and <= 6 => $"h{heading}",
        _ => throw new ArgumentOutOfRangeException(nameof(heading), heading, "Heading level is 1 through 6."),
    };

    private static string? Type(int? heading, bool sized) => heading switch
    {
        null => sized ? null : "text-base",
        1 => sized ? "font-semibold tracking-tight" : "text-3xl font-semibold tracking-tight",
        2 => sized ? "font-semibold tracking-tight" : "text-2xl font-semibold tracking-tight",
        3 => sized ? "font-semibold" : "text-xl font-semibold",
        4 => sized ? "font-medium" : "text-lg font-medium",
        5 => sized ? "font-medium" : "text-base font-medium",
        6 => sized ? "font-medium" : "text-sm font-medium",
        _ => throw new ArgumentOutOfRangeException(nameof(heading), heading, "Heading level is 1 through 6."),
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
