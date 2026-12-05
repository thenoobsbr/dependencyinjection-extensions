using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;

namespace TheNoobs.DependencyInjection.Extensions.Modules;

/// <summary>
/// Extension methods to discover and run modules found in assemblies.
/// </summary>
public static class DependencyInjectionExtensions
{
    /// <summary>
    /// Discovers and runs, in the given assemblies, every <see cref="IHostApplicationModule"/>
    /// and <see cref="IServiceModuleSetup"/> implementation, in that order.
    /// </summary>
    /// <param name="builder">The host builder used to configure the host and register services.</param>
    /// <param name="assemblies">The assemblies to scan for modules.</param>
    /// <remarks>
    /// Modules are instantiated through their parameterless constructor and ordered by
    /// <see cref="IOrderedModule.Order"/> when implemented.
    /// </remarks>
    /// <example>
    /// <code>
    /// builder.AddInjections(typeof(Program).Assembly);
    /// </code>
    /// </example>
    public static void AddInjections(this IHostApplicationBuilder builder, params Assembly[] assemblies)
    {
        foreach (var module in GetModuleSetups<IHostApplicationModule>(assemblies))
        {
            module.Setup(builder);
        }

        builder.Services.AddInjectionModules(builder.Configuration, assemblies);
    }

    /// <summary>
    /// Discovers and runs, in the given assemblies, every <see cref="IApplicationModuleSetup"/> implementation
    /// to configure the application request pipeline.
    /// </summary>
    /// <param name="applicationBuilder">The application builder used to configure the pipeline.</param>
    /// <param name="assemblies">The assemblies to scan for modules.</param>
    /// <remarks>
    /// Modules are instantiated through their parameterless constructor and ordered by
    /// <see cref="IOrderedModule.Order"/> when implemented.
    /// </remarks>
    /// <example>
    /// <code>
    /// app.UseInjections(typeof(Program).Assembly);
    /// </code>
    /// </example>
    public static void UseInjections(this IApplicationBuilder applicationBuilder, params Assembly[] assemblies)
    {
        var builder = new ApplicationModuleBuilder(applicationBuilder);
        foreach (var module in GetModuleSetups<IApplicationModuleSetup>(assemblies))
        {
            module.Setup(builder);
        }
    }

    private static void AddInjectionModules(this IServiceCollection services, IConfiguration configuration, params Assembly[] assemblies)
    {
        foreach (var module in GetModuleSetups<IServiceModuleSetup>(assemblies))
        {
            module.Setup(services, configuration);
        }
    }

    private static ICollection<T> GetModuleSetups<T>(Assembly[] assemblies)
    {
        return assemblies
            .SelectMany(a => a.GetTypes())
            .Where(IsModuleServiceSetup)
            .Select(Activator.CreateInstance)
            .Cast<T>()
            .OrderBy(x => x is IOrderedModule orderedModule ? orderedModule.Order : int.MaxValue)
            .ToList();

        bool IsModuleServiceSetup(Type type)
        {
            return typeof(T).IsAssignableFrom(type) && type is { IsClass: true, IsAbstract: false };
        }
    }
}
