using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace HotelBookingManagement.Data.Database;

/// <summary>Resolves database settings without logging connection-string credentials.</summary>
public static class ConnectionSettings
{
    public const string DefaultConnectionString =
        @"Server=localhost\SQL2025DEV;Database=HotelBookingDB;Integrated Security=True;TrustServerCertificate=True;";

    public const string ConnectionVariable = "HOTELBOOKING_CONNECTION_STRING";
    public const string ConfigFileVariable = "HOTELBOOKING_CONFIG_FILE";

    public static string Resolve()
    {
        return Resolve(
            Environment.GetEnvironmentVariable(ConnectionVariable),
            Environment.GetEnvironmentVariable(ConfigFileVariable),
            AppContext.BaseDirectory);
    }

    // Explicit inputs also allow configuration tests without changing process-wide environment.
    public static string Resolve(string? environmentConnection, string? configFile, string baseDirectory)
    {
        if (environmentConnection is not null)
            return Validate(environmentConnection, ConnectionVariable);

        if (configFile is not null && string.IsNullOrWhiteSpace(configFile))
            throw new InvalidOperationException($"{ConfigFileVariable} must name a configuration file.");

        string path = configFile is null
            ? Path.Combine(baseDirectory, "hotelbooking.local.json")
            : Path.GetFullPath(configFile);

        if (configFile is null && !File.Exists(path))
            return DefaultConnectionString;

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            if (document.RootElement.ValueKind != JsonValueKind.Object ||
                !document.RootElement.TryGetProperty("ConnectionString", out var value) ||
                value.ValueKind != JsonValueKind.String)
                throw new InvalidOperationException("The configuration file must contain a string ConnectionString property.");

            return Validate(value.GetString(), "configuration file");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new InvalidOperationException("The database configuration file could not be read or parsed.");
        }
    }

    private static string Validate(string? connectionString, string source)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException($"Database configuration from {source} is empty.");

        SqlConnectionStringBuilder builder;
        try
        {
            builder = new SqlConnectionStringBuilder(connectionString);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException($"Database configuration from {source} is invalid.");
        }

        if (string.IsNullOrWhiteSpace(builder.DataSource) || string.IsNullOrWhiteSpace(builder.InitialCatalog))
            throw new InvalidOperationException($"Database configuration from {source} must specify a server and database.");

        return builder.ConnectionString;
    }
}
