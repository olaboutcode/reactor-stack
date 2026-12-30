namespace ReactorStack.Controls.Dropdown;

/// <summary>
/// Marks the trigger and the dropped view. Nested views lay out in the dropdown.
/// </summary>
internal sealed class DropdownScope
{
    /// <summary>
    /// The scope cascaded while a dropdown is rendering its contents.
    /// </summary>
    public static DropdownScope Active { get; } = new();

    private DropdownScope()
    {
    }
}
