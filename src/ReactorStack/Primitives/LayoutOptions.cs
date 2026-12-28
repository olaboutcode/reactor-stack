using System.Runtime.InteropServices;

namespace ReactorStack.Primitives;

/// <summary>
/// Alignment and expansion for one axis. This is Maui <c>LayoutOptions</c>.
/// The views in this library read <see cref="Alignment"/> and ignore <see cref="Expands"/>.
/// A star row or column takes that leftover space.
/// </summary>
[StructLayout(LayoutKind.Auto)]
public struct LayoutOptions : IEquatable<LayoutOptions>
{
    private LayoutAlignment _alignment;
    private bool _expands;

    /// <summary>
    /// Appears at the start of its parent and does not expand.
    /// </summary>
    public static readonly LayoutOptions Start = new(LayoutAlignment.Start, false);

    /// <summary>
    /// Centered and does not expand.
    /// </summary>
    public static readonly LayoutOptions Center = new(LayoutAlignment.Center, false);

    /// <summary>
    /// Appears at the end of its parent and does not expand.
    /// </summary>
    public static readonly LayoutOptions End = new(LayoutAlignment.End, false);

    /// <summary>
    /// Fills the area it is given and does not expand.
    /// </summary>
    public static readonly LayoutOptions Fill = new(LayoutAlignment.Fill, false);

    /// <summary>
    /// Appears at the start of its parent and expands.
    /// </summary>
    [Obsolete("The StackLayout expansion options are deprecated; please use a Grid instead.")]
    public static readonly LayoutOptions StartAndExpand = new(LayoutAlignment.Start, true);

    /// <summary>
    /// Centered and expands.
    /// </summary>
    [Obsolete("The StackLayout expansion options are deprecated; please use a Grid instead.")]
    public static readonly LayoutOptions CenterAndExpand = new(LayoutAlignment.Center, true);

    /// <summary>
    /// Appears at the end of its parent and expands.
    /// </summary>
    [Obsolete("The StackLayout expansion options are deprecated; please use a Grid instead.")]
    public static readonly LayoutOptions EndAndExpand = new(LayoutAlignment.End, true);

    /// <summary>
    /// Fills the area it is given and expands.
    /// </summary>
    [Obsolete("The StackLayout expansion options are deprecated; please use a Grid instead.")]
    public static readonly LayoutOptions FillAndExpand = new(LayoutAlignment.Fill, true);

    /// <summary>
    /// Creates options from an alignment and whether the view expands.
    /// </summary>
    public LayoutOptions(LayoutAlignment alignment, bool expands)
    {
        _alignment = Checked(alignment);
        _expands = expands;
    }

    /// <summary>
    /// How the view aligns on this axis.
    /// </summary>
    public LayoutAlignment Alignment
    {
        get => _alignment;
        set => _alignment = Checked(value);
    }

    /// <summary>
    /// Whether the view takes the largest space its parent will give it.
    /// </summary>
    public bool Expands
    {
        get => _expands;
        set => _expands = value;
    }

    /// <inheritdoc />
    public bool Equals(LayoutOptions other) => _alignment == other._alignment && _expands == other._expands;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is LayoutOptions other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(_alignment, _expands);

    public static bool operator ==(LayoutOptions left, LayoutOptions right) => left.Equals(right);

    public static bool operator !=(LayoutOptions left, LayoutOptions right) => !left.Equals(right);

    private static LayoutAlignment Checked(LayoutAlignment alignment) =>
        (int)alignment is >= 0 and <= 3
            ? alignment
            : throw new ArgumentOutOfRangeException(nameof(alignment), alignment, "Alignment is not a layout alignment.");
}
