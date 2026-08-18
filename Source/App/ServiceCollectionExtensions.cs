namespace Settler.App;

/// <summary>
/// Extension methods for registering services with <see cref="IServiceCollection"/>.
/// </summary>
internal static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers every concrete class in <paramref name="assembly"/> that implements an
    /// interface named after itself (e.g. <c>Thing</c> implementing <c>IThing</c>) as a
    /// singleton, without requiring explicit registration.
    /// </summary>
    /// <param name="services">The service collection to register into.</param>
    /// <param name="assembly">The assembly to scan for conventionally-named services.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    internal static IServiceCollection AddConventionServices(this IServiceCollection services, Assembly assembly)
    {
        foreach (Type type in assembly.GetTypes())
        {
            if (!type.IsClass || type.IsAbstract || type.IsGenericTypeDefinition)
            {
                continue;
            }

            Type? contract = type.GetInterface($"I{type.Name}");

            if (contract is not null)
            {
                services.AddSingleton(contract, type);
            }
        }

        return services;
    }
}
