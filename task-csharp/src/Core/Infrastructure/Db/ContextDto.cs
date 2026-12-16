namespace TaskCSharp.Core.Infrastructure.Db;

/// <summary>
/// Database context descriptor.
/// Mirrors PHP: ContextDto
/// </summary>
public sealed record ContextDto(
    string ContextId,
    string DbPath,
    string Environment
);