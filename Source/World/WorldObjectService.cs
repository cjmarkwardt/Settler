namespace Settler.World;

/// <summary>
/// Tracks the crafted objects the player has placed in the world.
/// </summary>
internal interface IWorldObjectService
{
    /// <summary>
    /// Records a newly confirmed placement.
    /// </summary>
    /// <param name="record">The placed object's type and transform.</param>
    void RecordPlacement(PlacedObjectRecord record);

    /// <summary>
    /// Gets a value indicating whether at least one object of the given type has been placed.
    /// </summary>
    /// <param name="objectType">The placeable object type to look for.</param>
    /// <returns><see langword="true" /> if at least one has been placed.</returns>
    bool HasObjectType(string objectType);

    /// <summary>
    /// Replaces the tracked placements with previously saved ones.
    /// </summary>
    /// <param name="savedPlacements">The placements to restore.</param>
    void RestorePlacedObjects(IReadOnlyList<PlacedObjectRecord> savedPlacements);

    /// <summary>
    /// Gets a snapshot of every placement, suitable for saving.
    /// </summary>
    /// <returns>The placed object records.</returns>
    IReadOnlyList<PlacedObjectRecord> GetPlacedObjectsSnapshot();
}

/// <inheritdoc cref="IWorldObjectService" />
internal sealed class WorldObjectService : IWorldObjectService
{
    private readonly List<PlacedObjectRecord> placedObjects = [];

    /// <inheritdoc />
    public void RecordPlacement(PlacedObjectRecord record) => placedObjects.Add(record);

    /// <inheritdoc />
    public bool HasObjectType(string objectType) => placedObjects.Any(placed => placed.ObjectType == objectType);

    /// <inheritdoc />
    public void RestorePlacedObjects(IReadOnlyList<PlacedObjectRecord> savedPlacements)
    {
        placedObjects.Clear();
        placedObjects.AddRange(savedPlacements);
    }

    /// <inheritdoc />
    public IReadOnlyList<PlacedObjectRecord> GetPlacedObjectsSnapshot() => placedObjects.ToList();
}
