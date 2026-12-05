[![NuGet](https://img.shields.io/nuget/v/TheNoobs.DependencyInjection.Extensions.Modules?logo=nuget&label=Modules)](https://www.nuget.org/packages/TheNoobs.DependencyInjection.Extensions.Modules)
[![NuGet Abstractions](https://img.shields.io/nuget/v/TheNoobs.DependencyInjection.Extensions.Modules.Abstractions?logo=nuget&label=Abstractions)](https://www.nuget.org/packages/TheNoobs.DependencyInjection.Extensions.Modules.Abstractions)
[![Downloads](https://img.shields.io/nuget/dt/TheNoobs.DependencyInjection.Extensions.Modules?logo=nuget&label=downloads)](https://www.nuget.org/packages/TheNoobs.DependencyInjection.Extensions.Modules)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0%20%7C%209.0%20%7C%2010.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=thenoobsbr_dependencyinjection-extensions&metric=coverage)](https://sonarcloud.io/summary/new_code?id=thenoobsbr_dependencyinjection-extensions)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=thenoobsbr_dependencyinjection-extensions&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=thenoobsbr_dependencyinjection-extensions)
[![Last Commit](https://img.shields.io/github/last-commit/thenoobsbr/dependencyinjection-extensions?logo=github)](https://github.com/thenoobsbr/dependencyinjection-extensions/commits)
[![License](https://img.shields.io/github/license/thenoobsbr/dependencyinjection-extensions)](LICENSE)

# TheNoobs.DependencyInjection.Extensions

A lightweight .NET library to split the startup of an ASP.NET Core application into small, self-contained modules. Each module configures the host, registers services or sets up the request pipeline, and is discovered automatically by assembly scanning, so `Program.cs` stays tiny and every feature owns its own setup.

## Features

- **Modular Architecture**: Organize host, service and pipeline configuration into logical modules
- **Automatic Discovery**: Modules are found by scanning the assemblies you pass in
- **Ordered Execution**: Control the order of modules with `IOrderedModule`
- **Three Extension Points**: `IHostApplicationModule`, `IServiceModuleSetup` and `IApplicationModuleSetup`
- **Framework-free Abstractions**: `Modules.Abstractions` has no ASP.NET Core reference, so feature libraries can ship modules without depending on the web stack
- **Easy Integration**: Two extension methods, `AddInjections` on `IHostApplicationBuilder` and `UseInjections` on `IApplicationBuilder`
- **Multi-Target**: Supports .NET 8.0, .NET 9.0 and .NET 10.0

## Installation

Install the packages via NuGet:

```bash
# Install the main package
dotnet add package TheNoobs.DependencyInjection.Extensions.Modules

# Install only the abstractions (to write modules in class libraries, without ASP.NET Core)
dotnet add package TheNoobs.DependencyInjection.Extensions.Modules.Abstractions
```

## Quick Start

### 1. Create Module Setup Classes

```csharp
using TheNoobs.DependencyInjection.Extensions.Modules;             // AsApplicationBuilder()
using TheNoobs.DependencyInjection.Extensions.Modules.Abstractions; // module interfaces

// Service registration module
public class DatabaseModuleSetup : IServiceModuleSetup
{
    public void Setup(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IUserRepository, UserRepository>();
    }
}

// Application pipeline module
public class MiddlewareModuleSetup : IApplicationModuleSetup
{
    public void Setup(IApplicationModuleBuilder builder)
    {
        var app = builder.AsApplicationBuilder();
        app.UseAuthentication();
        app.UseAuthorization();
    }
}

// Host configuration module
public class HostModuleSetup : IHostApplicationModule
{
    public void Setup(IHostApplicationBuilder builder)
    {
        builder.Services.AddAuthentication();
        builder.Services.AddAuthorization();
    }
}
```

> Modules must be public, non-abstract classes with a public parameterless constructor.

### 2. Register Modules in Your Application

```csharp
var builder = WebApplication.CreateBuilder(args);

// Runs IHostApplicationModule, then IServiceModuleSetup modules
builder.AddInjections(typeof(Program).Assembly);

var app = builder.Build();

// Runs IApplicationModuleSetup modules
app.UseInjections(typeof(Program).Assembly);

app.Run();
```

### Execution Flow

| Step | Call | Modules executed |
|------|------|------------------|
| 1 | `builder.AddInjections(...)` | `IHostApplicationModule` |
| 2 | `builder.AddInjections(...)` | `IServiceModuleSetup` |
| 3 | `app.UseInjections(...)` | `IApplicationModuleSetup` |

## Advanced Usage

### Ordered Module Execution

Control the execution order of your modules by implementing `IOrderedModule`. Lower values run first, and modules that do not implement it run last. Ordering applies within each module type (host, service, application):

```csharp
public class DatabaseModuleSetup : IServiceModuleSetup, IOrderedModule
{
    public int Order => 1; // Execute first
    
    public void Setup(IServiceCollection services, IConfiguration configuration)
    {
        // Database setup
    }
}

public class CachingModuleSetup : IServiceModuleSetup, IOrderedModule
{
    public int Order => 2; // Execute after database setup
    
    public void Setup(IServiceCollection services, IConfiguration configuration)
    {
        // Caching setup that depends on the database registrations
    }
}
```

### Multiple Assemblies

Register modules from multiple assemblies:

```csharp
var assemblies = new[]
{
    typeof(Program).Assembly,
    typeof(SomeOtherModule).Assembly,
    Assembly.LoadFrom("ExternalModule.dll")
};

builder.AddInjections(assemblies);
app.UseInjections(assemblies);
```

## API Reference

### Extension Methods

#### `AddInjections(params Assembly[] assemblies)`
Registers all modules found in the specified assemblies during the host building phase.

- Scans for classes implementing `IHostApplicationModule` and `IServiceModuleSetup`
- Runs all `IHostApplicationModule` first, then all `IServiceModuleSetup`
- Orders modules by `IOrderedModule.Order` (modules without it run last)
- Extension method on `IHostApplicationBuilder` (`WebApplication.CreateBuilder`, `Host.CreateApplicationBuilder`, ...)

#### `UseInjections(params Assembly[] assemblies)`
Configures all application modules found in the specified assemblies during the application building phase.

- Scans for classes implementing `IApplicationModuleSetup`
- Orders modules by `IOrderedModule.Order` (modules without it run last)
- Extension method on `IApplicationBuilder` (`WebApplication` included)

### Interfaces

#### `IServiceModuleSetup`
Interface for service registration modules.

```csharp
public interface IServiceModuleSetup
{
    void Setup(IServiceCollection services, IConfiguration configuration);
}
```

#### `IApplicationModuleSetup`
Interface for application pipeline configuration modules.

```csharp
public interface IApplicationModuleSetup
{
    void Setup(IApplicationModuleBuilder builder);
}
```

`IApplicationModuleBuilder` is a proxy over the application builder that keeps the `Abstractions`
package free of ASP.NET Core references. It exposes `ApplicationServices` and `GetBuilder<T>()`;
the `Modules` package adds `AsApplicationBuilder()` to reach the native `IApplicationBuilder`
(or use `GetBuilder<WebApplication>()` when the host is a `WebApplication`, for example to call `MapGet`).
`GetBuilder<T>()` throws `InvalidOperationException` when the native builder is not a `T`.

```csharp
public class HealthModuleSetup : IApplicationModuleSetup
{
    public void Setup(IApplicationModuleBuilder builder)
    {
        var app = builder.GetBuilder<WebApplication>();
        app.MapGet("/health", () => Results.Ok());
    }
}
```

#### `IHostApplicationModule`
Interface for host-level configuration modules.

```csharp
public interface IHostApplicationModule
{
    void Setup(IHostApplicationBuilder builder);
}
```

#### `IOrderedModule`
Interface for controlling module execution order. Lower values run first.

```csharp
public interface IOrderedModule
{
    int Order { get; }
}
```

## Examples

### Complete Web API Setup

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

builder.AddInjections(typeof(Program).Assembly);

var app = builder.Build();

app.UseInjections(typeof(Program).Assembly);

app.Run();

// Modules/ApiModuleSetup.cs
public class ApiModuleSetup : IServiceModuleSetup, IOrderedModule
{
    public int Order => 1;
    
    public void Setup(IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
    }
}

// Modules/PipelineModuleSetup.cs
public class PipelineModuleSetup : IApplicationModuleSetup, IOrderedModule
{
    public int Order => 1;
    
    public void Setup(IApplicationModuleBuilder builder)
    {
        var app = builder.AsApplicationBuilder();
        app.UseSwagger();
        app.UseSwaggerUI();
    }
}

// Modules/EndpointsModuleSetup.cs
public class EndpointsModuleSetup : IApplicationModuleSetup, IOrderedModule
{
    public int Order => 2; // After the pipeline middlewares
    
    public void Setup(IApplicationModuleBuilder builder)
    {
        builder.GetBuilder<WebApplication>().MapControllers();
    }
}
```

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Links

- [GitHub Repository](https://github.com/thenoobsbr/dependencyinjection-extensions)
- [NuGet Package - Main](https://www.nuget.org/packages/TheNoobs.DependencyInjection.Extensions.Modules)
- [NuGet Package - Abstractions](https://www.nuget.org/packages/TheNoobs.DependencyInjection.Extensions.Modules.Abstractions)
