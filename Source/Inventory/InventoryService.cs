namespace Settler.Inventory;

/// <summary>
/// Tracks the items the player has picked up from the world.
/// </summary>
internal interface IInventoryService
{
    /// <summary>
    /// Gets the number of items held, per <see cref="ItemType"/>.
    /// </summary>
    IReadOnlyDictionary<ItemType, int> Counts { get; }

    /// <summary>
    /// Gets a value indicating whether the world item with the given ID has already been picked up.
    /// </summary>
    /// <param name="itemId">The world item's stable identifier.</param>
    /// <returns><see langword="true" /> if it was already collected.</returns>
    bool IsCollected(string itemId);

    /// <summary>
    /// Adds one of <paramref name="type"/> to the inventory and marks <paramref name="itemId"/> as
    /// collected, unless it was already collected.
    /// </summary>
    /// <param name="itemId">The world item's stable identifier.</param>
    /// <param name="type">The kind of item collected.</param>
    void CollectItem(string itemId, ItemType type);

    /// <summary>
    /// Adds items directly to the inventory, such as a crafted item output.
    /// </summary>
    /// <param name="type">The kind of item to add.</param>
    /// <param name="count">The number of items to add.</param>
    void AddItems(ItemType type, int count);

    /// <summary>
    /// Removes items from the inventory, such as when consuming crafting ingredients. The count
    /// is clamped at zero.
    /// </summary>
    /// <param name="type">The kind of item to remove.</param>
    /// <param name="count">The number of items to remove.</param>
    void RemoveItems(ItemType type, int count);

    /// <summary>
    /// Restores previously saved inventory state.
    /// </summary>
    /// <param name="savedCounts">The item counts, keyed by <see cref="ItemType"/> name.</param>
    /// <param name="savedCollectedItemIds">The IDs of world items already picked up.</param>
    void RestoreState(IReadOnlyDictionary<string, int> savedCounts, IReadOnlyList<string> savedCollectedItemIds);

    /// <summary>
    /// Gets a snapshot of the item counts, keyed by <see cref="ItemType"/> name, suitable for saving.
    /// </summary>
    /// <returns>The counts snapshot.</returns>
    IReadOnlyDictionary<string, int> GetCountsSnapshot();

    /// <summary>
    /// Gets a snapshot of every collected world item ID, suitable for saving.
    /// </summary>
    /// <returns>The collected item IDs.</returns>
    IReadOnlyList<string> GetCollectedItemIdsSnapshot();
}

/// <inheritdoc cref="IInventoryService" />
internal sealed class InventoryService : IInventoryService
{
    private readonly Dictionary<ItemType, int> counts = [];
    private readonly HashSet<string> collectedItemIds = [];

    /// <inheritdoc />
    public IReadOnlyDictionary<ItemType, int> Counts => counts;

    /// <inheritdoc />
    public bool IsCollected(string itemId) => collectedItemIds.Contains(itemId);

    /// <inheritdoc />
    public void CollectItem(string itemId, ItemType type)
    {
        if (!collectedItemIds.Add(itemId))
        {
            return;
        }

        counts[type] = counts.GetValueOrDefault(type) + 1;
    }

    /// <inheritdoc />
    public void AddItems(ItemType type, int count) => counts[type] = counts.GetValueOrDefault(type) + count;

    /// <inheritdoc />
    public void RemoveItems(ItemType type, int count) => counts[type] = Math.Max(0, counts.GetValueOrDefault(type) - count);

    /// <inheritdoc />
    public void RestoreState(IReadOnlyDictionary<string, int> savedCounts, IReadOnlyList<string> savedCollectedItemIds)
    {
        counts.Clear();

        foreach (KeyValuePair<string, int> entry in savedCounts)
        {
            if (Enum.TryParse(entry.Key, out ItemType type))
            {
                counts[type] = entry.Value;
            }
        }

        collectedItemIds.Clear();

        foreach (string itemId in savedCollectedItemIds)
        {
            collectedItemIds.Add(itemId);
        }
    }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> GetCountsSnapshot() =>
        counts.ToDictionary(entry => entry.Key.ToString(), entry => entry.Value);

    /// <inheritdoc />
    public IReadOnlyList<string> GetCollectedItemIdsSnapshot() => collectedItemIds.ToList();
}
