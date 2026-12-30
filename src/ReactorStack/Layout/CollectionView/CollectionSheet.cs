namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// The sections a collection renders.
/// </summary>
internal sealed class CollectionSheet<TItem, TGroup>
{
    /// <summary>
    /// A collection with no items.
    /// </summary>
    public static CollectionSheet<TItem, TGroup> Empty { get; } = new([]);

    /// <summary>
    /// Creates a sheet from its sections.
    /// </summary>
    public CollectionSheet(IReadOnlyList<CollectionSection<TItem, TGroup>> sections)
    {
        Sections = sections;
        ItemCount = sections.Sum(section => section.Items.Count);
    }

    /// <summary>
    /// Groups, or one section when the collection is not grouped.
    /// </summary>
    public IReadOnlyList<CollectionSection<TItem, TGroup>> Sections { get; }

    /// <summary>
    /// How many items the sections hold.
    /// </summary>
    public int ItemCount { get; }

    /// <summary>
    /// True when there is nothing to draw.
    /// </summary>
    public bool IsEmpty => ItemCount == 0;

    /// <summary>
    /// The item at a flat index.
    /// </summary>
    public TItem ItemAt(int flat)
    {
        foreach (var section in Sections)
        {
            if (flat < section.Items.Count)
            {
                return section.Items[flat];
            }

            flat -= section.Items.Count;
        }

        throw new ArgumentOutOfRangeException(nameof(flat), flat, "Index is an item.");
    }
}
