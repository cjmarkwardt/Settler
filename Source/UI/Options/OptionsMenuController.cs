namespace Settler.UI.Options;

/// <summary>
/// The Gameplay/Audio/Display/Controls options screen. Reused as an overlay from both the
/// main menu and the in-game pause menu.
/// </summary>
internal sealed partial class OptionsMenuController : Control
{
    private static readonly (int Width, int Height)[] Resolutions =
    [
        (1280, 720),
        (1366, 768),
        (1600, 900),
        (1920, 1080),
        (2560, 1440),
    ];

    private readonly Dictionary<string, Button> bindingButtons = [];

    private ISettingsService settingsService = null!;
    private HSlider mouseSensitivitySlider = null!;
    private CheckButton invertMouseYCheck = null!;
    private HSlider masterVolumeSlider = null!;
    private HSlider musicVolumeSlider = null!;
    private HSlider sfxVolumeSlider = null!;
    private CheckButton fullscreenCheck = null!;
    private OptionButton resolutionOption = null!;
    private CheckButton vSyncCheck = null!;
    private VBoxContainer controlsBindingsContainer = null!;
    private Button backButton = null!;
    private Dictionary<string, int> pendingBindings = [];
    private string? listeningForAction;

    /// <summary>
    /// Raised when the player asks to leave the options screen.
    /// </summary>
    internal event Action? BackRequested;

    /// <inheritdoc />
    public override void _Ready()
    {
        settingsService = ServiceLocator.Provider.GetRequiredService<ISettingsService>();

        mouseSensitivitySlider = GetNode<HSlider>("%MouseSensitivitySlider");
        invertMouseYCheck = GetNode<CheckButton>("%InvertMouseYCheck");
        masterVolumeSlider = GetNode<HSlider>("%MasterVolumeSlider");
        musicVolumeSlider = GetNode<HSlider>("%MusicVolumeSlider");
        sfxVolumeSlider = GetNode<HSlider>("%SfxVolumeSlider");
        fullscreenCheck = GetNode<CheckButton>("%FullscreenCheck");
        resolutionOption = GetNode<OptionButton>("%ResolutionOption");
        vSyncCheck = GetNode<CheckButton>("%VSyncCheck");
        controlsBindingsContainer = GetNode<VBoxContainer>("%ControlsBindingsContainer");
        backButton = GetNode<Button>("%BackButton");

        foreach ((int width, int height) in Resolutions)
        {
            resolutionOption.AddItem($"{width} x {height}");
        }

        backButton.Pressed += () => BackRequested?.Invoke();
        mouseSensitivitySlider.ValueChanged += _ => OnLiveChange();
        mouseSensitivitySlider.DragEnded += _ => OnCommit();
        masterVolumeSlider.ValueChanged += _ => OnLiveChange();
        masterVolumeSlider.DragEnded += _ => OnCommit();
        musicVolumeSlider.ValueChanged += _ => OnLiveChange();
        musicVolumeSlider.DragEnded += _ => OnCommit();
        sfxVolumeSlider.ValueChanged += _ => OnLiveChange();
        sfxVolumeSlider.DragEnded += _ => OnCommit();
        invertMouseYCheck.Toggled += _ => OnCommit();
        fullscreenCheck.Toggled += _ => OnCommit();
        resolutionOption.ItemSelected += _ => OnCommit();
        vSyncCheck.Toggled += _ => OnCommit();

        BuildControlsBindingRows();
        RefreshFromSettings();
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (listeningForAction is null || @event is not InputEventKey { Pressed: true, Echo: false } keyEvent)
        {
            return;
        }

        pendingBindings[listeningForAction] = (int)keyEvent.Keycode;
        UpdateBindingButtonText(listeningForAction);
        listeningForAction = null;
        OnCommit();
        GetViewport().SetInputAsHandled();
    }

    private void RefreshFromSettings()
    {
        GameSettings settings = settingsService.Current;

        mouseSensitivitySlider.SetValueNoSignal(settings.Gameplay.MouseSensitivity);
        invertMouseYCheck.SetPressedNoSignal(settings.Gameplay.InvertMouseY);
        masterVolumeSlider.SetValueNoSignal(settings.Audio.MasterVolume);
        musicVolumeSlider.SetValueNoSignal(settings.Audio.MusicVolume);
        sfxVolumeSlider.SetValueNoSignal(settings.Audio.SfxVolume);
        fullscreenCheck.SetPressedNoSignal(settings.Display.Fullscreen);
        vSyncCheck.SetPressedNoSignal(settings.Display.VerticalSync);

        int resolutionIndex = Array.FindIndex(
            Resolutions,
            resolution => resolution.Width == settings.Display.ResolutionWidth && resolution.Height == settings.Display.ResolutionHeight);
        resolutionOption.Select(Math.Max(resolutionIndex, 0));

        pendingBindings = new Dictionary<string, int>(settings.Controls.ActionBindings);

        foreach (InputActionDefinition action in InputActions.Remappable)
        {
            UpdateBindingButtonText(action.Name);
        }
    }

    private void BuildControlsBindingRows()
    {
        foreach (InputActionDefinition action in InputActions.Remappable)
        {
            HBoxContainer row = new();
            Label label = new() { Text = action.DisplayName, CustomMinimumSize = new Vector2(160, 0) };
            Button rebindButton = new();
            rebindButton.Pressed += () => OnRebindPressed(action.Name);

            row.AddChild(label);
            row.AddChild(rebindButton);
            controlsBindingsContainer.AddChild(row);

            bindingButtons[action.Name] = rebindButton;
        }
    }

    private void OnRebindPressed(string actionName)
    {
        listeningForAction = actionName;
        bindingButtons[actionName].Text = "Press any key...";
    }

    private void UpdateBindingButtonText(string actionName)
    {
        int keyCode = pendingBindings.TryGetValue(actionName, out int boundKeyCode) ? boundKeyCode : 0;
        bindingButtons[actionName].Text = OS.GetKeycodeString((Key)keyCode);
    }

    private void OnLiveChange()
    {
        settingsService.Update(BuildSettingsFromUi());
        settingsService.Apply();
    }

    private void OnCommit()
    {
        OnLiveChange();
        settingsService.Save();
    }

    private GameSettings BuildSettingsFromUi()
    {
        (int width, int height) = Resolutions[Math.Max(resolutionOption.Selected, 0)];

        return new GameSettings
        {
            Gameplay = new GameplaySettings
            {
                MouseSensitivity = (float)mouseSensitivitySlider.Value,
                InvertMouseY = invertMouseYCheck.ButtonPressed,
            },
            Audio = new AudioSettings
            {
                MasterVolume = (float)masterVolumeSlider.Value,
                MusicVolume = (float)musicVolumeSlider.Value,
                SfxVolume = (float)sfxVolumeSlider.Value,
            },
            Display = new DisplaySettings
            {
                Fullscreen = fullscreenCheck.ButtonPressed,
                ResolutionWidth = width,
                ResolutionHeight = height,
                VerticalSync = vSyncCheck.ButtonPressed,
            },
            Controls = new ControlsSettings { ActionBindings = new Dictionary<string, int>(pendingBindings) },
        };
    }
}
