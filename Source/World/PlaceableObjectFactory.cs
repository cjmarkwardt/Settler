namespace Settler.World;

/// <summary>
/// Builds the visual and physical representation of each placeable object type.
/// </summary>
internal static class PlaceableObjectFactory
{
    /// <summary>
    /// The placeable object type identifier for a totem pole.
    /// </summary>
    internal const string TotemPoleType = "totem_pole";

    /// <summary>
    /// The totem pole's world-space height, kept slightly shorter than the player (whose capsule
    /// stands 1.8 meters tall).
    /// </summary>
    private const float TotemPoleHeight = 1.6f;

    /// <summary>
    /// Creates a new instance of the given placeable object type.
    /// </summary>
    /// <param name="objectType">The placeable object type to create.</param>
    /// <returns>The newly built, unparented node.</returns>
    /// <exception cref="ArgumentException"><paramref name="objectType"/> is not recognized.</exception>
    internal static Node3D Create(string objectType) => objectType switch
    {
        TotemPoleType => CreateTotemPole(),
        _ => throw new ArgumentException($"Unknown placeable object type '{objectType}'.", nameof(objectType)),
    };

    private static Node3D CreateTotemPole()
    {
        StaticBody3D totemPole = new();
        totemPole.AddChild(ModelLibrary.CreateNormalizedInstance("res://Assets/models/totem-pole.glb", TotemPoleHeight));

        float radius = TotemPoleHeight * 0.15f;
        totemPole.AddChild(new CollisionShape3D
        {
            Shape = new CylinderShape3D { Radius = radius, Height = TotemPoleHeight },
            Position = new Vector3(0, TotemPoleHeight / 2f, 0),
        });

        return totemPole;
    }
}
