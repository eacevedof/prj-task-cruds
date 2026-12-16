using TaskCSharp.Core.Boot;
using TaskCSharp.Modules.Devops.Infrastructure.Repositories;

namespace TaskCSharp.Modules.Devops.Application.RunMigrations;

/// <summary>
/// Runs pending database/migrations/*.sql files in filename order; all pending share a batch.
/// Mirrors Java: modules.devops.application.runmigrations.RunMigrationsService
/// </summary>
public sealed class RunMigrationsService
{
    private const string MIGRATIONS_TABLE = "migrations";
    private const string CREATE_MIGRATIONS_TABLE_FILE = "0000-create-migrations-table.sql";
    private const string LEGACY_MIGRATION_FILE_COLUMN = "filename";
    private const string MIGRATION_FILE_COLUMN = "migration_file";

    private readonly RunMigrationsReaderSqliteRepository _reader;
    private readonly RunMigrationsWriterSqliteRepository _writer;
    private readonly List<string> _messages = [];

    public RunMigrationsService(
        RunMigrationsReaderSqliteRepository reader,
        RunMigrationsWriterSqliteRepository writer)
    {
        _reader = reader;
        _writer = writer;
    }

    public RunMigrationsResultDto Invoke(RunMigrationsDto runMigrationsDto)
    {
        _ = runMigrationsDto;
        _messages.Clear();

        CreateMigrationsTableIfDoesNotExist();

        var sqlMigrationsFiles = LoadMigrationsFiles();
        if (sqlMigrationsFiles.Count == 0)
        {
            AddMessage("No migrations files found");
            return RunMigrationsResultDto.FromMessages(_messages);
        }

        var sqlFilesToBeRan = LoadFilesToBeRan(sqlMigrationsFiles);
        if (sqlFilesToBeRan.Count == 0)
        {
            AddMessage("No migrations files to be ran");
            return RunMigrationsResultDto.FromMessages(_messages);
        }

        RunMigrations(sqlFilesToBeRan);
        return RunMigrationsResultDto.FromMessages(_messages);
    }

    private void CreateMigrationsTableIfDoesNotExist()
    {
        if (_reader.DoesMigrationsTableExist(MIGRATIONS_TABLE))
        {
            if (!_reader.HasColumn(MIGRATIONS_TABLE, MIGRATION_FILE_COLUMN) &&
                _reader.HasColumn(MIGRATIONS_TABLE, LEGACY_MIGRATION_FILE_COLUMN))
            {
                _writer.MigrateLegacyMigrationsTableIfNeeded();
                AddMessage("creating migrations table");
                _writer.RunSqlFile(GetPathSqlFile(CREATE_MIGRATIONS_TABLE_FILE));
                _writer.CopyLegacyMigrationsAndDrop();
                return;
            }

            AddMessage("migrations table wont be created, already exists");
            return;
        }

        AddMessage("creating migrations table");
        _writer.RunSqlFile(GetPathSqlFile(CREATE_MIGRATIONS_TABLE_FILE));
    }

    private static List<string> LoadMigrationsFiles()
    {
        var migrationsPath = BootPathsEnum.GetPathMigrations();
        if (!Directory.Exists(migrationsPath)) return [];

        return Directory.GetFiles(migrationsPath, "*.sql")
            .Select(Path.GetFileName)
            .Where(file => file != null && file != CREATE_MIGRATIONS_TABLE_FILE)
            .Select(file => file!)
            .OrderBy(file => file, StringComparer.Ordinal)
            .ToList();
    }

    private List<string> LoadFilesToBeRan(List<string> sqlMigrationsFiles)
    {
        var ranFilesNames = _reader.GetRanMigrationsFiles();
        return sqlMigrationsFiles
            .Where(sqlFile => !ranFilesNames.Contains(sqlFile))
            .ToList();
    }

    private void RunMigrations(List<string> sqlFilesToBeRan)
    {
        var batch = _reader.GetMaxBatch() + 1;
        AddMessage($"running migrations batch: {batch}");
        foreach (var sqlFile in sqlFilesToBeRan)
        {
            AddMessage($"running migration: {sqlFile}");
            _writer.RunMigrationFileAndSave(GetPathSqlFile(sqlFile), sqlFile, batch);
            AddMessage($"saved migration: {sqlFile}");
        }
    }

    private static string GetPathSqlFile(string sqlFile) =>
        Path.Combine(BootPathsEnum.GetPathMigrations(), sqlFile);

    private void AddMessage(string message) => _messages.Add(message);
}
