namespace Settler.World;

/// <summary>
/// A serializable record of a crafted object the player has placed in the world.
/// </summary>
internal sealed record PlacedObjectRecord
{
    /// <summary>
    /// Gets the placed object's type, matching a <see cref="PlaceableObjectFactory"/> key.
    /// </summary>
    public required string ObjectType { get; init; }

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
    /// Gets the object's horizontal facing rotation, in radians.
    /// </summary>
    public required float YawRadians { get; init; }
}
