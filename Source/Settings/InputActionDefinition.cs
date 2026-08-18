namespace Settler.Settings;

/// <summary>
/// Describes a rebindable input action and its default key binding.
/// </summary>
internal sealed record InputActionDefinition
{
    /// <summary>
    /// Gets the Godot input map action name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the human-readable name shown in the controls options screen.
    /// </summary>
    public required string DisplayName { get; init; }

    /// <summary>
    /// Gets the key bound to this action by default.
    /// </summary>
    public required Key DefaultKey { get; init; }
}
