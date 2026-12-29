using ReactorStack.Primitives;

namespace ReactorStack.Layout.AbsoluteLayout;

/// <summary>
/// Tailwind class strings for <see cref="AbsoluteLayout"/>. Padding reads the theme spacing variables.
/// </summary>
internal static class AbsoluteLayoutClasses
{
    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        LayoutSpacing padding,
        string? extra)
    {
        string?[] parts =
        [
            "flex",
            "flex-col",
            Place("justify-self", horizontal),
            Place("self", vertical),
            Pad(padding),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    private static string? Pad(LayoutSpacing padding) => padding switch
    {
        LayoutSpacing.None => null,
        LayoutSpacing.Xs => "p-[var(--spacing-xs)]",
        LayoutSpacing.Sm => "p-[var(--spacing-sm)]",
        LayoutSpacing.Md => "p-[var(--spacing-md)]",
        LayoutSpacing.Lg => "p-[var(--spacing-lg)]",
        LayoutSpacing.Xl => "p-[var(--spacing-xl)]",
        _ => throw new ArgumentOutOfRangeException(nameof(padding), padding, "Padding is not a theme step."),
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
