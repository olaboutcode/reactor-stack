namespace ReactorStack.Primitives;

/// <summary>
/// Shared checks for a CSS length and a CSS color.
/// </summary>
internal static class CssValue
{
    /// <summary>
    /// A theme variable, or a number with a length unit. A bare 0 is not a length.
    /// </summary>
    public static bool IsLength(string value)
    {
        if (value.StartsWith("var(--", StringComparison.Ordinal) && value.EndsWith(')') && value.Length > "var(--)".Length)
        {
            var name = value["var(--".Length..^1];
            return name.Length > 0 && name.All(static character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_');
        }

        var index = 0;
        var sawDigit = false;
        var sawDot = false;
        while (index < value.Length && (char.IsAsciiDigit(value[index]) || value[index] == '.'))
        {
            if (value[index] == '.')
            {
                if (sawDot)
                {
                    return false;
                }

                sawDot = true;
            }
            else
            {
                sawDigit = true;
            }

            index++;
        }

        if (!sawDigit || index == value.Length || value[index - 1] == '.')
        {
            return false;
        }

        var unit = value[index..];
        return unit is "px" or "rem" or "em" or "%" or "ch" or "ex" or "vw" or "vh" or "vmin" or "vmax"
            or "svh" or "dvh" or "lvh" or "svw" or "dvw" or "lvw" or "cqw" or "cqh";
    }

    /// <summary>
    /// Trimmed color, or null when unset. A character outside a CSS color is rejected.
    /// </summary>
    public static string? Color(string? value, string name, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var color = value.Trim();
        foreach (var character in color)
        {
            if (character is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9')
                or ' ' or '#' or '(' or ')' or ',' or '.' or '%' or '/' or '-' or '_')
            {
                continue;
            }

            throw new ArgumentOutOfRangeException(name, value, message);
        }

        return color;
    }
}
