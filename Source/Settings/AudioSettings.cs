namespace Settler.Settings;

/// <summary>
/// Audio volume user preferences.
/// </summary>
internal sealed record AudioSettings
{
    /// <summary>
    /// Gets the linear master volume, from 0 (silent) to 1 (full volume).
    /// </summary>
    public required float MasterVolume { get; init; }

    /// <summary>
    /// Gets the linear music bus volume, from 0 (silent) to 1 (full volume).
    /// </summary>
    public required float MusicVolume { get; init; }

    /// <summary>
    /// Gets the linear sound effects bus volume, from 0 (silent) to 1 (full volume).
    /// </summary>
    public required float SfxVolume { get; init; }
}
