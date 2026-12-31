using System.Globalization;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.ProgressBar;

/// <summary>
/// Tailwind class strings for <see cref="ProgressBar"/>. The fill reads the theme primary.
/// </summary>
internal static class ProgressBarClasses
{
    public const string Role = "progressbar";

    public const string Label = "Progress";

    public const string Minimum = "0";

    public const string Maximum = "1";

    public const string Meter = "h-full bg-[hsl(var(--primary))]";

    public static string Bar(string? progressColor)
    {
        var paint = TextStyle.Color(progressColor, nameof(progressColor), "Progress color is not a CSS color.");
        return paint is null ? Meter : "h-full bg-[var(--progress)]";
    }

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra)
    {
        string?[] parts =
        [
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            "block",
            "h-2",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-48",
            "max-w-full",
            "overflow-hidden",
            "rounded-[var(--radius)]",
            "bg-[hsl(var(--muted))]",
        ];
        return ClassList.Join(extra, parts);
    }

    public static string Now(double progress)
    {
        Check(progress);
        return progress.ToString(CultureInfo.InvariantCulture);
    }

    public static string Portion(double progress, string? progressColor = null)
    {
        Check(progress);
        var percent = (progress * 100).ToString("0.##", CultureInfo.InvariantCulture);
        var width = $"width: {percent}%;";
        var paint = TextStyle.Color(progressColor, nameof(progressColor), "Progress color is not a CSS color.");
        return paint is null ? width : $"{width} --progress: {paint};";
    }

    private static void Check(double progress)
    {
        if (double.IsFinite(progress) && progress is >= 0 and <= 1)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(progress), progress, "Progress is a fraction from 0 to 1.");
    }
}
