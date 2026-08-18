namespace Settler.Gameplay;

/// <summary>
/// Manages the ghost preview and confirm/cancel flow for placing a crafted object in the world.
/// Ingredients are only consumed once placement is confirmed.
/// </summary>
internal sealed partial class PlacementController : Node3D
{
    private const float PlacementDistance = 4f;

    private ICraftingService craftingService = null!;
    private IWorldObjectService worldObjectService = null!;
    private Camera3D camera = null!;
    private Terrain terrain = null!;
    private Node3D? previewNode;
    private Recipe? activeRecipe;

    /// <summary>
    /// Gets a value indicating whether an object is currently being positioned for placement.
    /// </summary>
    internal bool IsPlacing => activeRecipe is not null;

    /// <summary>
    /// Supplies the player's camera and the terrain used to position the placement preview.
    /// </summary>
    /// <param name="playerCamera">The active first-person camera.</param>
    /// <param name="worldTerrain">The generated terrain.</param>
    internal void Initialize(Camera3D playerCamera, Terrain worldTerrain)
    {
        camera = playerCamera;
        terrain = worldTerrain;
    }

    /// <summary>
    /// Instantiates every previously placed object from a loaded save.
    /// </summary>
    /// <param name="records">The saved placements to recreate.</param>
    internal void RestoreExisting(IReadOnlyList<PlacedObjectRecord> records)
    {
        foreach (PlacedObjectRecord record in records)
        {
            SpawnFinalInstance(record);
        }
    }

    /// <summary>
    /// Begins placement for a crafted object, showing a translucent preview that follows the
    /// player's aim.
    /// </summary>
    /// <param name="recipe">The recipe whose object output is being placed.</param>
    internal void BeginPlacement(Recipe recipe)
    {
        activeRecipe = recipe;
        previewNode = PlaceableObjectFactory.Create(recipe.OutputObjectType!);
        ApplyPreviewAppearance(previewNode);
        AddChild(previewNode);
    }

    /// <summary>
    /// Cancels the in-progress placement without consuming any ingredients.
    /// </summary>
    internal void CancelPlacement()
    {
        previewNode?.QueueFree();
        previewNode = null;
        activeRecipe = null;
    }

    /// <summary>
    /// Confirms the in-progress placement: consumes the recipe's ingredients and spawns the final
    /// object at the preview's current position.
    /// </summary>
    internal void ConfirmPlacement()
    {
        if (activeRecipe is null || previewNode is null)
        {
            return;
        }

        PlacedObjectRecord record = new()
        {
            ObjectType = activeRecipe.OutputObjectType!,
            PositionX = previewNode.Position.X,
            PositionY = previewNode.Position.Y,
            PositionZ = previewNode.Position.Z,
            YawRadians = previewNode.Rotation.Y,
        };

        craftingService.ConsumeIngredients(activeRecipe);
        worldObjectService.RecordPlacement(record);

        previewNode.QueueFree();
        previewNode = null;
        activeRecipe = null;

        SpawnFinalInstance(record);
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        craftingService = ServiceLocator.Provider.GetRequiredService<ICraftingService>();
        worldObjectService = ServiceLocator.Provider.GetRequiredService<IWorldObjectService>();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (previewNode is null)
        {
            return;
        }

        Vector3 forward = -camera.GlobalTransform.Basis.Z;
        Vector3 flatForward = new Vector3(forward.X, 0, forward.Z).Normalized();
        float targetX = camera.GlobalPosition.X + (flatForward.X * PlacementDistance);
        float targetZ = camera.GlobalPosition.Z + (flatForward.Z * PlacementDistance);

        previewNode.Position = new Vector3(targetX, terrain.SampleHeight(targetX, targetZ), targetZ);
    }

    private void SpawnFinalInstance(PlacedObjectRecord record)
    {
        Node3D instance = PlaceableObjectFactory.Create(record.ObjectType);
        instance.Position = new Vector3(record.PositionX, record.PositionY, record.PositionZ);
        instance.RotateY(record.YawRadians);
        AddChild(instance);
    }

    private static void ApplyPreviewAppearance(Node3D node)
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is MeshInstance3D meshInstance)
            {
                meshInstance.SetSurfaceOverrideMaterial(0, new StandardMaterial3D
                {
                    AlbedoColor = new Color(1f, 1f, 1f, 0.5f),
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                });
            }
        }
    }
}
