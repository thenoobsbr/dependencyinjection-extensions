using Microsoft.Extensions.Hosting;

namespace TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;

/// <summary>
/// Defines a module that configures the host builder (logging, configuration sources, metrics, etc.).
/// </summary>
/// <remarks>
/// Implement this interface in a public, non-abstract class with a parameterless constructor.
/// Implementations are discovered and executed when <c>AddInjections</c> is called with the assembly
/// that contains them, before the <see cref="IServiceModuleSetup"/> modules.
/// Implement <see cref="IOrderedModule"/> as well to control the execution order.
/// </remarks>
/// <example>
/// <code>
/// public class MyHostModule : IHostApplicationModule
/// {
///     public void Setup(IHostApplicationBuilder builder)
///     {
///         builder.Logging.AddConsole();
///     }
/// }
/// </code>
/// </example>
public interface IHostApplicationModule
{
    /// <summary>
    /// Configures the host application builder.
    /// </summary>
    /// <param name="builder">The <see cref="IHostApplicationBuilder"/> used to configure the host.</param>
    void Setup(IHostApplicationBuilder builder);
}
