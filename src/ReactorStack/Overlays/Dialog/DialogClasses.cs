namespace ReactorStack.Overlays.Dialog;

/// <summary>
/// Tailwind class strings for <see cref="Dialog"/>. The panel reads the theme background.
/// </summary>
internal static class DialogClasses
{
    public const string Name = "Dialog";

    public const string Panel =
        "m-auto w-[min(32rem,calc(100%-2rem))] max-h-[calc(100%-2rem)] overflow-auto rounded-[var(--radius)] border border-[hsl(var(--border))] bg-[hsl(var(--background))] p-0 text-[hsl(var(--foreground))] shadow-lg backdrop:bg-[hsl(var(--foreground)/0.4)]";

    public const string Body = "flex flex-col gap-[var(--spacing-md)] p-[var(--spacing-lg)]";

    public const string Heading = "m-0 text-lg font-semibold tracking-tight text-[hsl(var(--foreground))]";

    public static bool HasTitle(string? title) => !string.IsNullOrWhiteSpace(title);

    public static string? ShownTitle(string? title) =>
        string.IsNullOrWhiteSpace(title) ? null : title.Trim();
}
