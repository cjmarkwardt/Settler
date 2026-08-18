namespace Settler.UI.PlayerMenu;

/// <summary>
/// The combined inventory/crafting/missions overlay. Owns the top navigation bar and switches
/// between the three panels without closing the overlay.
/// </summary>
internal sealed partial class PlayerMenuController : Control
{
    private Button inventoryTabButton = null!;
    private Button craftingTabButton = null!;
    private Button missionsTabButton = null!;

    /// <summary>
    /// Gets the currently active tab.
    /// </summary>
    internal PlayerMenuTab ActiveTab { get; private set; } = PlayerMenuTab.Inventory;

    /// <summary>
    /// Gets the inventory panel, for wiring its events from outside.
    /// </summary>
    internal InventoryPanelController InventoryPanel { get; private set; } = null!;

    /// <summary>
    /// Gets the crafting panel, for wiring its events from outside.
    /// </summary>
    internal CraftingPanelController CraftingPanel { get; private set; } = null!;

    /// <summary>
    /// Gets the missions panel.
    /// </summary>
    internal MissionsPanelController MissionsPanel { get; private set; } = null!;

    /// <inheritdoc />
    public override void _Ready()
    {
        inventoryTabButton = GetNode<Button>("%InventoryTabButton");
        craftingTabButton = GetNode<Button>("%CraftingTabButton");
        missionsTabButton = GetNode<Button>("%MissionsTabButton");
        InventoryPanel = GetNode<InventoryPanelController>("%InventoryPanel");
        CraftingPanel = GetNode<CraftingPanelController>("%CraftingPanel");
        MissionsPanel = GetNode<MissionsPanelController>("%MissionsPanel");

        GetNode<PanelContainer>("%ContentPanel").AddThemeStyleboxOverride("panel", UiStyles.CreatePanelStyle());

        inventoryTabButton.Pressed += () => SetActiveTab(PlayerMenuTab.Inventory);
        craftingTabButton.Pressed += () => SetActiveTab(PlayerMenuTab.Crafting);
        missionsTabButton.Pressed += () => SetActiveTab(PlayerMenuTab.Missions);
    }

    /// <summary>
    /// Opens the menu on the given tab, refreshing its contents.
    /// </summary>
    /// <param name="tab">The tab to show.</param>
    internal void OpenOnTab(PlayerMenuTab tab) => SetActiveTab(tab);

    /// <summary>
    /// Refreshes whichever tab is currently active.
    /// </summary>
    internal void RefreshActiveTab() => SetActiveTab(ActiveTab);

    private void SetActiveTab(PlayerMenuTab tab)
    {
        ActiveTab = tab;

        inventoryTabButton.SetPressedNoSignal(tab == PlayerMenuTab.Inventory);
        craftingTabButton.SetPressedNoSignal(tab == PlayerMenuTab.Crafting);
        missionsTabButton.SetPressedNoSignal(tab == PlayerMenuTab.Missions);

        InventoryPanel.Visible = tab == PlayerMenuTab.Inventory;
        CraftingPanel.Visible = tab == PlayerMenuTab.Crafting;
        MissionsPanel.Visible = tab == PlayerMenuTab.Missions;

        switch (tab)
        {
            case PlayerMenuTab.Inventory:
                InventoryPanel.Refresh();
                break;
            case PlayerMenuTab.Crafting:
                CraftingPanel.Refresh();
                break;
            case PlayerMenuTab.Missions:
                MissionsPanel.Refresh();
                break;
        }
    }
}
