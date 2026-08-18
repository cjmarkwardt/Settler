namespace Settler.Missions;

/// <summary>
/// A named sequence of <see cref="MissionTask"/>s that the player completes in order.
/// </summary>
internal sealed record Mission
{
    /// <summary>
    /// Gets the mission's stable identifier, used to key saved progress.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the human-readable mission name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the mission's tasks, in completion order.
    /// </summary>
    public required IReadOnlyList<MissionTask> Tasks { get; init; }
}
