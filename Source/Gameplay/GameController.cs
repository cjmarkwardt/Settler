namespace Settler.Gameplay;

/// <summary>
/// Owns the active campaign's game world: restoring or initializing the save, periodically
/// autosaving, and handling the pause menu and the combined player menu overlay.
/// </summary>
internal sealed partial class GameController : Node3D
{
    private const double AutosaveIntervalSeconds = 60d;

    private ISaveService saveService = null!;
    private IMissionService missionService = null!;
    private IInventoryService inventoryService = null!;
    private ICraftingService craftingService = null!;
    private IWorldObjectService worldObjectService = null!;
    private FirstPersonController player = null!;
    private PauseMenuController pauseMenu = null!;
    private PlayerMenuController playerMenu = null!;
    private MissionPopupController missionPopup = null!;
    private CompassController compass = null!;
    private InteractionPromptController interactionPrompt = null!;
    private Terrain terrain = null!;
    private WorldProps worldProps = null!;
    private PlacementController placementController = null!;
    private Timer autosaveTimer = null!;
    private string campaignName = string.Empty;
    private OverlayKind openOverlay = OverlayKind.None;

    private enum OverlayKind
    {
        None,
        Pause,
        Menu,
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        saveService = ServiceLocator.Provider.GetRequiredService<ISaveService>();
        missionService = ServiceLocator.Provider.GetRequiredService<IMissionService>();
        inventoryService = ServiceLocator.Provider.GetRequiredService<IInventoryService>();
        craftingService = ServiceLocator.Provider.GetRequiredService<ICraftingService>();
        worldObjectService = ServiceLocator.Provider.GetRequiredService<IWorldObjectService>();
        IGameSessionService gameSession = ServiceLocator.Provider.GetRequiredService<IGameSessionService>();

        campaignName = gameSession.CampaignName ?? throw new InvalidOperationException("No campaign is active.");

        player = GetNode<FirstPersonController>("%Player");
        pauseMenu = GetNode<PauseMenuController>("%PauseMenu");
        playerMenu = GetNode<PlayerMenuController>("%PlayerMenu");
        missionPopup = GetNode<MissionPopupController>("%MissionPopup");
        compass = GetNode<CompassController>("%Compass");
        interactionPrompt = GetNode<InteractionPromptController>("%InteractionPrompt");
        terrain = GetNode<Terrain>("%Terrain");
        worldProps = GetNode<WorldProps>("%WorldProps");
        placementController = GetNode<PlacementController>("%PlacementController");
        autosaveTimer = GetNode<Timer>("%AutosaveTimer");

        placementController.Initialize(player.Camera, terrain);
        compass.Initialize(player);

        pauseMenu.ResumeRequested += () => SetOverlay(OverlayKind.None);
        pauseMenu.SaveRequested += () => saveService.Save(BuildSave());
        pauseMenu.ExitCampaignRequested += OnExitCampaignRequested;
        pauseMenu.ExitGameRequested += OnExitGameRequested;
        playerMenu.CraftingPanel.PlacementRequested += OnPlacementRequested;
        playerMenu.InventoryPanel.DropRequested += OnDropItem;
        playerMenu.InventoryPanel.DestroyRequested += OnDestroyItem;
        missionService.TaskRevealed += (mission, task) => missionPopup.ShowTask(mission.Name, task.Description);

        autosaveTimer.WaitTime = AutosaveIntervalSeconds;
        autosaveTimer.Timeout += () => saveService.Save(BuildSave());

        RestoreOrInitializeCampaign();
        worldProps.Generate();

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        missionService.UpdateProgress(player.Position);
        interactionPrompt.SetLookingAtPickup(!placementController.IsPlacing && player.LookedAtPickup is not null);
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (placementController.IsPlacing)
        {
            if (@event.IsActionPressed("interact"))
            {
                placementController.ConfirmPlacement();
                GetViewport().SetInputAsHandled();
            }
            else if (@event.IsActionPressed("pause"))
            {
                placementController.CancelPlacement();
                GetViewport().SetInputAsHandled();
            }

            return;
        }

        if (@event.IsActionPressed("pause"))
        {
            SetOverlay(openOverlay == OverlayKind.None ? OverlayKind.Pause : OverlayKind.None);
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("missions") && openOverlay is OverlayKind.None or OverlayKind.Menu)
        {
            ToggleMenuTab(PlayerMenuTab.Missions);
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("inventory") && openOverlay is OverlayKind.None or OverlayKind.Menu)
        {
            ToggleMenuTab(PlayerMenuTab.Inventory);
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("crafting") && openOverlay is OverlayKind.None or OverlayKind.Menu)
        {
            ToggleMenuTab(PlayerMenuTab.Crafting);
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("interact") && openOverlay == OverlayKind.None)
        {
            player.TryInteract();
            GetViewport().SetInputAsHandled();
        }
    }

