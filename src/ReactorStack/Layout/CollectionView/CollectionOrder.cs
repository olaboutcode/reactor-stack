using System.Collections;

namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// Moves items inside an <see cref="IList"/>. The dragged item takes the index it is dropped on.
/// </summary>
internal static class CollectionOrder
{
    /// <summary>
    /// Moves an item within one list. The item ends at <paramref name="to"/>.
    /// </summary>
    public static bool Move(IList list, int from, int to)
    {
        if (from == to || from < 0 || to < 0 || from >= list.Count || to >= list.Count)
        {
            return false;
        }

        var item = list[from];
        list.RemoveAt(from);
        list.Insert(to, item);
        return true;
    }

    /// <summary>
    /// Moves an item from one list into another. <paramref name="to"/> may be the destination count, which appends.
    /// </summary>
    public static bool MoveAcross(IList fromList, int from, IList toList, int to)
    {
        if (ReferenceEquals(fromList, toList))
        {
            return Move(fromList, from, to);
        }

        if (from < 0 || from >= fromList.Count || to < 0 || to > toList.Count)
        {
            return false;
        }

        var item = fromList[from];
        fromList.RemoveAt(from);
        toList.Insert(to, item);
        return true;
    }
}
