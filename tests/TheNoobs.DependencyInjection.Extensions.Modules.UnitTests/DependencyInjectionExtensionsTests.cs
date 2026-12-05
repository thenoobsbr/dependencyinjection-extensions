using System;
using System.Linq;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;
using Xunit;

namespace TheNoobs.DependencyInjection.Extensions.Modules.UnitTests;

public class DependencyInjectionExtensionsTests
{
    [Fact]
    public void GivenDependencyInjectionExtensionsWhenAddModuleShouldSetup()
    {
        var builder = new HostApplicationBuilder();
        builder.AddInjections(typeof(DependencyInjectionExtensionsTests).Assembly);

        var app = builder.Build();
        var testClass = app.Services.GetService<ModuleTestClass>();

        testClass.Should().NotBeNull();
        testClass.Should().BeOfType<ModuleTestClass>();
    }

    [Fact]
    public void GivenDependencyInjectionExtensionsWhenUseModuleShouldSetup()
    {
        var servicesMock = new Mock<IServiceProvider>();
        var appBuilder = new Mock<IApplicationBuilder>();

        appBuilder.Setup(x => x.ApplicationServices).Returns(servicesMock.Object)
            .Verifiable();
        servicesMock.Setup(x => x.GetService(typeof(ModuleTestClass)))
            .Returns(new ModuleTestClass())
            .Verifiable();

        appBuilder.Object.UseInjections(typeof(DependencyInjectionExtensionsTests).Assembly);

        appBuilder.VerifyAll();
        servicesMock.VerifyAll();
    }

    private class ModuleTestClass
    {
    }

    private class ServiceModuleSetup : IServiceModuleSetup
    {
        public void Setup(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<ModuleTestClass>();
        }
    }

    private class AppBuilderApplicationModuleSetup : IApplicationModuleSetup
    {
        public void Setup(IApplicationModuleBuilder builder)
        {
            var _ = builder.ApplicationServices.GetRequiredService<ModuleTestClass>();
            builder.AsApplicationBuilder().Should().NotBeNull();
        }
    }

    private class OrderClassTest
    {
    }

    private class Module1Setup : IServiceModuleSetup, IOrderedModule
    {
        public void Setup(IServiceCollection services, IConfiguration configuration)
        {
            services.Any(x => x.ServiceType == typeof(OrderClassTest)).Should().BeTrue();
        }

        public int Order => 2;
    }

    private class Module2Setup : IServiceModuleSetup, IOrderedModule
    {
        public void Setup(IServiceCollection services, IConfiguration configuration)
        {
            services.Any(x => x.ServiceType == typeof(OrderClassTest)).Should().BeFalse();
            services.AddSingleton<OrderClassTest>();
        }

        public int Order => 1;
    }

    [Fact]
    public void GivenApplicationModuleBuilderWhenGetBuilderOfWrongTypeShouldThrow()
    {
        var appBuilder = new Mock<IApplicationBuilder>();
        IApplicationModuleBuilder proxy = new ApplicationModuleBuilder(appBuilder.Object);

        proxy.GetBuilder<IApplicationBuilder>().Should().BeSameAs(appBuilder.Object);
        var act = () => proxy.GetBuilder<IDisposable>();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void GivenApplicationModuleBuilderWhenHostIsWebApplicationShouldGetWebApplication()
    {
        var app = WebApplication.CreateBuilder().Build();
        IApplicationModuleBuilder proxy = new ApplicationModuleBuilder(app);

        proxy.GetBuilder<WebApplication>().Should().BeSameAs(app);
        proxy.AsApplicationBuilder().Should().BeSameAs(app);
        proxy.ApplicationServices.Should().BeSameAs(app.Services);
    }
}