    private void ToggleMenuTab(PlayerMenuTab tab)
    {
        if (openOverlay == OverlayKind.Menu && playerMenu.ActiveTab == tab)
        {
            SetOverlay(OverlayKind.None);
            return;
        }

        playerMenu.OpenOnTab(tab);
        SetOverlay(OverlayKind.Menu);
    }

    private void RestoreOrInitializeCampaign()
    {
        CampaignSave? save = saveService.Load(campaignName);

        if (save is not null)
        {
            player.Position = new Vector3(save.Player.PositionX, save.Player.PositionY, save.Player.PositionZ);
            player.Yaw = save.Player.YawRadians;
            player.Pitch = save.Player.PitchRadians;
            missionService.RestoreProgress(save.MissionProgress);
            inventoryService.RestoreState(save.InventoryCounts, save.CollectedItemIds);
            craftingService.RestoreKnownRecipes(save.KnownRecipeIds);
            worldObjectService.RestorePlacedObjects(save.PlacedObjects);
            placementController.RestoreExisting(save.PlacedObjects);
        }
        else
        {
            player.Position = new Vector3(0, terrain.SampleHeight(0, 0) + 1f, 0);
            missionService.InitializeFreshCampaign();
            craftingService.InitializeFreshCampaign();
            saveService.Save(BuildSave());
        }
    }

    private CampaignSave BuildSave() => new()
    {
        CampaignName = campaignName,
        Player = new PlayerTransform
        {
            PositionX = player.Position.X,
            PositionY = player.Position.Y,
            PositionZ = player.Position.Z,
            YawRadians = player.Yaw,
            PitchRadians = player.Pitch,
        },
        MissionProgress = missionService.GetProgressSnapshot(),
        InventoryCounts = inventoryService.GetCountsSnapshot(),
        CollectedItemIds = inventoryService.GetCollectedItemIdsSnapshot(),
        KnownRecipeIds = craftingService.GetKnownRecipeIdsSnapshot(),
        PlacedObjects = worldObjectService.GetPlacedObjectsSnapshot(),
        SavedAtUtc = DateTime.UtcNow,
    };

    private void OnPlacementRequested(Recipe recipe)
    {
        SetOverlay(OverlayKind.None);
        placementController.BeginPlacement(recipe);
    }

    private void OnDropItem(ItemType itemType)
    {
        int count = inventoryService.Counts.GetValueOrDefault(itemType);

        if (count <= 0)
        {
            return;
        }

        inventoryService.RemoveItems(itemType, count);
        SpawnDroppedItems(itemType, count);
        playerMenu.RefreshActiveTab();
    }

    private void OnDestroyItem(ItemType itemType)
    {
        int count = inventoryService.Counts.GetValueOrDefault(itemType);
        inventoryService.RemoveItems(itemType, count);
        playerMenu.RefreshActiveTab();
    }

    private void SpawnDroppedItems(ItemType itemType, int count)
    {
        RandomNumberGenerator rng = new();

        for (int index = 0; index < count; index++)
        {
            float angle = rng.RandfRange(0f, Mathf.Tau);
            float radius = rng.RandfRange(1f, 2.5f);
            float x = player.Position.X + (Mathf.Cos(angle) * radius);
            float z = player.Position.Z + (Mathf.Sin(angle) * radius);
            float y = terrain.SampleHeight(x, z);

            worldProps.AddChild(WorldItemPickupFactory.Create($"dropped_{Guid.NewGuid()}", itemType, new Vector3(x, y, z), rng));
        }
    }

    private void OnExitCampaignRequested()
    {
        saveService.Save(BuildSave());
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");
    }

    private void OnExitGameRequested()
    {
        saveService.Save(BuildSave());
        GetTree().Quit();
    }

    private void SetOverlay(OverlayKind overlay)
    {
        openOverlay = overlay;

        pauseMenu.Visible = overlay == OverlayKind.Pause;
        playerMenu.Visible = overlay == OverlayKind.Menu;

        if (overlay == OverlayKind.Pause)
        {
            pauseMenu.ResetToMenuView();
        }

        bool paused = overlay != OverlayKind.None;
        player.InputEnabled = !paused;
        Input.MouseMode = paused ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        GetTree().Paused = paused;
    }
}
