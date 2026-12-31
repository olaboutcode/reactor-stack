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
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            ClassList.Pad(padding),
        ];
        return ClassList.Join(extra, parts);
    }
}
