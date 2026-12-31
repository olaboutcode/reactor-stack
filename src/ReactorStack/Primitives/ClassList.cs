using ReactorStack.Layout.Grid;

using HStackSpacing = ReactorStack.Layout.HStack.StackSpacing;
using VStackSpacing = ReactorStack.Layout.VStack.StackSpacing;

namespace ReactorStack.Primitives;

/// <summary>
/// Shared Tailwind class pieces. Alignment, gap, and padding read the theme variables.
/// </summary>
internal static class ClassList
{
    /// <summary>
    /// Maps alignment onto <paramref name="kind"/>. Fill stretches. Start, center, and end keep the view at its size.
    /// </summary>
    public static string Align(string kind, LayoutOptions options)
    {
        return options.Alignment switch
        {
            LayoutAlignment.Start => $"{kind}-start",
            LayoutAlignment.Center => $"{kind}-center",
            LayoutAlignment.End => $"{kind}-end",
            LayoutAlignment.Fill => $"{kind}-stretch",
            _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
        };
    }

    /// <summary>
    /// Gap for one vertical-stack step. None adds no class.
    /// </summary>
    public static string? Gap(VStackSpacing spacing) =>
        Step("gap", (int)spacing, nameof(spacing), spacing, "Spacing is not a theme step.");

    /// <summary>
    /// Gap for one horizontal-stack step. None adds no class.
    /// </summary>
    public static string? Gap(HStackSpacing spacing) =>
        Step("gap", (int)spacing, nameof(spacing), spacing, "Spacing is not a theme step.");

    /// <summary>
    /// Gap on one grid axis. None adds no class.
    /// </summary>
    public static string? Gap(string axis, GridSpacing spacing) =>
        Step($"gap-{axis}", (int)spacing, nameof(spacing), spacing, "Spacing is not a theme step.");

    /// <summary>
    /// Padding for one theme step. None adds no class.
    /// </summary>
    public static string? Pad(LayoutSpacing padding) =>
        Step("p", (int)padding, nameof(padding), padding, "Padding is not a theme step.");

    /// <summary>
    /// Joins class parts. Null and blank parts are skipped. <paramref name="extra"/> is trimmed and written last.
    /// </summary>
    public static string Join(string? extra, params string?[] parts)
    {
        var classes = new List<string>(parts.Length + 1);
        foreach (var part in parts)
        {
            if (!string.IsNullOrWhiteSpace(part))
            {
                classes.Add(part);
            }
        }

        if (!string.IsNullOrWhiteSpace(extra))
        {
            classes.Add(extra.Trim());
        }

        return string.Join(' ', classes);
    }

    private static string? Step(string property, int value, string name, object raw, string message)
    {
        var token = value switch
        {
            (int)LayoutSpacing.None => null,
            (int)LayoutSpacing.Xs => "xs",
            (int)LayoutSpacing.Sm => "sm",
            (int)LayoutSpacing.Md => "md",
            (int)LayoutSpacing.Lg => "lg",
            (int)LayoutSpacing.Xl => "xl",
            _ => throw new ArgumentOutOfRangeException(name, raw, message),
        };

        return token is null ? null : $"{property}-[var(--spacing-{token})]";
    }
}
