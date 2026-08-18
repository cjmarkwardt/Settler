namespace Settler.UI.Missions;

/// <summary>
/// A temporary on-screen notification shown when the player is given a new mission task.
/// </summary>
internal sealed partial class MissionPopupController : Control
{
    private const double DisplaySeconds = 4d;

    private Label label = null!;
    private Timer hideTimer = null!;

    /// <inheritdoc />
    public override void _Ready()
    {
        label = GetNode<Label>("%PopupLabel");
        hideTimer = GetNode<Timer>("%HideTimer");
        hideTimer.WaitTime = DisplaySeconds;
        hideTimer.OneShot = true;
        hideTimer.Timeout += () => Visible = false;

        Visible = false;
    }

    /// <summary>
    /// Shows a notification for a newly revealed mission task, replacing any currently shown one.
    /// </summary>
    /// <param name="missionName">The owning mission's name.</param>
    /// <param name="taskDescription">The new task's description.</param>
    internal void ShowTask(string missionName, string taskDescription)
    {
        label.Text = $"{missionName}\n{taskDescription}";
        Visible = true;
        hideTimer.Start();
    }
}
