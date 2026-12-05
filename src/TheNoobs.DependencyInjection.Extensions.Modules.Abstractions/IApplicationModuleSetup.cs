using Microsoft.AspNetCore.Builder;

namespace TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;

/// <summary>
/// Defines a module that configures the application request pipeline (middlewares, endpoints, etc.).
/// </summary>
/// <remarks>
/// Implement this interface in a public, non-abstract class with a parameterless constructor.
/// Implementations are discovered and executed when <c>UseInjections</c> is called with the assembly
/// that contains them. Implement <see cref="IOrderedModule"/> as well to control the execution order.
/// </remarks>
/// <example>
/// <code>
/// public class MyApplicationModule : IApplicationModuleSetup
/// {
///     public void Setup(IApplicationBuilder appBuilder)
///     {
///         appBuilder.UseAuthentication();
///     }
/// }
/// </code>
/// </example>
public interface IApplicationModuleSetup
{
    /// <summary>
    /// Configures the application request pipeline.
    /// </summary>
    /// <param name="appBuilder">The <see cref="IApplicationBuilder"/> used to configure the pipeline.</param>
    void Setup(IApplicationBuilder appBuilder);
}
