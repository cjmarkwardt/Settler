namespace Settler.Settings;

/// <summary>
/// The set of input actions that can be rebound from the controls options screen.
/// </summary>
internal static class InputActions
{
    /// <summary>
    /// Gets the rebindable input action definitions, in display order.
    /// </summary>
    internal static IReadOnlyList<InputActionDefinition> Remappable { get; } =
    [
        new InputActionDefinition { Name = "move_forward", DisplayName = "Move Forward", DefaultKey = Key.W },
        new InputActionDefinition { Name = "move_back", DisplayName = "Move Back", DefaultKey = Key.S },
        new InputActionDefinition { Name = "move_left", DisplayName = "Move Left", DefaultKey = Key.A },
        new InputActionDefinition { Name = "move_right", DisplayName = "Move Right", DefaultKey = Key.D },
        new InputActionDefinition { Name = "jump", DisplayName = "Jump", DefaultKey = Key.Space },
        new InputActionDefinition { Name = "interact", DisplayName = "Interact", DefaultKey = Key.F },
        new InputActionDefinition { Name = "missions", DisplayName = "Missions", DefaultKey = Key.L },
        new InputActionDefinition { Name = "inventory", DisplayName = "Inventory", DefaultKey = Key.I },
        new InputActionDefinition { Name = "crafting", DisplayName = "Crafting", DefaultKey = Key.U },
        new InputActionDefinition { Name = "pause", DisplayName = "Pause", DefaultKey = Key.Escape },
    ];
}
