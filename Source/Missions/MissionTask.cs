namespace Settler.Missions;

/// <summary>
/// A single sequential step within a <see cref="Mission"/>.
/// </summary>
internal sealed record MissionTask
{
    /// <summary>
    /// Gets the human-readable description shown to the player.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Gets the kind of condition that completes this task.
    /// </summary>
    public required MissionTaskKind Kind { get; init; }

    /// <summary>
    /// Gets the world-space X coordinate the player must reach or leave. Only used when
    /// <see cref="Kind"/> is <see cref="MissionTaskKind.ReachLocation"/> or
    /// <see cref="MissionTaskKind.LeaveArea"/>.
    /// </summary>
    public float TargetX { get; init; }

    /// <summary>
    /// Gets the world-space Z coordinate the player must reach or leave. Only used when
    /// <see cref="Kind"/> is <see cref="MissionTaskKind.ReachLocation"/> or
    /// <see cref="MissionTaskKind.LeaveArea"/>.
    /// </summary>
    public float TargetZ { get; init; }

    /// <summary>
    /// Gets the horizontal distance from the target within which the task is considered complete
    /// for <see cref="MissionTaskKind.ReachLocation"/>, or beyond which it is considered complete
    /// for <see cref="MissionTaskKind.LeaveArea"/>.
    /// </summary>
    public float CompletionRadius { get; init; }

    /// <summary>
    /// Gets the items and counts the player must hold. Only used when <see cref="Kind"/> is
    /// <see cref="MissionTaskKind.GatherItems"/>.
    /// </summary>
    public IReadOnlyDictionary<ItemType, int>? RequiredItems { get; init; }

    /// <summary>
    /// Gets the placeable object type the player must place. Only used when <see cref="Kind"/> is
    /// <see cref="MissionTaskKind.PlaceObject"/>.
    /// </summary>
    public string? RequiredObjectType { get; init; }
}
