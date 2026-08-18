namespace Settler.Missions;

/// <summary>
/// The kind of condition that completes a <see cref="MissionTask"/>.
/// </summary>
internal enum MissionTaskKind
{
    /// <summary>
    /// Completed when the player is within range of a target location.
    /// </summary>
    ReachLocation,

    /// <summary>
    /// Completed when the player is beyond range of a target location.
    /// </summary>
    LeaveArea,

    /// <summary>
    /// Completed when the player's inventory holds enough of the required items.
    /// </summary>
    GatherItems,

    /// <summary>
    /// Completed when the player has placed the required object in the world.
    /// </summary>
    PlaceObject,
}
