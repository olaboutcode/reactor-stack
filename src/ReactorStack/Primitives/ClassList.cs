using ReactorStack.Theme;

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
    /// Gap for one theme step. None adds no class.
    /// </summary>
    public static string? Gap(SpacingScale spacing) =>
        Step("gap", (int)spacing, nameof(spacing), spacing, "Spacing is not a theme step.");

    /// <summary>
    /// Gap on one axis. None adds no class.
    /// </summary>
    public static string? Gap(string axis, SpacingScale spacing) =>
        Step($"gap-{axis}", (int)spacing, nameof(spacing), spacing, "Spacing is not a theme step.");

    /// <summary>
    /// Padding for a theme thickness. None on every side adds no class. A uniform step uses one padding class.
    /// </summary>
    public static string? Pad(Thickness padding) =>
        padding.Left == padding.Right && padding.Top == padding.Bottom ? Axis(padding) : Edges(padding);

    private static string? Axis(Thickness padding) =>
        padding.Left == padding.Top
            ? Step("p", (int)padding.Left, nameof(padding), padding.Left, PaddingStep)
            : JoinSteps(
                Step("px", (int)padding.Left, nameof(padding), padding.Left, PaddingStep),
                Step("py", (int)padding.Top, nameof(padding), padding.Top, PaddingStep));

    private static string? Edges(Thickness padding) =>
        JoinSteps(
            Step("pl", (int)padding.Left, nameof(padding), padding.Left, PaddingStep),
            Step("pt", (int)padding.Top, nameof(padding), padding.Top, PaddingStep),
            Step("pr", (int)padding.Right, nameof(padding), padding.Right, PaddingStep),
            Step("pb", (int)padding.Bottom, nameof(padding), padding.Bottom, PaddingStep));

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

    private const string PaddingStep = "Padding is not a theme step.";

    private static string? JoinSteps(params string?[] parts)
    {
        var classes = new List<string>(parts.Length);
        foreach (var part in parts)
        {
            if (!string.IsNullOrWhiteSpace(part))
            {
                classes.Add(part);
            }
        }

        return classes.Count == 0 ? null : string.Join(' ', classes);
    }

    private static string? Step(string property, int value, string name, object raw, string message)
    {
        var token = value switch
        {
            (int)SpacingScale.None => null,
            (int)SpacingScale.Xs => "xs",
            (int)SpacingScale.Sm => "sm",
            (int)SpacingScale.Md => "md",
            (int)SpacingScale.Lg => "lg",
            (int)SpacingScale.Xl => "xl",
            _ => throw new ArgumentOutOfRangeException(name, raw, message),
        };

        return token is null ? null : $"{property}-[var(--spacing-{token})]";
    }
}
