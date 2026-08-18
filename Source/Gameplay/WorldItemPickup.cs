namespace Settler.Gameplay;

/// <summary>
/// A world-space item the player can collect by looking at it and interacting.
/// </summary>
internal sealed partial class WorldItemPickup : Area3D
{
    /// <summary>
    /// Gets the item's stable identifier, used to track collection across saves.
    /// </summary>
    internal required string ItemId { get; init; }

    /// <summary>
    /// Gets the kind of item this pickup grants.
    /// </summary>
    internal required ItemType ItemType { get; init; }

    /// <summary>
    /// Adds this pickup to the player's inventory and removes it from the world.
    /// </summary>
    internal void Collect()
    {
        ServiceLocator.Provider.GetRequiredService<IInventoryService>().CollectItem(ItemId, ItemType);
        QueueFree();
    }
}
