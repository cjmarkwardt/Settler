namespace Settler.Gameplay;

/// <summary>
/// Builds the visual and physical representation of a world item pickup, and exposes the icon
/// used to represent each <see cref="ItemType"/> in the UI.
/// </summary>
internal static class WorldItemPickupFactory
{
    /// <summary>
    /// The physics layer world item pickups occupy, used by the player's interaction raycast.
    /// </summary>
    internal const uint ItemCollisionLayer = 2;

    private const float LeafBaseSize = 0.18f;
    private const float RockBaseSize = 0.16f;
    private const float ScaleVarianceMin = 0.8f;
    private const float ScaleVarianceMax = 1.2f;

    private static readonly string[] LeafModelPaths =
    [
        "res://Assets/models/leaf1.glb",
        "res://Assets/models/leaf2.glb",
        "res://Assets/models/leaf3.glb",
        "res://Assets/models/leaf4.glb",
    ];

    private static readonly string[] RockModelPaths =
    [
        "res://Assets/models/rock1.glb",
        "res://Assets/models/rock2.glb",
        "res://Assets/models/rock3.glb",
        "res://Assets/models/rock4.glb",
    ];

    /// <summary>
    /// Gets the icon representing the given item type in inventory and crafting UI.
    /// </summary>
    /// <param name="itemType">The item type to look up.</param>
    /// <returns>The item's icon texture.</returns>
    internal static Texture2D GetIcon(ItemType itemType) => itemType switch
    {
        ItemType.Leaf => GD.Load<Texture2D>("res://Assets/icons/leaf.png"),
        ItemType.Rock => GD.Load<Texture2D>("res://Assets/icons/rock.png"),
        _ => throw new ArgumentOutOfRangeException(nameof(itemType)),
    };

    /// <summary>
    /// Creates a new world item pickup of the given type at the given position, using a random
    /// model variation, scale (clamped to 80%-120% of the base size), and rotation. The model is
    /// normalized by its largest axis, so it never exceeds roughly hand size in any dimension
    /// regardless of whether the source model is tall, wide, or flat.
    /// </summary>
    /// <param name="itemId">The pickup's stable identifier.</param>
    /// <param name="itemType">The kind of item this pickup grants.</param>
    /// <param name="position">The world position to place the pickup at.</param>
    /// <param name="rng">The random number generator to use for model variation.</param>
    /// <returns>The newly built, unparented pickup node.</returns>
    internal static WorldItemPickup Create(string itemId, ItemType itemType, Vector3 position, RandomNumberGenerator rng)
    {
        (string[] modelPaths, float baseSize) = itemType switch
        {
            ItemType.Leaf => (LeafModelPaths, LeafBaseSize),
            ItemType.Rock => (RockModelPaths, RockBaseSize),
            _ => throw new ArgumentOutOfRangeException(nameof(itemType)),
        };

        string modelPath = modelPaths[rng.RandiRange(0, modelPaths.Length - 1)];
        float size = baseSize * rng.RandfRange(ScaleVarianceMin, ScaleVarianceMax);

        WorldItemPickup pickup = new()
        {
            ItemId = itemId,
            ItemType = itemType,
            Position = position,
            CollisionLayer = ItemCollisionLayer,
            CollisionMask = 0,
        };
        pickup.RotateY(rng.RandfRange(0f, Mathf.Tau));

        pickup.AddChild(ModelLibrary.CreateNormalizedInstanceBySize(modelPath, size));
        pickup.AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = size + 0.15f } });

        return pickup;
    }
}
