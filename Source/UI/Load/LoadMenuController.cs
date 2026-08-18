namespace Settler.UI.Load;

/// <summary>
/// Lists previously created campaigns, loads the one the player selects, and allows deleting
/// campaigns after confirmation.
/// </summary>
internal sealed partial class LoadMenuController : Control
{
    private ISaveService saveService = null!;
    private IGameSessionService gameSession = null!;
    private VBoxContainer campaignListContainer = null!;
    private Button backButton = null!;
    private ConfirmationDialog deleteConfirmationDialog = null!;
    private string? pendingDeleteCampaignName;

    /// <inheritdoc />
    public override void _Ready()
    {
        saveService = ServiceLocator.Provider.GetRequiredService<ISaveService>();
        gameSession = ServiceLocator.Provider.GetRequiredService<IGameSessionService>();

        campaignListContainer = GetNode<VBoxContainer>("%CampaignListContainer");
        backButton = GetNode<Button>("%BackButton");
        backButton.Pressed += () => GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");

        deleteConfirmationDialog = GetNode<ConfirmationDialog>("%DeleteConfirmationDialog");
        deleteConfirmationDialog.Confirmed += OnDeleteConfirmed;

        PopulateCampaignList();
    }

    private void PopulateCampaignList()
    {
        foreach (Node child in campaignListContainer.GetChildren())
        {
            child.QueueFree();
        }

        IReadOnlyList<string> campaigns = saveService.ListCampaigns();

        if (campaigns.Count == 0)
        {
            campaignListContainer.AddChild(new Label { Text = "No saved campaigns yet." });
            return;
        }

        foreach (string campaignName in campaigns)
        {
            campaignListContainer.AddChild(BuildCampaignRow(campaignName));
        }
    }

    private Control BuildCampaignRow(string campaignName)
    {
        HBoxContainer row = new();

        Button campaignButton = new() { Text = campaignName, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        campaignButton.Pressed += () => OnCampaignSelected(campaignName);
        row.AddChild(campaignButton);

        Button deleteButton = new() { Text = "Delete" };
        deleteButton.Pressed += () => OnDeletePressed(campaignName);
        row.AddChild(deleteButton);

        return row;
    }

    private void OnCampaignSelected(string campaignName)
    {
        gameSession.CampaignName = campaignName;
        GetTree().ChangeSceneToFile("res://Scenes/Game.tscn");
    }

    private void OnDeletePressed(string campaignName)
    {
        pendingDeleteCampaignName = campaignName;
        deleteConfirmationDialog.DialogText = $"Delete campaign \"{campaignName}\"? This cannot be undone.";
        deleteConfirmationDialog.PopupCentered();
    }

    private void OnDeleteConfirmed()
    {
        if (pendingDeleteCampaignName is null)
        {
            return;
        }

        saveService.DeleteSave(pendingDeleteCampaignName);
        pendingDeleteCampaignName = null;
        PopulateCampaignList();
    }
}
