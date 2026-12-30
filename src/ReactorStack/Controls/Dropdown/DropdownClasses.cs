using System.Globalization;

using ReactorStack.Primitives;

namespace ReactorStack.Controls.Dropdown;

/// <summary>
/// Tailwind class strings for <see cref="Dropdown"/>. The panel reads the theme border, background, and radius.
/// </summary>
internal static class DropdownClasses
{
    public const string Backdrop = "fixed inset-0 z-40";

    public const string Anchor = "relative z-50 h-full w-full";

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra, bool open)
    {
        string?[] parts =
        [
            "relative",
            "isolate",
            open ? "z-50" : null,
            Place("justify-self", horizontal),
            Place("self", vertical),
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "max-w-full",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Panel(bool above, bool shown, LayoutAlignment align, bool fit = false)
    {
        string?[] parts =
        [
            "absolute",
            align == LayoutAlignment.End ? "right-0" : "left-0",
            above ? "bottom-full" : "top-full",
            "z-50",
            above ? "mb-1" : "mt-1",
            "flex",
            "w-max",
            fit ? null : "min-w-full",
            "max-w-[calc(100vw-2rem)]",
            "flex-col",
            "gap-[var(--spacing-xs)]",
            "overflow-y-auto",
            "rounded-[var(--radius)]",
            "border",
            "border-[hsl(var(--border))]",
            "bg-[hsl(var(--background))]",
            "p-[var(--spacing-xs)]",
            shown ? null : "invisible",
            shown ? null : "pointer-events-none",
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static bool OpensUp(double top, double bottom, double menuHeight, double viewportHeight)
    {
        var below = viewportHeight - bottom;
        return menuHeight > below && top > below;
    }

    public static double Limit(double top, double bottom, double viewportHeight, bool above)
    {
        var room = above ? top : viewportHeight - bottom;
        return Math.Max(0, room - 8);
    }

    public static string? LimitStyle(double limit) => limit > 0 ? $"max-height: {limit.ToString(CultureInfo.InvariantCulture)}px" : null;

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
