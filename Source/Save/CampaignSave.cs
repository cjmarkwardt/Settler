namespace Settler.Save;

/// <summary>
/// The single persisted save for a campaign.
/// </summary>
internal sealed record CampaignSave
{
    /// <summary>
    /// Gets the campaign's name, as chosen by the player when starting it.
    /// </summary>
    public required string CampaignName { get; init; }

    /// <summary>
    /// Gets the player's saved transform.
    /// </summary>
    public required PlayerTransform Player { get; init; }

    /// <summary>
    /// Gets the number of completed tasks per mission ID.
    /// </summary>
    public required IReadOnlyDictionary<string, int> MissionProgress { get; init; }

    /// <summary>
    /// Gets the number of items held, keyed by <see cref="ItemType"/> name.
    /// </summary>
    public required IReadOnlyDictionary<string, int> InventoryCounts { get; init; }

    /// <summary>
    /// Gets the stable IDs of every world item already picked up.
    /// </summary>
    public required IReadOnlyList<string> CollectedItemIds { get; init; }

    /// <summary>
    /// Gets the IDs of every recipe the player knows.
    /// </summary>
    public required IReadOnlyList<string> KnownRecipeIds { get; init; }

    /// <summary>
    /// Gets every crafted object the player has placed in the world.
    /// </summary>
    public required IReadOnlyList<PlacedObjectRecord> PlacedObjects { get; init; }

    /// <summary>
    /// Gets the UTC timestamp at which this save was written.
    /// </summary>
    public required DateTime SavedAtUtc { get; init; }
}
