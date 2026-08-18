namespace Settler.UI;

/// <summary>
/// Shared visual styles for the player menu (inventory, crafting, and missions panels).
/// </summary>
internal static class UiStyles
{
    /// <summary>
    /// Gets the dimmed font color used for completed missions and previous tasks.
    /// </summary>
    internal static Color GrayedOutColor { get; } = new(0.55f, 0.55f, 0.58f);

    /// <summary>
    /// Creates the rounded, bordered style used for the outer panel of the player menu.
    /// </summary>
    /// <returns>A new style box instance.</returns>
    internal static StyleBoxFlat CreatePanelStyle() => new()
    {
        BgColor = new Color(0.1f, 0.1f, 0.12f),
        BorderColor = new Color(0.55f, 0.55f, 0.6f),
        BorderWidthBottom = 2,
        BorderWidthTop = 2,
        BorderWidthLeft = 2,
        BorderWidthRight = 2,
        CornerRadiusTopLeft = 14,
        CornerRadiusTopRight = 14,
        CornerRadiusBottomLeft = 14,
        CornerRadiusBottomRight = 14,
        ContentMarginLeft = 16,
        ContentMarginRight = 16,
        ContentMarginTop = 16,
        ContentMarginBottom = 16,
    };

    /// <summary>
    /// Creates the rounded, bordered style used for a task or ingredient box within a panel.
    /// </summary>
    /// <param name="grayedOut">Whether the box represents a completed or unavailable entry.</param>
    /// <returns>A new style box instance.</returns>
    internal static StyleBoxFlat CreateBoxStyle(bool grayedOut) => new()
    {
        BgColor = grayedOut ? new Color(0.13f, 0.13f, 0.15f) : new Color(0.17f, 0.17f, 0.2f),
        BorderColor = grayedOut ? new Color(0.35f, 0.35f, 0.38f) : new Color(0.6f, 0.6f, 0.65f),
        BorderWidthBottom = 1,
        BorderWidthTop = 1,
        BorderWidthLeft = 1,
        BorderWidthRight = 1,
        CornerRadiusTopLeft = 8,
        CornerRadiusTopRight = 8,
        CornerRadiusBottomLeft = 8,
        CornerRadiusBottomRight = 8,
        ContentMarginLeft = 10,
        ContentMarginRight = 10,
        ContentMarginTop = 8,
        ContentMarginBottom = 8,
    };

    /// <summary>
    /// Creates the rounded, bordered style used for an inventory item slot.
    /// </summary>
    /// <returns>A new style box instance.</returns>
    internal static StyleBoxFlat CreateSlotStyle() => new()
    {
        BgColor = new Color(0.15f, 0.15f, 0.17f),
        BorderColor = new Color(0.55f, 0.55f, 0.6f),
        BorderWidthBottom = 2,
        BorderWidthTop = 2,
        BorderWidthLeft = 2,
        BorderWidthRight = 2,
        CornerRadiusTopLeft = 10,
        CornerRadiusTopRight = 10,
        CornerRadiusBottomLeft = 10,
        CornerRadiusBottomRight = 10,
    };
}
