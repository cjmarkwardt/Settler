namespace Settler.UI.MainMenu;

/// <summary>
/// The title screen, offering Start, Load, Options, and Exit.
/// </summary>
internal sealed partial class MainMenuController : Control
{
    private ISaveService saveService = null!;
    private IGameSessionService gameSession = null!;

    private Button startButton = null!;
    private Button loadButton = null!;
    private Button optionsButton = null!;
    private Button exitButton = null!;
    private OptionsMenuController optionsMenu = null!;
    private Window newCampaignDialog = null!;
    private LineEdit campaignNameEdit = null!;
    private Button newCampaignConfirmButton = null!;
    private Button newCampaignCancelButton = null!;
    private Label newCampaignErrorLabel = null!;

    /// <inheritdoc />
    public override void _Ready()
    {
        saveService = ServiceLocator.Provider.GetRequiredService<ISaveService>();
        gameSession = ServiceLocator.Provider.GetRequiredService<IGameSessionService>();

        startButton = GetNode<Button>("%StartButton");
        loadButton = GetNode<Button>("%LoadButton");
        optionsButton = GetNode<Button>("%OptionsButton");
        exitButton = GetNode<Button>("%ExitButton");
        optionsMenu = GetNode<OptionsMenuController>("%OptionsMenu");
        newCampaignDialog = GetNode<Window>("%NewCampaignDialog");
        campaignNameEdit = GetNode<LineEdit>("%CampaignNameEdit");
        newCampaignConfirmButton = GetNode<Button>("%NewCampaignConfirmButton");
        newCampaignCancelButton = GetNode<Button>("%NewCampaignCancelButton");
        newCampaignErrorLabel = GetNode<Label>("%NewCampaignErrorLabel");

        startButton.Pressed += OnStartPressed;
        loadButton.Pressed += () => GetTree().ChangeSceneToFile("res://Scenes/LoadMenu.tscn");
        optionsButton.Pressed += OnOptionsPressed;
        exitButton.Pressed += () => GetTree().Quit();
        newCampaignConfirmButton.Pressed += OnNewCampaignConfirmPressed;
        newCampaignCancelButton.Pressed += () => newCampaignDialog.Visible = false;
        optionsMenu.BackRequested += OnOptionsBackRequested;

        optionsMenu.Visible = false;
        newCampaignDialog.Visible = false;
        newCampaignErrorLabel.Visible = false;
    }

    private void OnStartPressed()
    {
        campaignNameEdit.Text = string.Empty;
        newCampaignErrorLabel.Visible = false;
        newCampaignDialog.Visible = true;
        campaignNameEdit.GrabFocus();
    }

    private void OnOptionsPressed()
    {
        SetMenuButtonsVisible(false);
        optionsMenu.Visible = true;
    }

    private void OnOptionsBackRequested()
    {
        optionsMenu.Visible = false;
        SetMenuButtonsVisible(true);
    }

    private void SetMenuButtonsVisible(bool visible)
    {
        startButton.Visible = visible;
        loadButton.Visible = visible;
        optionsButton.Visible = visible;
        exitButton.Visible = visible;
    }

    private void OnNewCampaignConfirmPressed()
    {
        string campaignName = campaignNameEdit.Text.Trim();

        if (campaignName.Length == 0)
        {
            ShowNewCampaignError("Enter a campaign name.");
            return;
        }

        if (saveService.Load(campaignName) is not null)
        {
            ShowNewCampaignError("A campaign with that name already exists.");
            return;
        }

        gameSession.CampaignName = campaignName;
        GetTree().ChangeSceneToFile("res://Scenes/Game.tscn");
    }

    private void ShowNewCampaignError(string message)
    {
        newCampaignErrorLabel.Text = message;
        newCampaignErrorLabel.Visible = true;
    }
}
