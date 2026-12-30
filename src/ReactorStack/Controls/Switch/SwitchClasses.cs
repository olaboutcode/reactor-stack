using ReactorStack.Primitives;

namespace ReactorStack.Controls.Switch;

/// <summary>
/// Tailwind class strings for <see cref="Switch"/>. The track reads the theme primary color when on.
/// </summary>
internal static class SwitchClasses
{
    public const string Role = "switch";

    public const string Well = "relative inline-flex shrink-0";

    public const string Input = "peer sr-only";

    public const string Track =
        "h-6 w-11 shrink-0 rounded-full bg-[hsl(var(--muted))] transition-colors peer-checked:bg-[hsl(var(--primary))] peer-focus-visible:outline-2 peer-focus-visible:outline-offset-2 peer-focus-visible:outline-[hsl(var(--primary))]";

    public const string Thumb =
        "pointer-events-none absolute left-0.5 top-0.5 h-5 w-5 rounded-full border border-[hsl(var(--border))] bg-[hsl(var(--background))] transition-transform peer-checked:translate-x-5";

    public static string Rail(string? onColor, string? offColor)
    {
        var on = TextStyle.Color(onColor, nameof(onColor), "On color is not a CSS color.");
        var off = TextStyle.Color(offColor, nameof(offColor), "Off color is not a CSS color.");
        if (on is null && off is null)
        {
            return Track;
        }

        var offClass = off is null ? "bg-[hsl(var(--muted))]" : "bg-[var(--switch-off)]";
        var onClass = on is null ? "peer-checked:bg-[hsl(var(--primary))]" : "peer-checked:bg-[var(--switch-on)]";
        return $"h-6 w-11 shrink-0 rounded-full {offClass} transition-colors {onClass} peer-focus-visible:outline-2 peer-focus-visible:outline-offset-2 peer-focus-visible:outline-[hsl(var(--primary))]";
    }

    public static string Knob(string? thumbColor)
    {
        var thumb = TextStyle.Color(thumbColor, nameof(thumbColor), "Thumb color is not a CSS color.");
        return thumb is null
            ? Thumb
            : Thumb.Replace("bg-[hsl(var(--background))]", "bg-[var(--switch-thumb)]", StringComparison.Ordinal);
    }

    public static string? Paint(string? frame, string? onColor, string? offColor, string? thumbColor)
    {
        var on = TextStyle.Color(onColor, nameof(onColor), "On color is not a CSS color.");
        var off = TextStyle.Color(offColor, nameof(offColor), "Off color is not a CSS color.");
        var thumb = TextStyle.Color(thumbColor, nameof(thumbColor), "Thumb color is not a CSS color.");
        string?[] parts =
        [
            on is null ? null : $"--switch-on: {on};",
            off is null ? null : $"--switch-off: {off};",
            thumb is null ? null : $"--switch-thumb: {thumb};",
        ];
        var style = string.Join(' ', parts.OfType<string>());
        return Frame.Join(frame, style.Length == 0 ? null : style);
    }

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, bool isEnabled, string? extra)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "inline-flex",
            "items-center",
            "gap-[var(--spacing-sm)]",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "text-sm",
            "text-[hsl(var(--foreground))]",
            isEnabled ? "cursor-pointer" : "cursor-not-allowed opacity-50",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
