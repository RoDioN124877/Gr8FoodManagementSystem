using Microsoft.Data.SqlClient;

namespace Gr8FoodManagementSystem.Utilities;

public static class DatabaseConfiguration
{
    public const string DatabaseName = "Gr8FoodManagementSystemDb";

    private static string? _resolvedConnectionTemplate;

    public static string GetMasterConnectionString()
    {
        return BuildConnectionString("master");
    }

    public static string GetApplicationConnectionString()
    {
        return BuildConnectionString(DatabaseName);
    }

    private static string BuildConnectionString(string databaseName)
    {
        var template = ResolveConnectionTemplate();
        return string.Format(template, databaseName);
    }

    private static string ResolveConnectionTemplate()
    {
        if (!string.IsNullOrWhiteSpace(_resolvedConnectionTemplate))
        {
            return _resolvedConnectionTemplate;
        }

        foreach (var candidate in GetConnectionTemplates())
        {
            try
            {
                using var connection = new SqlConnection(string.Format(candidate, "master"));
                connection.Open();
                _resolvedConnectionTemplate = candidate;
                return _resolvedConnectionTemplate;
            }
            catch
            {
            }
        }

        throw new InvalidOperationException(
            "No reachable SQL Server instance was found. Install SQL Server LocalDB or SQLEXPRESS, or set the GR8FOOD_SQL_SERVER environment variable / Database\\server.override.txt file to a reachable instance name.");
    }

    private static IEnumerable<string> GetConnectionTemplates()
    {
        var connectionStringOverride = Environment.GetEnvironmentVariable("GR8FOOD_SQL_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(connectionStringOverride))
        {
            yield return connectionStringOverride.Trim();
        }

        var fromEnvironment = Environment.GetEnvironmentVariable("GR8FOOD_SQL_SERVER");
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            yield return BuildServerTemplate(fromEnvironment.Trim());
        }

        var fromFile = ReadServerOverrideFromFile();
        if (!string.IsNullOrWhiteSpace(fromFile))
        {
            if (fromFile.Contains("Initial Catalog=", StringComparison.OrdinalIgnoreCase))
            {
                yield return fromFile;
            }
            else
            {
                yield return BuildServerTemplate(fromFile);
            }
        }

        yield return BuildServerTemplate(@"(LocalDB)\MSSQLLocalDB");
        yield return BuildServerTemplate(@"lpc:.\SQLEXPRESS");
        yield return BuildServerTemplate(@"lpc:localhost\SQLEXPRESS");
        yield return BuildServerTemplate(@".\SQLEXPRESS");
        yield return BuildServerTemplate(@"(local)\SQLEXPRESS");
        yield return BuildServerTemplate(@"localhost\SQLEXPRESS");
        yield return BuildServerTemplate(@"np:\\.\pipe\MSSQL$SQLEXPRESS\sql\query");
    }

    private static string? ReadServerOverrideFromFile()
    {
        var candidatePaths = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Database", "server.override.txt"),
            Path.Combine(Directory.GetCurrentDirectory(), "Database", "server.override.txt")
        };

        foreach (var path in candidatePaths)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            var value = File.ReadAllText(path).Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }

    private static string BuildServerTemplate(string serverName)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = serverName,
            InitialCatalog = "{0}",
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            Encrypt = false,
            ConnectTimeout = 10
        };

        return builder.ConnectionString;
    }
}
