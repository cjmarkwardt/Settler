namespace Settler.UI.Pause;

/// <summary>
/// The in-game pause overlay, offering Save, Options, Exit Campaign, and Exit Game.
/// </summary>
internal sealed partial class PauseMenuController : Control
{
    private Control menuRoot = null!;
    private Button resumeButton = null!;
    private Button saveButton = null!;
    private Button optionsButton = null!;
    private Button exitCampaignButton = null!;
    private Button exitGameButton = null!;
    private OptionsMenuController optionsMenu = null!;

    /// <summary>
    /// Raised when the player asks to resume gameplay.
    /// </summary>
    internal event Action? ResumeRequested;

    /// <summary>
    /// Raised when the player asks to save the campaign.
    /// </summary>
    internal event Action? SaveRequested;

    /// <summary>
    /// Raised when the player asks to exit to the main menu.
    /// </summary>
    internal event Action? ExitCampaignRequested;

    /// <summary>
    /// Raised when the player asks to quit the game entirely.
    /// </summary>
    internal event Action? ExitGameRequested;

    /// <inheritdoc />
    public override void _Ready()
    {
        menuRoot = GetNode<Control>("%MenuRoot");
        resumeButton = GetNode<Button>("%ResumeButton");
        saveButton = GetNode<Button>("%SaveButton");
        optionsButton = GetNode<Button>("%OptionsButton");
        exitCampaignButton = GetNode<Button>("%ExitCampaignButton");
        exitGameButton = GetNode<Button>("%ExitGameButton");
        optionsMenu = GetNode<OptionsMenuController>("%OptionsMenu");

        resumeButton.Pressed += () => ResumeRequested?.Invoke();
        saveButton.Pressed += () => SaveRequested?.Invoke();
        optionsButton.Pressed += OnOptionsPressed;
        exitCampaignButton.Pressed += () => ExitCampaignRequested?.Invoke();
        exitGameButton.Pressed += () => ExitGameRequested?.Invoke();
        optionsMenu.BackRequested += OnOptionsBackRequested;

        optionsMenu.Visible = false;
    }

    /// <summary>
    /// Resets the overlay back to showing the main pause button list, hiding the options screen.
    /// </summary>
    internal void ResetToMenuView()
    {
        menuRoot.Visible = true;
        optionsMenu.Visible = false;
    }

    private void OnOptionsPressed()
    {
        menuRoot.Visible = false;
        optionsMenu.Visible = true;
    }

    private void OnOptionsBackRequested()
    {
        optionsMenu.Visible = false;
        menuRoot.Visible = true;
    }
}
