namespace Settler.Settings;

/// <summary>
/// Loads, persists, and applies the user's <see cref="GameSettings"/>.
/// </summary>
internal interface ISettingsService
{
    /// <summary>
    /// Gets the currently active settings.
    /// </summary>
    GameSettings Current { get; }

    /// <summary>
    /// Pushes <see cref="Current"/> into the running engine (input map, audio buses, and display).
    /// </summary>
    void Apply();

    /// <summary>
    /// Persists <see cref="Current"/> to disk.
    /// </summary>
    void Save();

    /// <summary>
    /// Replaces <see cref="Current"/> in memory, without persisting it.
    /// </summary>
    /// <param name="settings">The settings to make current.</param>
    void Update(GameSettings settings);
}

/// <inheritdoc cref="ISettingsService" />
internal sealed class SettingsService : ISettingsService
{
    private const string SettingsFilePath = "user://settings.json";

    private GameSettings current;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsService"/> class, loading any
    /// previously persisted settings from disk.
    /// </summary>
    public SettingsService()
    {
        current = LoadFromDisk();
    }

    /// <inheritdoc />
    public GameSettings Current => current;

    /// <inheritdoc />
    public void Apply()
    {
        ApplyInputBindings();
        ApplyAudioBuses();
        ApplyDisplay();
    }

    /// <inheritdoc />
    public void Save()
    {
        using Godot.FileAccess file = Godot.FileAccess.Open(SettingsFilePath, Godot.FileAccess.ModeFlags.Write);
        file.StoreString(JsonSerializer.Serialize(current));
    }

    /// <inheritdoc />
    public void Update(GameSettings settings) => current = settings;

    private static GameSettings LoadFromDisk()
    {
        if (!Godot.FileAccess.FileExists(SettingsFilePath))
        {
            return CreateDefault();
        }

        using Godot.FileAccess file = Godot.FileAccess.Open(SettingsFilePath, Godot.FileAccess.ModeFlags.Read);
        string json = file.GetAsText();

        try
        {
            return JsonSerializer.Deserialize<GameSettings>(json) ?? CreateDefault();
        }
        catch (JsonException)
        {
            return CreateDefault();
        }
    }

    private static GameSettings CreateDefault() => new()
    {
        Gameplay = new GameplaySettings { MouseSensitivity = 1f, InvertMouseY = false },
        Audio = new AudioSettings { MasterVolume = 1f, MusicVolume = 1f, SfxVolume = 1f },
        Display = new DisplaySettings { Fullscreen = false, ResolutionWidth = 1280, ResolutionHeight = 720, VerticalSync = true },
        Controls = new ControlsSettings { ActionBindings = CreateDefaultBindings() },
    };

    private static IReadOnlyDictionary<string, int> CreateDefaultBindings() =>
        InputActions.Remappable.ToDictionary(action => action.Name, action => (int)action.DefaultKey);

    private void ApplyInputBindings()
    {
        foreach (InputActionDefinition action in InputActions.Remappable)
        {
            if (!InputMap.HasAction(action.Name))
            {
                InputMap.AddAction(action.Name);
            }

            InputMap.ActionEraseEvents(action.Name);

            int keyCode = current.Controls.ActionBindings.TryGetValue(action.Name, out int boundKeyCode)
                ? boundKeyCode
                : (int)action.DefaultKey;

            InputMap.ActionAddEvent(action.Name, new InputEventKey { Keycode = (Key)keyCode });
        }
    }

    private void ApplyAudioBuses()
    {
        SetBusVolume("Master", current.Audio.MasterVolume);
        SetBusVolume("Music", current.Audio.MusicVolume);
        SetBusVolume("SFX", current.Audio.SfxVolume);
    }

    private static void SetBusVolume(string busName, float linearVolume)
    {
        int busIndex = AudioServer.GetBusIndex(busName);

        if (busIndex >= 0)
        {
            AudioServer.SetBusVolumeDb(busIndex, Mathf.LinearToDb(linearVolume));
        }
    }

    private void ApplyDisplay()
    {
        if (Engine.GetMainLoop() is not SceneTree tree)
        {
            return;
        }

        Window root = tree.Root;
        root.Mode = current.Display.Fullscreen ? Window.ModeEnum.Fullscreen : Window.ModeEnum.Windowed;

        if (!current.Display.Fullscreen)
        {
            root.Size = new Vector2I(current.Display.ResolutionWidth, current.Display.ResolutionHeight);
        }

        DisplayServer.WindowSetVsyncMode(current.Display.VerticalSync
            ? DisplayServer.VSyncMode.Enabled
            : DisplayServer.VSyncMode.Disabled);
    }
}
