namespace Settler.UI.Missions;

/// <summary>
/// Shows a scrollable list of missions on the left and the selected mission's tasks on the
/// right. Completed missions and their tasks remain visible but grayed out.
/// </summary>
internal sealed partial class MissionsPanelController : Control
{
    private IMissionService missionService = null!;
    private VBoxContainer missionListContainer = null!;
    private VBoxContainer taskListContainer = null!;
    private ButtonGroup missionButtonGroup = null!;
    private Mission? selectedMission;

    /// <inheritdoc />
    public override void _Ready()
    {
        missionService = ServiceLocator.Provider.GetRequiredService<IMissionService>();

        missionListContainer = GetNode<VBoxContainer>("%MissionListContainer");
        taskListContainer = GetNode<VBoxContainer>("%TaskListContainer");
        missionButtonGroup = new ButtonGroup();
    }

    /// <summary>
    /// Rebuilds the mission and task lists from the current mission progress.
    /// </summary>
    internal void Refresh()
    {
        foreach (Node child in missionListContainer.GetChildren())
        {
            child.QueueFree();
        }

        List<Mission> missions = [.. missionService.CurrentMissions, .. missionService.CompletedMissions];

        if (selectedMission is null || !missions.Contains(selectedMission))
        {
            selectedMission = missions.Count > 0 ? missions[0] : null;
        }

        foreach (Mission mission in missions)
        {
            missionListContainer.AddChild(BuildMissionRow(mission));
        }

        RefreshTaskList();
    }

    private Button BuildMissionRow(Mission mission)
    {
        bool completed = missionService.GetCompletedTaskCount(mission) >= mission.Tasks.Count;

        Button row = new()
        {
            Text = mission.Name,
            ToggleMode = true,
            ButtonPressed = mission == selectedMission,
            ButtonGroup = missionButtonGroup,
            Alignment = HorizontalAlignment.Left,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
        };

        if (completed)
        {
            row.AddThemeColorOverride("font_color", UiStyles.GrayedOutColor);
            row.AddThemeColorOverride("font_pressed_color", UiStyles.GrayedOutColor);
        }

        row.Pressed += () =>
        {
            selectedMission = mission;
            RefreshTaskList();
        };

        return row;
    }

    private void RefreshTaskList()
    {
        foreach (Node child in taskListContainer.GetChildren())
        {
            child.QueueFree();
        }

        if (selectedMission is null)
        {
            taskListContainer.AddChild(new Label { Text = "No missions yet." });
            return;
        }

        int completedCount = missionService.GetCompletedTaskCount(selectedMission);
        IReadOnlyList<MissionTask> visibleTasks = missionService.GetVisibleTasks(selectedMission);

        for (int index = 0; index < visibleTasks.Count; index++)
        {
            bool isCurrent = index == completedCount;
            string header = isCurrent ? "CURRENT TASK" : "PREVIOUS TASK";
            taskListContainer.AddChild(BuildTaskBox(header, visibleTasks[index].Description, !isCurrent));
        }
    }

    private static PanelContainer BuildTaskBox(string header, string description, bool grayedOut)
    {
        PanelContainer box = new();
        box.AddThemeStyleboxOverride("panel", UiStyles.CreateBoxStyle(grayedOut));

        VBoxContainer content = new();
        box.AddChild(content);

        Label headerLabel = new() { Text = header };
        headerLabel.AddThemeFontSizeOverride("font_size", 13);

        Label descriptionLabel = new() { Text = description, AutowrapMode = TextServer.AutowrapMode.WordSmart };

        if (grayedOut)
        {
            headerLabel.AddThemeColorOverride("font_color", UiStyles.GrayedOutColor);
            descriptionLabel.AddThemeColorOverride("font_color", UiStyles.GrayedOutColor);
        }

        content.AddChild(headerLabel);
        content.AddChild(descriptionLabel);

        return box;
    }
}
