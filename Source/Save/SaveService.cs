namespace Settler.Save;

/// <summary>
/// Loads, persists, and enumerates campaign saves.
/// </summary>
/// <remarks>
/// Each campaign has exactly one save file, named after the campaign. Both autosaving and
/// manual saving overwrite that same file.
/// </remarks>
internal interface ISaveService
{
    /// <summary>
    /// Loads the save for the given campaign, if one exists.
    /// </summary>
    /// <param name="campaignName">The campaign's name.</param>
    /// <returns>The campaign's save, or <see langword="null" /> if it has never been saved.</returns>
    CampaignSave? Load(string campaignName);

    /// <summary>
    /// Writes <paramref name="save"/> to the campaign's single save file, overwriting any
    /// previous save.
    /// </summary>
    /// <param name="save">The save data to persist.</param>
    void Save(CampaignSave save);

    /// <summary>
    /// Lists the names of every campaign that has a save file.
    /// </summary>
    /// <returns>The campaign names, in directory listing order.</returns>
    IReadOnlyList<string> ListCampaigns();

    /// <summary>
    /// Permanently deletes the given campaign's save file, if it exists.
    /// </summary>
    /// <param name="campaignName">The campaign's name.</param>
    void DeleteSave(string campaignName);
}

/// <inheritdoc cref="ISaveService" />
internal sealed class SaveService : ISaveService
{
    private const string SavesDirectoryPath = "user://saves";

    /// <inheritdoc />
    public CampaignSave? Load(string campaignName)
    {
        string path = GetSavePath(campaignName);

        if (!Godot.FileAccess.FileExists(path))
        {
            return null;
        }

        using Godot.FileAccess file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
        string json = file.GetAsText();

        try
        {
            return JsonSerializer.Deserialize<CampaignSave>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public void Save(CampaignSave save)
    {
        EnsureSavesDirectoryExists();

        using Godot.FileAccess file = Godot.FileAccess.Open(GetSavePath(save.CampaignName), Godot.FileAccess.ModeFlags.Write);
        file.StoreString(JsonSerializer.Serialize(save));
    }

    /// <inheritdoc />
    public IReadOnlyList<string> ListCampaigns()
    {
        EnsureSavesDirectoryExists();

        List<string> campaigns = [];
        using DirAccess directory = DirAccess.Open(SavesDirectoryPath);

        if (directory is null)
        {
            return campaigns;
        }

        directory.ListDirBegin();

        for (string fileName = directory.GetNext(); fileName != string.Empty; fileName = directory.GetNext())
        {
            if (!directory.CurrentIsDir() && fileName.EndsWith(".json", StringComparison.Ordinal))
            {
                campaigns.Add(fileName[..^".json".Length]);
            }
        }

        directory.ListDirEnd();

        return campaigns;
    }

    /// <inheritdoc />
    public void DeleteSave(string campaignName)
    {
        string path = GetSavePath(campaignName);

        if (Godot.FileAccess.FileExists(path))
        {
            DirAccess.RemoveAbsolute(path);
        }
    }

    private static void EnsureSavesDirectoryExists()
    {
        if (!DirAccess.DirExistsAbsolute(SavesDirectoryPath))
        {
            DirAccess.MakeDirRecursiveAbsolute(SavesDirectoryPath);
        }
    }

    private static string GetSavePath(string campaignName) => $"{SavesDirectoryPath}/{SanitizeFileName(campaignName)}.json";

    private static string SanitizeFileName(string name)
    {
        Span<char> buffer = stackalloc char[name.Length];

        for (int index = 0; index < name.Length; index++)
        {
            char character = name[index];
            buffer[index] = char.IsLetterOrDigit(character) || character is '-' or '_' or ' ' ? character : '_';
        }

        return new string(buffer).Trim();
    }
}
