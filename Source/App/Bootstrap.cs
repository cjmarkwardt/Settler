namespace Settler.App;

/// <summary>
/// Composition root autoload. Builds the application's <see cref="IServiceProvider"/> and
/// applies persisted settings to the engine before the main scene loads.
/// </summary>
internal sealed partial class Bootstrap : Node
{
    /// <inheritdoc />
    public override void _EnterTree()
    {
        ServiceCollection services = new();
        services.AddConventionServices(Assembly.GetExecutingAssembly());
        ServiceLocator.Provider = services.BuildServiceProvider();

        ServiceLocator.Provider.GetRequiredService<ISettingsService>().Apply();

        ModelPreloader.BeginPreloading();
    }
}
