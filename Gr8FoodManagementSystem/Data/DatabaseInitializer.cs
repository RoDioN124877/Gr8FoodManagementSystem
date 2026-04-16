using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Data;

public static class DatabaseInitializer
{
    private static bool _isInitialized;

    public static void InitializeDatabase()
    {
        if (_isInitialized)
        {
            return;
        }

        var scriptDirectory = ResolveScriptDirectory();

        EnsureDatabaseExists(Path.Combine(scriptDirectory, "01_CreateDatabase.sql"));
        RunScript(DatabaseConfiguration.GetApplicationConnectionString(), Path.Combine(scriptDirectory, "02_CreateTables.sql"));
        RunScript(DatabaseConfiguration.GetApplicationConnectionString(), Path.Combine(scriptDirectory, "03_SeedData.sql"));
        _isInitialized = true;
    }

    private static string ResolveScriptDirectory()
    {
        var baseDirectoryPath = Path.Combine(AppContext.BaseDirectory, "Database");
        if (Directory.Exists(baseDirectoryPath))
        {
            return baseDirectoryPath;
        }

        var currentDirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Database");
        if (Directory.Exists(currentDirectoryPath))
        {
            return currentDirectoryPath;
        }

        throw new FileNotFoundException("Database script directory was not found.");
    }

    private static void EnsureDatabaseExists(string createDatabaseScriptPath)
    {
        using var connection = new SqlConnection(DatabaseConfiguration.GetMasterConnectionString());
        connection.Open();

        if (DatabaseExists(connection))
        {
            return;
        }

        if (TryAttachExistingDatabase(connection))
        {
            return;
        }

        RunScript(connection.ConnectionString, createDatabaseScriptPath);

        if (!DatabaseExists(connection) && !TryAttachExistingDatabase(connection))
        {
            throw new InvalidOperationException("Database initialization failed because the database could not be created or attached.");
        }
    }

    private static void RunScript(string connectionString, string scriptPath)
    {
        if (!File.Exists(scriptPath))
        {
            throw new FileNotFoundException($"Database script not found: {scriptPath}");
        }

        var script = File.ReadAllText(scriptPath);
        var batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

        using var connection = new SqlConnection(connectionString);
        connection.Open();

        foreach (var batch in batches)
        {
            if (string.IsNullOrWhiteSpace(batch))
            {
                continue;
            }

            using var command = connection.CreateCommand();
            command.CommandText = batch;
            command.ExecuteNonQuery();
        }
    }

    private static bool DatabaseExists(SqlConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE [name] = @DatabaseName;";
        command.Parameters.AddWithValue("@DatabaseName", DatabaseConfiguration.DatabaseName);
        return Convert.ToInt32(command.ExecuteScalar() ?? 0) > 0;
    }

    private static bool TryAttachExistingDatabase(SqlConnection connection)
    {
        foreach (var candidate in GetDatabaseFileCandidates())
        {
            if (!File.Exists(candidate.DataFilePath))
            {
                continue;
            }

            try
            {
                AttachDatabase(connection, candidate.DataFilePath, candidate.LogFilePath);
                if (DatabaseExists(connection))
                {
                    return true;
                }
            }
            catch (SqlException)
            {
            }
        }

        return false;
    }

    private static IEnumerable<(string DataFilePath, string? LogFilePath)> GetDatabaseFileCandidates()
    {
        var databaseFileName = $"{DatabaseConfiguration.DatabaseName}.mdf";
        var logFileName = $"{DatabaseConfiguration.DatabaseName}_log.ldf";

        var candidateDirectories = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            AppContext.BaseDirectory,
            Directory.GetCurrentDirectory()
        }
        .Where(path => !string.IsNullOrWhiteSpace(path))
        .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var directory in candidateDirectories)
        {
            var dataFilePath = Path.Combine(directory, databaseFileName);
            var logFilePath = Path.Combine(directory, logFileName);
            yield return (dataFilePath, File.Exists(logFilePath) ? logFilePath : null);
        }
    }

    private static void AttachDatabase(SqlConnection connection, string dataFilePath, string? logFilePath)
    {
        var escapedDatabaseName = DatabaseConfiguration.DatabaseName.Replace("]", "]]");
        var escapedDataFilePath = dataFilePath.Replace("'", "''");
        var attachSql = logFilePath == null
            ? $"CREATE DATABASE [{escapedDatabaseName}] ON (FILENAME = N'{escapedDataFilePath}') FOR ATTACH_REBUILD_LOG;"
            : $"CREATE DATABASE [{escapedDatabaseName}] ON (FILENAME = N'{escapedDataFilePath}'), (FILENAME = N'{logFilePath.Replace("'", "''")}') FOR ATTACH;";

        using var command = connection.CreateCommand();
        command.CommandText = attachSql;
        command.ExecuteNonQuery();
    }
}
