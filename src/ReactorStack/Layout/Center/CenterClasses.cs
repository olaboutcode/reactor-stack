namespace ReactorStack.Layout.Center;

/// <summary>
/// Tailwind class strings for <see cref="Center"/>. The element fills its parent and centers one child.
/// </summary>
internal static class CenterClasses
{
    public static string Build(string? extra)
    {
        string?[] parts =
        [
            "flex",
            "h-full",
            "w-full",
            "items-center",
            "justify-center",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }
}
