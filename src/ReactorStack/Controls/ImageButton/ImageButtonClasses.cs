using ReactorStack.Controls.Image;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.ImageButton;

/// <summary>
/// Tailwind class strings for <see cref="ImageButton"/>. Aspect matches <see cref="Image"/>.
/// </summary>
internal static class ImageButtonClasses
{
    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        string? alt,
        string? extra,
        LayoutSpacing? padding = null)
    {
        _ = ImageClasses.Alt(alt);
        string?[] parts =
        [
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            "inline-flex",
            "items-center",
            "justify-center",
            "overflow-hidden",
            "border-0",
            "bg-transparent",
            Chrome.Inset(padding) ?? "p-0",
            "min-w-0",
            "max-w-full",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "cursor-pointer",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
        ];
        return ClassList.Join(extra, parts);
    }

    public static string Picture(Aspect aspect) =>
        $"block h-full w-full max-h-full max-w-full object-center {ImageClasses.Fit(aspect)}";
}
