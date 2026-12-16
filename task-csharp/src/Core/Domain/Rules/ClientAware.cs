namespace TaskCSharp.Core.Domain.Rules;

/// <summary>
/// Marker interface for exceptions that should be exposed to GraphQL clients.
/// Mirrors PHP: ClientAware interface
/// </summary>
public interface IClientAware
{
    bool IsClientAware { get; }
}