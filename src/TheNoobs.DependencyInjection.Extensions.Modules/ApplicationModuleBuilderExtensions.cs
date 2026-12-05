using Microsoft.AspNetCore.Builder;
using TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;

namespace TheNoobs.DependencyInjection.Extensions.Modules;

/// <summary>
/// Extension methods to reach the native ASP.NET Core builder from <see cref="IApplicationModuleBuilder"/>.
/// </summary>
public static class ApplicationModuleBuilderExtensions
{
    /// <summary>
    /// Gets the native <see cref="IApplicationBuilder"/> wrapped by the proxy.
    /// </summary>
    /// <param name="builder">The <see cref="IApplicationModuleBuilder"/> received by the module.</param>
    /// <returns>The native <see cref="IApplicationBuilder"/>, to use middleware extensions such as <c>UseAuthentication()</c>.</returns>
    public static IApplicationBuilder AsApplicationBuilder(this IApplicationModuleBuilder builder)
    {
        return builder.GetBuilder<IApplicationBuilder>();
    }
}
