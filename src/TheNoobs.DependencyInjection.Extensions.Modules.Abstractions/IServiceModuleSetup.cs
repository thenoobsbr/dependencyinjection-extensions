using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;

/// <summary>
/// Defines a module that registers services in the dependency injection container.
/// </summary>
/// <remarks>
/// Implement this interface in a public, non-abstract class with a parameterless constructor.
/// Implementations are discovered and executed when <c>AddInjections</c> is called with the assembly
/// that contains them. Implement <see cref="IOrderedModule"/> as well to control the execution order.
/// </remarks>
/// <example>
/// <code>
/// public class MyServiceModule : IServiceModuleSetup
/// {
///     public void Setup(IServiceCollection services, IConfiguration configuration)
///     {
///         services.AddScoped&lt;IMyService, MyService&gt;();
///     }
/// }
/// </code>
/// </example>
public interface IServiceModuleSetup
{
    /// <summary>
    /// Registers the module services.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configuration">The application <see cref="IConfiguration"/>.</param>
    void Setup(IServiceCollection services, IConfiguration configuration);
}
