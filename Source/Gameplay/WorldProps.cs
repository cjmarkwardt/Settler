namespace Settler.Gameplay;

/// <summary>
/// Scatters trees and boulders across the terrain, each surrounded by pickupable leaves or
/// rocks. Placement is deterministic so the world layout stays identical across sessions.
/// </summary>
internal sealed partial class WorldProps : Node3D
{
    private const int TreeCount = 300;
    private const int BoulderCount = 50;
    private const int LeavesPerTree = 4;
    private const int RocksPerBoulder = 3;
    private const float ScatterRadius = 140f;
    private const float SpawnExclusionRadius = 16f;
    private const float BoulderDirtPatchMargin = 2f;
    private const ulong PlacementSeed = 20260817UL;

    private const float TreeBaseHeight = 3.2f;
    private const float BoulderBaseHeight = 1.6f;
    private const float ScaleVarianceMin = 0.8f;
    private const float ScaleVarianceMax = 1.2f;

    private static readonly string[] TreeModelPaths =
    [
        "res://Assets/models/tree1.glb",
        "res://Assets/models/tree2.glb",
        "res://Assets/models/tree3.glb",
        "res://Assets/models/tree4.glb",
        "res://Assets/models/tree5.glb",
    ];

    private static readonly string[] BoulderModelPaths =
    [
        "res://Assets/models/boulder1.glb",
        "res://Assets/models/boulder2.glb",
        "res://Assets/models/boulder3.glb",
        "res://Assets/models/boulder4.glb",
        "res://Assets/models/boulder5.glb",
    ];

    private Terrain terrain = null!;
    private IInventoryService inventoryService = null!;

    /// <summary>
    /// Generates the trees, boulders, and pickupable items across the terrain. Items already
    /// marked as collected in <see cref="IInventoryService"/> are skipped.
    /// </summary>
    internal void Generate()
    {
        terrain = GetNode<Terrain>("%Terrain");
        inventoryService = ServiceLocator.Provider.GetRequiredService<IInventoryService>();

        RandomNumberGenerator rng = new() { Seed = PlacementSeed };

        for (int index = 0; index < TreeCount; index++)
        {
            SpawnTree(RandomGroundPosition(rng), index, rng);
        }

        for (int index = 0; index < BoulderCount; index++)
        {
            SpawnBoulder(RandomGroundPosition(rng), index, rng);
        }

        terrain.FinalizeBlendMap();
    }

    private Vector3 RandomGroundPosition(RandomNumberGenerator rng)
    {
        float x;
        float z;

        do
        {
            x = rng.RandfRange(-ScatterRadius, ScatterRadius);
            z = rng.RandfRange(-ScatterRadius, ScatterRadius);
        }
        while (new Vector2(x, z).Length() < SpawnExclusionRadius);

        return new Vector3(x, terrain.SampleHeight(x, z), z);
    }

    private void SpawnTree(Vector3 position, int index, RandomNumberGenerator rng)
    {
        float height = TreeBaseHeight * rng.RandfRange(ScaleVarianceMin, ScaleVarianceMax);
        string modelPath = TreeModelPaths[rng.RandiRange(0, TreeModelPaths.Length - 1)];

        StaticBody3D tree = new() { Position = position };
        tree.RotateY(rng.RandfRange(0f, Mathf.Tau));

        tree.AddChild(ModelLibrary.CreateNormalizedInstance(modelPath, height));

        float trunkRadius = height * 0.08f;
        tree.AddChild(new CollisionShape3D
        {
            Shape = new CylinderShape3D { Radius = trunkRadius, Height = height },
            Position = new Vector3(0, height / 2f, 0),
        });

        AddChild(tree);

        for (int leafIndex = 0; leafIndex < LeavesPerTree; leafIndex++)
        {
            SpawnPickupAround($"leaf_{index}_{leafIndex}", ItemType.Leaf, position, 0.8f, 2.2f, rng);
        }
    }

    private void SpawnBoulder(Vector3 position, int index, RandomNumberGenerator rng)
    {
        float height = BoulderBaseHeight * rng.RandfRange(ScaleVarianceMin, ScaleVarianceMax);
        string modelPath = BoulderModelPaths[rng.RandiRange(0, BoulderModelPaths.Length - 1)];

        StaticBody3D boulder = new() { Position = position };
        boulder.RotateY(rng.RandfRange(0f, Mathf.Tau));

        boulder.AddChild(ModelLibrary.CreateNormalizedInstance(modelPath, height));

        float radius = height / 2f;
        boulder.AddChild(new CollisionShape3D
        {
            Shape = new SphereShape3D { Radius = radius },
            Position = new Vector3(0, radius, 0),
        });

        AddChild(boulder);
        terrain.PaintDirtPatch(position, radius + BoulderDirtPatchMargin);

        for (int rockIndex = 0; rockIndex < RocksPerBoulder; rockIndex++)
        {
            SpawnPickupAround($"rock_{index}_{rockIndex}", ItemType.Rock, position, radius + 0.6f, radius + 1.6f, rng);
        }
    }

    private void SpawnPickupAround(string itemId, ItemType itemType, Vector3 center, float minRadius, float maxRadius, RandomNumberGenerator rng)
    {
        if (inventoryService.IsCollected(itemId))
        {
            return;
        }

        float angle = rng.RandfRange(0f, Mathf.Tau);
        float radius = rng.RandfRange(minRadius, maxRadius);
        float x = center.X + (Mathf.Cos(angle) * radius);
        float z = center.Z + (Mathf.Sin(angle) * radius);
        float y = terrain.SampleHeight(x, z);

        AddChild(WorldItemPickupFactory.Create(itemId, itemType, new Vector3(x, y, z), rng));
    }
}
