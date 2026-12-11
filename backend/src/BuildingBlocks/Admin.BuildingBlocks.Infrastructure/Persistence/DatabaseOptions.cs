namespace Admin.BuildingBlocks.Infrastructure.Persistence;

public enum DatabaseProvider
{
    SqlServer = 0,
    PostgreSql = 1,
}

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    /// <summary>Which database engine to use. Switch with <c>Database__Provider</c>.</summary>
    public DatabaseProvider Provider { get; set; } = DatabaseProvider.SqlServer;

    /// <summary>One connection string per provider, keyed by provider name (SqlServer / PostgreSql).</summary>
    public Dictionary<string, string> ConnectionStrings { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public bool ApplyMigrationsOnStartup { get; set; }

    public bool EnableSensitiveDataLogging { get; set; }

    public string ConnectionString =>
        ConnectionStrings.TryGetValue(Provider.ToString(), out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidOperationException(
                $"No connection string configured for provider '{Provider}'. Set 'Database:ConnectionStrings:{Provider}'.");
}
