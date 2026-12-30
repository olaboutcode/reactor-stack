namespace ReactorStack.Controls.Dropdown;

/// <summary>
/// Open, close, and enabled state for the trigger and the dropped view.
/// </summary>
public sealed class DropdownContext
{
    private readonly Dropdown _dropdown;

    internal DropdownContext(Dropdown dropdown) => _dropdown = dropdown;

    /// <summary>
    /// True while the dropped view is open.
    /// </summary>
    public bool IsOpen => _dropdown.IsOpen;

    /// <summary>
    /// False when the dropdown does not take input.
    /// </summary>
    public bool Enabled => _dropdown.IsEnabled;

    /// <summary>
    /// Id of the dropped view while it is open.
    /// </summary>
    public string? PanelId => _dropdown.IsOpen ? _dropdown.PanelId : null;

    /// <summary>
    /// Opens the dropped view, or closes it when it is already open.
    /// </summary>
    public void Toggle() => _dropdown.Toggle();

    /// <summary>
    /// Opens the dropped view.
    /// </summary>
    public void Open() => _dropdown.Open();

    /// <summary>
    /// Closes the dropped view.
    /// </summary>
    public void Close() => _dropdown.Close();
}
