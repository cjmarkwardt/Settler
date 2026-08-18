namespace Settler.UI;

/// <summary>
/// A horizontal compass strip shown at the top of the screen during gameplay, scrolling to
/// reflect the player's current facing direction.
/// </summary>
internal sealed partial class CompassController : Control
{
    private const float VisibleDegrees = 180f;
    private const int MinorTickStepDegrees = 15;

    private static readonly (int Degrees, string Label)[] MajorDirections =
    [
        (0, "N"), (45, "NE"), (90, "E"), (135, "SE"),
        (180, "S"), (225, "SW"), (270, "W"), (315, "NW"),
    ];

    private FirstPersonController? player;

    /// <summary>
    /// Supplies the player whose facing direction the compass tracks.
    /// </summary>
    /// <param name="firstPersonController">The active player controller.</param>
    internal void Initialize(FirstPersonController firstPersonController) => player = firstPersonController;

    /// <inheritdoc />
    public override void _Process(double delta) => QueueRedraw();

    /// <inheritdoc />
    public override void _Draw()
    {
        if (player is null)
        {
            return;
        }

        float bearing = ComputeBearingDegrees();
        float width = Size.X;
        float height = Size.Y;
        float centerX = width / 2f;
        float pixelsPerDegree = width / VisibleDegrees;

        Font font = GetThemeDefaultFont();
        int fontSize = GetThemeDefaultFontSize();

        for (int degrees = 0; degrees < 360; degrees += MinorTickStepDegrees)
        {
            float delta = Mathf.Wrap(degrees - bearing, -180f, 180f);

            if (Mathf.Abs(delta) > VisibleDegrees / 2f)
            {
                continue;
            }

            float x = centerX + (delta * pixelsPerDegree);
            bool isMajor = degrees % 45 == 0;
            float tickHeight = isMajor ? height * 0.5f : height * 0.25f;

            DrawLine(new Vector2(x, height - tickHeight), new Vector2(x, height), new Color(1f, 1f, 1f, 0.8f), 2f);

            string label = GetLabel(degrees);

            if (label.Length > 0)
            {
                Vector2 labelSize = font.GetStringSize(label, HorizontalAlignment.Center, -1, fontSize);
                DrawString(font, new Vector2(x - (labelSize.X / 2f), height * 0.55f), label, HorizontalAlignment.Center, -1, fontSize);
            }
        }

        DrawLine(new Vector2(centerX, 0), new Vector2(centerX, height), new Color(1f, 0.8f, 0.2f), 2f);
    }

    private float ComputeBearingDegrees()
    {
        Vector3 forward = player!.Transform.Basis * Vector3.Forward;
        float degrees = Mathf.RadToDeg(Mathf.Atan2(forward.X, -forward.Z));
        return degrees < 0f ? degrees + 360f : degrees;
    }

    private static string GetLabel(int degrees)
    {
        foreach ((int Degrees, string Label) entry in MajorDirections)
        {
            if (degrees == entry.Degrees)
            {
                return entry.Label;
            }
        }

        return string.Empty;
    }
}
