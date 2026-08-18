namespace Settler.Gameplay;

/// <summary>
/// Kicks off background loading of every world model and terrain texture as early as possible
/// (at application startup), so the large, texture-heavy assets are already warmed up in Godot's
/// resource cache by the time a campaign starts, instead of stalling the first map load.
/// </summary>
internal static class ModelPreloader
{
    private static readonly string[] PreloadPaths =
    [
        "res://Assets/models/tree1.glb",
        "res://Assets/models/tree2.glb",
        "res://Assets/models/tree3.glb",
        "res://Assets/models/tree4.glb",
        "res://Assets/models/tree5.glb",
        "res://Assets/models/boulder1.glb",
        "res://Assets/models/boulder2.glb",
        "res://Assets/models/boulder3.glb",
        "res://Assets/models/boulder4.glb",
        "res://Assets/models/boulder5.glb",
        "res://Assets/models/leaf1.glb",
        "res://Assets/models/leaf2.glb",
        "res://Assets/models/leaf3.glb",
        "res://Assets/models/leaf4.glb",
        "res://Assets/models/rock1.glb",
        "res://Assets/models/rock2.glb",
        "res://Assets/models/rock3.glb",
        "res://Assets/models/rock4.glb",
        "res://Assets/models/totem-pole.glb",
        "res://Assets/terrain/grass.png",
        "res://Assets/terrain/dirt.png",
    ];

    /// <summary>
    /// Requests a threaded load of every world model and terrain texture. Later synchronous
    /// loads of the same paths transparently reuse the in-progress or completed load instead of
    /// starting over.
    /// </summary>
    internal static void BeginPreloading()
    {
        foreach (string path in PreloadPaths)
        {
            ResourceLoader.LoadThreadedRequest(path);
        }
    }
}
