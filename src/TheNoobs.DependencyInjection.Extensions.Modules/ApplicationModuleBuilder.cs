using Microsoft.AspNetCore.Builder;
using TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;

namespace TheNoobs.DependencyInjection.Extensions.Modules;

internal sealed class ApplicationModuleBuilder : IApplicationModuleBuilder
{
    private readonly IApplicationBuilder _builder;

    public ApplicationModuleBuilder(IApplicationBuilder builder)
    {
        _builder = builder;
    }

    public IServiceProvider ApplicationServices => _builder.ApplicationServices;

    public TBuilder GetBuilder<TBuilder>() where TBuilder : class
    {
        if (_builder is TBuilder builder)
        {
            return builder;
        }

        throw new InvalidOperationException(
            $"The application builder '{_builder.GetType().FullName}' is not a '{typeof(TBuilder).FullName}'.");
    }
}
