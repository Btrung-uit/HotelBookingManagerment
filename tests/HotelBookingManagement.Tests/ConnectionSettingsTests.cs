using HotelBookingManagement.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelBookingManagement.Tests;

public class ConnectionSettingsTests
{
    private const string EnvironmentConnection = "Server=EnvServer;Database=EnvDb;Integrated Security=true";
    private const string FileConnection = "Server=FileServer;Database=FileDb;Integrated Security=true";

    [Fact]
    public void ExplicitEnvironmentWinsOverFile()
    {
        string resolved = ConnectionSettings.Resolve(EnvironmentConnection, "missing.json", ".");
        Assert.Equal("EnvDb", new SqlConnectionStringBuilder(resolved).InitialCatalog);
    }

    [Fact]
    public void ReadsExplicitFileWhenEnvironmentNotSet()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize(new { ConnectionString = FileConnection }));
            string resolved = ConnectionSettings.Resolve(null, path, ".");
            Assert.Equal("FileDb", new SqlConnectionStringBuilder(resolved).InitialCatalog);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ReadsDefaultLocalFileInApplicationDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "hotelbooking.local.json");
        try
        {
            File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize(new { ConnectionString = FileConnection }));
            string resolved = ConnectionSettings.Resolve(null, null, directory);
            Assert.Equal("FileDb", new SqlConnectionStringBuilder(resolved).InitialCatalog);
        }
        finally
        {
            File.Delete(path);
            Directory.Delete(directory);
        }
    }

    [Fact]
    public void DefaultFallbackPreservesLegacyConfiguration()
    {
        string absentDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string resolved = ConnectionSettings.Resolve(null, null, absentDirectory);
        Assert.Equal(ConnectionSettings.DefaultConnectionString, resolved);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Server=localhost")]
    [InlineData("invalid-connection")]
    public void InvalidExplicitConfigurationNeverFallsBack(string configuration)
    {
        Assert.Throws<InvalidOperationException>(() => ConnectionSettings.Resolve(configuration, null, "."));
    }

    [Fact]
    public void ExplicitMissingFileFailsInsteadOfUsingDefault()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".json");
        Assert.Throws<InvalidOperationException>(() => ConnectionSettings.Resolve(null, path, "."));
    }

    [Fact]
    public void InvalidJsonFailsWithoutReturningCredentials()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "{Password=secret");
            var error = Assert.Throws<InvalidOperationException>(() => ConnectionSettings.Resolve(null, path, "."));
            Assert.DoesNotContain("secret", error.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
