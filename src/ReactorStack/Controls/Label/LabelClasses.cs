using System.Globalization;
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
        bool colored = false,
        LayoutSpacing padding = LayoutSpacing.None)
    {
        _ = Tag(heading);
        string?[] parts =
        [
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            "block",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "m-0",
            "whitespace-pre-wrap",
            "break-words",
            Type(heading, sized),
            colored ? null : "text-[hsl(var(--foreground))]",
            ClassList.Pad(padding),
        ];
        return ClassList.Join(extra, parts);
    }

    /// <summary>
    /// Inline style for decoration and line height. Unset writes nothing.
    /// </summary>
    public static string? Style(TextDecorations? decorations, double? lineHeight)
    {
        string?[] parts =
        [
            Decoration(decorations),
            Leading(lineHeight),
        ];
        var style = string.Join(' ', parts.OfType<string>());
        return style.Length == 0 ? null : style;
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

    private static string? Decoration(TextDecorations? decorations)
    {
        return decorations switch
        {
            null => null,
            TextDecorations.None => "text-decoration-line: none;",
            TextDecorations.Underline => "text-decoration-line: underline;",
            TextDecorations.Strikethrough => "text-decoration-line: line-through;",
            TextDecorations.Underline | TextDecorations.Strikethrough => "text-decoration-line: underline line-through;",
            _ => throw new ArgumentOutOfRangeException(
                nameof(decorations),
                decorations,
                "Text decorations are none, underline, strikethrough, or both."),
        };
    }

    private static string? Leading(double? lineHeight)
    {
        if (lineHeight is null)
        {
            return null;
        }

        var value = lineHeight.Value;
        return double.IsFinite(value) && value > 0
            ? $"line-height: {Number(value)};"
            : throw new ArgumentOutOfRangeException(nameof(lineHeight), lineHeight, "Line height is a multiplier greater than 0.");
    }

    private static string Number(double value)
    {
        var text = value.ToString("0.########", CultureInfo.InvariantCulture);
        var dot = text.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? text : text.TrimEnd('0').TrimEnd('.');
    }
}
