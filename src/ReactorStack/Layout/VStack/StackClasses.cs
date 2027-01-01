using ReactorStack.Primitives;

namespace ReactorStack.Layout.VStack;

/// <summary>
/// Tailwind class strings for stack primitives. Gap and padding read the theme spacing variables.
/// </summary>
internal static class StackClasses
{
    public static string Column(
        LayoutSpacing spacing,
        LayoutOptions horizontal,
        LayoutOptions vertical,
        LayoutSpacing padding,
        string? extra)
    {
        string?[] parts =
        [
            "grid",
            "grid-flow-row",
            "grid-cols-1",
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            ClassList.Gap(spacing),
            ClassList.Pad(padding),
        ];
        return ClassList.Join(extra, parts);
    }
}
