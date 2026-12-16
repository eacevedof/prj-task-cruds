using System.Data;

namespace TaskCSharp.Core.Infrastructure.Db;

/// <summary>
/// Factory for database connections.
/// Mirrors PHP: DbFactoryInterface
/// </summary>
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
    IDbConnection CreateConnection(string dbPath);
}