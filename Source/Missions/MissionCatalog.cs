namespace Settler.Missions;

/// <summary>
/// The fixed set of missions available in a campaign.
/// </summary>
internal static class MissionCatalog
{
    /// <summary>
    /// Gets every mission in the game, in display order.
    /// </summary>
    internal static IReadOnlyList<Mission> All { get; } =
    [
        new Mission
        {
            Id = "exploration",
            Name = "Exploration",
            Tasks =
            [
                new MissionTask
                {
                    Description = "Climb out of the crater.",
                    Kind = MissionTaskKind.LeaveArea,
                    TargetX = 0f,
                    TargetZ = 0f,
                    CompletionRadius = 16f,
                },
                new MissionTask
                {
                    Description = "Gather five leaves and five rocks.",
                    Kind = MissionTaskKind.GatherItems,
                    RequiredItems = new Dictionary<ItemType, int> { [ItemType.Leaf] = 5, [ItemType.Rock] = 5 },
                },
                new MissionTask
                {
                    Description = "Craft and place a totem pole.",
                    Kind = MissionTaskKind.PlaceObject,
                    RequiredObjectType = PlaceableObjectFactory.TotemPoleType,
                },
            ],
        },
    ];
}
