namespace Settler.Settings;

/// <summary>
/// Rebindable input control user preferences.
/// </summary>
internal sealed record ControlsSettings
{
    /// <summary>
    /// Gets the mapping of input action name to bound <see cref="Key"/> value (as its integer code).
    /// </summary>
    public required IReadOnlyDictionary<string, int> ActionBindings { get; init; }
}
