using System.Globalization;
using ReactorStack.Theme;

namespace ReactorStack.Primitives;

/// <summary>
/// Inline style for placement, size, and the shared visual properties.
/// </summary>
internal static class Frame
{
    public static string? Placement(int? column, int? row, int columnSpan, int rowSpan)
    {
        var columnStyle = Axis("grid-column", column, columnSpan, nameof(column), nameof(columnSpan));
        var rowStyle = Axis("grid-row", row, rowSpan, nameof(row), nameof(rowSpan));
        return Join(columnStyle, rowStyle);
    }

    public static string? Size(string? width, string? height)
    {
        return Join(
            Length("width", width, "Width is not a CSS length."),
            Length("height", height, "Height is not a CSS length."));
    }

    public static string? Join(string? first, string? second) =>
        first is null ? second : second is null ? first : $"{first} {second}";

    private static string? Length(string property, string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var length = value.Trim();
        return CssValue.IsLength(length)
            ? $"{property}: {length};"
            : throw new ArgumentOutOfRangeException(property, value, message);
    }

    private static string? Axis(string property, int? index, int span, string indexName, string spanName)
    {
        if (index is < 0)
        {
            throw new ArgumentOutOfRangeException(indexName, index, "Index cannot be negative.");
        }

        if (span < 1)
        {
            throw new ArgumentOutOfRangeException(spanName, span, "Span must be at least 1.");
        }

        if (index is null)
        {
            return span == 1 ? null : $"{property}: span {span};";
        }

        var start = index.Value + 1;
        return span == 1 ? $"{property}: {start};" : $"{property}: {start} / span {span};";
    }

    public static string? Direction(FlowDirection flow)
    {
        return flow switch
        {
            FlowDirection.MatchParent => null,
            FlowDirection.LeftToRight => "ltr",
            FlowDirection.RightToLeft => "rtl",
            _ => throw new ArgumentOutOfRangeException(nameof(flow), flow, "Flow direction is not a flow direction."),
        };
    }

    public static string? Surface(
        double? opacity,
        string? backgroundColor,
        string? background,
        bool visible,
        int? zIndex,
        Thickness margin,
        bool inputTransparent,
        double translationX,
        double translationY,
        double rotation,
        double scale,
        double? scaleX,
        double? scaleY,
        bool clip)
    {
        var paint = CssValue.Color(background, nameof(background), "Background is not a CSS color or gradient.");
        var color = CssValue.Color(backgroundColor, nameof(backgroundColor), "Background color is not a CSS color.");
        string?[] parts =
        [
            visible ? null : "display: none;",
            Fade(opacity),
            paint is null ? color is null ? null : $"background-color: {color};" : $"background: {paint};",
            zIndex is null ? null : $"z-index: {zIndex.Value};",
            MarginStyle(margin),
            inputTransparent ? "pointer-events: none;" : null,
            Transform(translationX, translationY, rotation, scale, scaleX, scaleY),
            clip ? "overflow: hidden;" : null,
        ];
        var style = string.Join(' ', parts.OfType<string>());
        return style.Length == 0 ? null : style;
    }

    private static string? Fade(double? opacity)
    {
        if (opacity is null)
        {
            return null;
        }

        var value = opacity.Value;
        return double.IsFinite(value) && value >= 0 && value <= 1
            ? $"opacity: {Number(value)};"
            : throw new ArgumentOutOfRangeException(nameof(opacity), opacity, "Opacity is a fraction from 0 to 1.");
    }

    private static string? MarginStyle(Thickness margin) =>
        Uniform(margin) ? UniformMargin(margin.Left) : SideMargin(margin);

    private static bool Uniform(Thickness margin) =>
        margin.Left == margin.Top && margin.Top == margin.Right && margin.Right == margin.Bottom;

    private static string? UniformMargin(SpacingScale margin) =>
        margin == SpacingScale.None ? null : $"margin: {MarginLength(margin)};";

    private static string SideMargin(Thickness margin) =>
        $"margin: {MarginLength(margin.Top)} {MarginLength(margin.Right)} {MarginLength(margin.Bottom)} {MarginLength(margin.Left)};";

    private static string MarginLength(SpacingScale margin)
    {
        return margin switch
        {
            SpacingScale.None => "0",
            SpacingScale.Xs => "var(--spacing-xs)",
            SpacingScale.Sm => "var(--spacing-sm)",
            SpacingScale.Md => "var(--spacing-md)",
            SpacingScale.Lg => "var(--spacing-lg)",
            SpacingScale.Xl => "var(--spacing-xl)",
            _ => throw new ArgumentOutOfRangeException(nameof(margin), margin, "Margin is not a theme step."),
        };
    }

    private static string? Transform(
        double translationX,
        double translationY,
        double rotation,
        double scale,
        double? scaleX,
        double? scaleY)
    {
        Finite(translationX, nameof(translationX), "Translation is not a finite number.");
        Finite(translationY, nameof(translationY), "Translation is not a finite number.");
        Finite(rotation, nameof(rotation), "Rotation is not a finite number.");
        Finite(scale, nameof(scale), "Scale is not a finite number.");
        var horizontal = scaleX ?? scale;
        var vertical = scaleY ?? scale;
        if (scaleX is not null)
        {
            Finite(horizontal, nameof(scaleX), "Scale is not a finite number.");
        }

        if (scaleY is not null)
        {
            Finite(vertical, nameof(scaleY), "Scale is not a finite number.");
        }

        return translationX == 0 && translationY == 0 && rotation == 0 && horizontal == 1 && vertical == 1
            ? null
            : $"transform: translate({Number(translationX)}px, {Number(translationY)}px) rotate({Number(rotation)}deg) scale({Number(horizontal)}, {Number(vertical)});";
    }

    private static void Finite(double value, string name, string message)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(name, value, message);
        }
    }

    private static string Number(double value)
    {
        var text = value.ToString("0.########", CultureInfo.InvariantCulture);
        var dot = text.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? text : text.TrimEnd('0').TrimEnd('.');
    }
}
