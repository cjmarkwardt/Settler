namespace Settler.Settings;

/// <summary>
/// Display and window user preferences.
/// </summary>
internal sealed record DisplaySettings
{
    /// <summary>
    /// Gets a value indicating whether the window runs in fullscreen mode.
    /// </summary>
    public required bool Fullscreen { get; init; }

    /// <summary>
    /// Gets the windowed mode resolution width, in pixels.
    /// </summary>
    public required int ResolutionWidth { get; init; }

    /// <summary>
    /// Gets the windowed mode resolution height, in pixels.
    /// </summary>
    public required int ResolutionHeight { get; init; }

    /// <summary>
    /// Gets a value indicating whether vertical sync is enabled.
    /// </summary>
    public required bool VerticalSync { get; init; }
}
