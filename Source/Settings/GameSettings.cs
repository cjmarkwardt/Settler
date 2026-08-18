namespace Settler.Settings;

/// <summary>
/// The full set of persisted user preferences.
/// </summary>
internal sealed record GameSettings
{
    /// <summary>
    /// Gets the gameplay preferences.
    /// </summary>
    public required GameplaySettings Gameplay { get; init; }

    /// <summary>
    /// Gets the audio preferences.
    /// </summary>
    public required AudioSettings Audio { get; init; }

    /// <summary>
    /// Gets the display preferences.
    /// </summary>
    public required DisplaySettings Display { get; init; }

    /// <summary>
    /// Gets the control binding preferences.
    /// </summary>
    public required ControlsSettings Controls { get; init; }
}
