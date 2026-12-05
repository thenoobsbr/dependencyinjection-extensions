namespace TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;

/// <summary>
/// Proxy over the application pipeline builder received by <see cref="IApplicationModuleSetup"/>.
/// </summary>
/// <remarks>
/// It exposes only what does not depend on ASP.NET Core, so the abstractions package stays free of
/// framework references. Use <see cref="GetBuilder{TBuilder}"/> (or the <c>AsApplicationBuilder()</c>
/// extension from the <c>TheNoobs.DependencyInjection.Extensions.Modules</c> package) to reach the
/// native builder.
/// </remarks>
public interface IApplicationModuleBuilder
{
    /// <summary>
    /// Gets the application <see cref="IServiceProvider"/>.
    /// </summary>
    IServiceProvider ApplicationServices { get; }

    /// <summary>
    /// Gets the native builder wrapped by this proxy, as <typeparamref name="TBuilder"/>.
    /// </summary>
    /// <typeparam name="TBuilder">The type of the native builder, e.g. <c>IApplicationBuilder</c> or <c>WebApplication</c>.</typeparam>
    /// <returns>The native builder.</returns>
    /// <exception cref="InvalidOperationException">The native builder is not a <typeparamref name="TBuilder"/>.</exception>
    TBuilder GetBuilder<TBuilder>() where TBuilder : class;
}
