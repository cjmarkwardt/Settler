namespace Settler.Session;

/// <summary>
/// Tracks state that needs to flow between scenes for the currently active game session.
/// </summary>
internal interface IGameSessionService
{
    /// <summary>
    /// Gets or sets the name of the campaign currently being started or loaded.
    /// </summary>
    string? CampaignName { get; set; }
}

/// <inheritdoc cref="IGameSessionService" />
internal sealed class GameSessionService : IGameSessionService
{
    /// <inheritdoc />
    public string? CampaignName { get; set; }
}
