using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Layout.HStack;

/// <summary>
/// Tailwind class strings for <see cref="HStack"/>. Gap and padding read the theme spacing variables.
/// </summary>
internal static class StackClasses
{
    public static string Row(
        SpacingScale spacing,
        LayoutOptions horizontal,
        LayoutOptions vertical,
        Thickness padding,
        string? extra)
    {
        string?[] parts =
        [
            "grid",
            "grid-flow-col",
            "grid-rows-1",
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            ClassList.Gap(spacing),
            ClassList.Pad(padding),
        ];
        return ClassList.Join(extra, parts);
    }
}
