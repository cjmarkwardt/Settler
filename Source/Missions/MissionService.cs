namespace Settler.Missions;

/// <summary>
/// Tracks the player's progress through <see cref="MissionCatalog.All"/>.
/// </summary>
internal interface IMissionService
{
    /// <summary>
    /// Gets the missions that still have at least one incomplete task.
    /// </summary>
    IReadOnlyList<Mission> CurrentMissions { get; }

    /// <summary>
    /// Gets the missions whose tasks are all complete.
    /// </summary>
    IReadOnlyList<Mission> CompletedMissions { get; }

    /// <summary>
    /// Raised when a task becomes visible to the player: the first task of a freshly initialized
    /// mission, or the next task after its predecessor is completed.
    /// </summary>
    event Action<Mission, MissionTask>? TaskRevealed;

    /// <summary>
    /// Gets the tasks of <paramref name="mission"/> that the player is allowed to see: every
    /// completed task, plus the current one.
    /// </summary>
    /// <param name="mission">The mission to inspect.</param>
    /// <returns>The visible tasks, in order.</returns>
    IReadOnlyList<MissionTask> GetVisibleTasks(Mission mission);

    /// <summary>
    /// Gets how many of <paramref name="mission"/>'s tasks are complete.
    /// </summary>
    /// <param name="mission">The mission to inspect.</param>
    /// <returns>The number of completed tasks.</returns>
    int GetCompletedTaskCount(Mission mission);

    /// <summary>
    /// Resets progress for a brand-new campaign and reveals the first task of every mission.
    /// </summary>
    void InitializeFreshCampaign();

    /// <summary>
    /// Restores previously saved progress without re-announcing any tasks.
    /// </summary>
    /// <param name="savedProgress">The number of completed tasks per mission ID.</param>
    void RestoreProgress(IReadOnlyDictionary<string, int> savedProgress);

    /// <summary>
    /// Gets a snapshot of the number of completed tasks per mission ID, suitable for saving.
    /// </summary>
    /// <returns>The progress snapshot.</returns>
    IReadOnlyDictionary<string, int> GetProgressSnapshot();

    /// <summary>
    /// Completes the current task of any active mission whose condition is now satisfied.
    /// </summary>
    /// <param name="playerPosition">The player's current world position.</param>
    void UpdateProgress(Vector3 playerPosition);
}

/// <inheritdoc cref="IMissionService" />
internal sealed class MissionService(IInventoryService inventoryService, IWorldObjectService worldObjectService) : IMissionService
{
    private readonly Dictionary<string, int> progress = [];

    /// <inheritdoc />
    public event Action<Mission, MissionTask>? TaskRevealed;

    /// <inheritdoc />
    public IReadOnlyList<Mission> CurrentMissions =>
        MissionCatalog.All.Where(mission => GetCompletedTaskCount(mission) < mission.Tasks.Count).ToList();

    /// <inheritdoc />
    public IReadOnlyList<Mission> CompletedMissions =>
        MissionCatalog.All.Where(mission => GetCompletedTaskCount(mission) >= mission.Tasks.Count).ToList();

    /// <inheritdoc />
    public IReadOnlyList<MissionTask> GetVisibleTasks(Mission mission)
    {
        int visibleCount = Math.Min(GetCompletedTaskCount(mission) + 1, mission.Tasks.Count);
        return mission.Tasks.Take(visibleCount).ToList();
    }

    /// <inheritdoc />
    public int GetCompletedTaskCount(Mission mission) => progress.GetValueOrDefault(mission.Id);

    /// <inheritdoc />
    public void InitializeFreshCampaign()
    {
        progress.Clear();

        foreach (Mission mission in MissionCatalog.All)
        {
            progress[mission.Id] = 0;

            if (mission.Tasks.Count > 0)
            {
                TaskRevealed?.Invoke(mission, mission.Tasks[0]);
            }
        }
    }

    /// <inheritdoc />
    public void RestoreProgress(IReadOnlyDictionary<string, int> savedProgress)
    {
        progress.Clear();

        foreach (Mission mission in MissionCatalog.All)
        {
            progress[mission.Id] = savedProgress.GetValueOrDefault(mission.Id);
        }
    }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> GetProgressSnapshot() => new Dictionary<string, int>(progress);

    /// <inheritdoc />
    public void UpdateProgress(Vector3 playerPosition)
    {
        foreach (Mission mission in CurrentMissions)
        {
            MissionTask currentTask = mission.Tasks[GetCompletedTaskCount(mission)];

            if (IsTaskSatisfied(currentTask, playerPosition))
            {
                CompleteCurrentTask(mission);
            }
        }
    }

    private bool IsTaskSatisfied(MissionTask task, Vector3 playerPosition) => task.Kind switch
    {
        MissionTaskKind.ReachLocation => IsWithinRadius(task, playerPosition),
        MissionTaskKind.LeaveArea => !IsWithinRadius(task, playerPosition),
        MissionTaskKind.GatherItems => HasRequiredItems(task),
        MissionTaskKind.PlaceObject => task.RequiredObjectType is not null && worldObjectService.HasObjectType(task.RequiredObjectType),
        _ => false,
    };

    private static bool IsWithinRadius(MissionTask task, Vector3 playerPosition)
    {
        Vector2 offset = new(playerPosition.X - task.TargetX, playerPosition.Z - task.TargetZ);
        return offset.Length() <= task.CompletionRadius;
    }

    private bool HasRequiredItems(MissionTask task) =>
        task.RequiredItems is not null
        && task.RequiredItems.All(required => inventoryService.Counts.GetValueOrDefault(required.Key) >= required.Value);

    private void CompleteCurrentTask(Mission mission)
    {
        int newCompletedCount = GetCompletedTaskCount(mission) + 1;
        progress[mission.Id] = newCompletedCount;

        if (newCompletedCount < mission.Tasks.Count)
        {
            TaskRevealed?.Invoke(mission, mission.Tasks[newCompletedCount]);
        }
    }
}
