namespace Settler.Save;

/// <summary>
/// A serializable snapshot of the player's position and look direction.
/// </summary>
internal sealed record PlayerTransform
{
    /// <summary>
    /// Gets the world-space X position.
    /// </summary>
    public required float PositionX { get; init; }

    /// <summary>
    /// Gets the world-space Y position.
    /// </summary>
    public required float PositionY { get; init; }

    /// <summary>
    /// Gets the world-space Z position.
    /// </summary>
    public required float PositionZ { get; init; }

    /// <summary>
    /// Gets the horizontal look rotation, in radians.
    /// </summary>
    public required float YawRadians { get; init; }

    /// <summary>
    /// Gets the vertical look rotation, in radians.
    /// </summary>
    public required float PitchRadians { get; init; }
}
