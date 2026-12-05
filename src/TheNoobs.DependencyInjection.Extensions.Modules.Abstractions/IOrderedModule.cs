namespace TheNoobs.DependencyInjection.Extensions.Modules.Abstractions;

/// <summary>
/// Allows a module to define its execution order relative to other modules of the same kind.
/// </summary>
/// <remarks>
/// Modules are executed in ascending <see cref="Order"/>. Modules that do not implement this
/// interface run last, in no guaranteed order.
/// </remarks>
public interface IOrderedModule
{
    /// <summary>
    /// Gets the execution order of the module. Lower values run first.
    /// </summary>
    int Order { get; }
}
