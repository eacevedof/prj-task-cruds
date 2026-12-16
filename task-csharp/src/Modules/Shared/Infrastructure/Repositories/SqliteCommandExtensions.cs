using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;

namespace TaskCSharp.Modules.Shared.Infrastructure.Repositories;

/// <summary>
/// SQL trace logging for ADO.NET commands (storage/logs/YYYY-MM-DD-sql.sql).
/// Mirrors Java: AbstractSqliteRepository.query/execute/executeRaw + getSqlForLog
/// </summary>
public static class SqliteCommandExtensions
{
    private static readonly Regex PasswordHashPattern = new(@"^\$(2[aby]|argon2)", RegexOptions.Compiled);

    public static void LogSql(this IDbCommand command)
    {
        var sql = InterpolateParameters(command);
        LogTrait.GetInstance().LogSql(sql);
    }

    public static IDataReader ExecuteLoggedReader(this IDbCommand command)
    {
        command.LogSql();
        return command.ExecuteReader();
    }

    public static int ExecuteLoggedNonQuery(this IDbCommand command)
    {
        command.LogSql();
        return command.ExecuteNonQuery();
    }

    public static object? ExecuteLoggedScalar(this IDbCommand command)
    {
        command.LogSql();
        return command.ExecuteScalar();
    }

    private static string InterpolateParameters(IDbCommand command)
    {
        var sql = command.CommandText;
        foreach (IDataParameter parameter in command.Parameters)
        {
            var valueForLog = FormatValue(parameter.Value);
            sql = Regex.Replace(
                sql,
                Regex.Escape(parameter.ParameterName) + @"\b",
                _ => valueForLog);
        }
        return sql;
    }

    private static string FormatValue(object? value)
    {
        if (value is null or DBNull) return "NULL";
        if (value is byte or sbyte or short or ushort or int or uint or long or ulong or float or double or decimal)
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "NULL";
        if (value is string stringValue)
        {
            if (PasswordHashPattern.IsMatch(stringValue)) return "'***'";
            return "'" + stringValue.Replace("'", "''") + "'";
        }
        return "'" + (Convert.ToString(value, CultureInfo.InvariantCulture) ?? "").Replace("'", "''") + "'";
    }
}
