namespace Settler.Settings;

/// <summary>
/// Gameplay-related user preferences.
/// </summary>
internal sealed record GameplaySettings
{
    /// <summary>
    /// Gets the mouse look sensitivity multiplier.
    /// </summary>
    public required float MouseSensitivity { get; init; }

    /// <summary>
    /// Gets a value indicating whether the vertical mouse look axis is inverted.
    /// </summary>
    public required bool InvertMouseY { get; init; }
}
