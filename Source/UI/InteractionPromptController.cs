namespace Settler.UI;

/// <summary>
/// A small on-screen prompt telling the player which key picks up the item they are looking at.
/// </summary>
internal sealed partial class InteractionPromptController : Control
{
    private Label label = null!;

    /// <inheritdoc />
    public override void _Ready()
    {
        label = GetNode<Label>("%PromptLabel");
        GetNode<PanelContainer>("PanelContainer").AddThemeStyleboxOverride("panel", UiStyles.CreateBoxStyle(false));
        Visible = false;
    }

    /// <summary>
    /// Shows or hides the prompt, updating its text to reflect the currently bound interact key.
    /// </summary>
    /// <param name="isLookingAtPickup">Whether the player is currently looking at a pickup.</param>
    internal void SetLookingAtPickup(bool isLookingAtPickup)
    {
        if (isLookingAtPickup)
        {
            label.Text = $"{GetInteractKeyName()} to Pickup";
        }

        Visible = isLookingAtPickup;
    }

    private static string GetInteractKeyName()
    {
        foreach (InputEvent inputEvent in InputMap.ActionGetEvents("interact"))
        {
            if (inputEvent is InputEventKey keyEvent)
            {
                return OS.GetKeycodeString(keyEvent.Keycode);
            }
        }

        return "F";
    }
}
