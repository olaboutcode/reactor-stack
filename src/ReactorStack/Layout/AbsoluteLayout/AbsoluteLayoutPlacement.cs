using System.Globalization;

namespace ReactorStack.Layout.AbsoluteLayout;

/// <summary>
/// Inline style for a child of an <see cref="AbsoluteLayout"/>.
/// A proportional position is a fraction of the free space. A proportional size is a fraction of the layout.
/// </summary>
internal static class AbsoluteLayoutPlacement
{
    public static string? Style(string? absoluteLayoutBounds, AbsoluteLayoutFlags flags, bool inside)
    {
        if (!inside)
        {
            return null;
        }

        var tokens = string.IsNullOrWhiteSpace(absoluteLayoutBounds)
            ? ["0", "0", "Auto", "Auto"]
            : absoluteLayoutBounds.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length != 4)
        {
            throw new ArgumentException("Bounds are x, y, width, and height.", nameof(absoluteLayoutBounds));
        }

        var xProportional = flags.HasFlag(AbsoluteLayoutFlags.XProportional);
        var yProportional = flags.HasFlag(AbsoluteLayoutFlags.YProportional);
        var widthProportional = flags.HasFlag(AbsoluteLayoutFlags.WidthProportional);
        var heightProportional = flags.HasFlag(AbsoluteLayoutFlags.HeightProportional);
        var x = Read(tokens[0], xProportional, allowAuto: false);
        var y = Read(tokens[1], yProportional, allowAuto: false);
        var (Value, Problem) = Read(tokens[2], widthProportional, allowAuto: true);
        var height = Read(tokens[3], heightProportional, allowAuto: true);
        var problem = x.Problem ?? y.Problem ?? Problem ?? height.Problem;
        if (problem is not null)
        {
            throw new ArgumentException(problem, nameof(absoluteLayoutBounds));
        }

        string?[] parts =
        [
            "position: absolute;",
            Side("left", x.Value, xProportional),
            Side("top", y.Value, yProportional),
            Extent("width", Value, widthProportional),
            Extent("height", height.Value, heightProportional),
            Shift(x.Value, xProportional, y.Value, yProportional),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    private static (double? Value, string? Problem) Read(string token, bool proportional, bool allowAuto)
    {
        if (string.Equals(token, "Auto", StringComparison.Ordinal))
        {
            return allowAuto && !proportional
                ? (null, null)
                : (null, proportional ? "A proportional side is a fraction from 0 to 1." : "Auto is for width or height.");
        }

        return !double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value)
            ? (null, "Bounds are numbers or Auto.")
            : proportional && value is < 0 or > 1
                ? (null, "A proportional side is a fraction from 0 to 1.")
                : (value, null);
    }

    private static string Side(string property, double? value, bool proportional)
    {
        var length = value ?? 0;
        return proportional
            ? $"{property}: calc({Number(length)} * 100%);"
            : $"{property}: {Number(length)}px;";
    }

    private static string? Extent(string property, double? value, bool proportional) =>
        value is null ? null : proportional ? $"{property}: calc({Number(value.Value)} * 100%);" : $"{property}: {Number(value.Value)}px;";

    private static string? Shift(double? x, bool xProportional, double? y, bool yProportional)
    {
        var shiftX = xProportional && x.GetValueOrDefault() != 0;
        var shiftY = yProportional && y.GetValueOrDefault() != 0;
        var horizontal = Number(x.GetValueOrDefault());
        var vertical = Number(y.GetValueOrDefault());
        return shiftX && shiftY
            ? $"transform: translate(calc({horizontal} * -100%), calc({vertical} * -100%));"
            : shiftX
                ? $"transform: translateX(calc({horizontal} * -100%));"
                : shiftY
                    ? $"transform: translateY(calc({vertical} * -100%));"
                    : null;
    }

    private static string Number(double value) => value.ToString(CultureInfo.InvariantCulture);
}
