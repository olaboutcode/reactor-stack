namespace ReactorStack.Layout.AbsoluteLayout;

/// <summary>
/// Marks the children of an <see cref="AbsoluteLayout"/>.
/// </summary>
internal sealed class AbsoluteLayoutScope
{
    /// <summary>
    /// The scope an absolute layout cascades to its children.
    /// </summary>
    public static AbsoluteLayoutScope Active { get; } = new();

    private AbsoluteLayoutScope()
    {
    }
}
