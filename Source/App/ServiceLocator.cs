namespace Settler.App;

/// <summary>
/// Provides global access to the application's composed <see cref="IServiceProvider"/>.
/// </summary>
/// <remarks>
/// Godot instantiates <see cref="Node"/> types itself via the scene tree, so they cannot be
/// constructor-injected. Node-derived scripts resolve their dependencies from this locator
/// during <c>_Ready</c> instead; plain service classes continue to use constructor injection.
/// </remarks>
internal static class ServiceLocator
{
    private static IServiceProvider? provider;

    /// <summary>
    /// Gets or sets the composed service provider for the application.
    /// </summary>
    /// <exception cref="InvalidOperationException">The provider has not been initialized yet.</exception>
    internal static IServiceProvider Provider
    {
        get => provider ?? throw new InvalidOperationException("The service provider has not been initialized yet.");
        set => provider = value;
    }
}
