namespace DatabaseManagement;

public sealed class DatabaseSettings
{
    // This section name keeps the console project's MongoDB settings grouped together.
    public const string SectionName = "DatabaseSettings";

    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string MigrationsCollectionName { get; set; } = null!;
}
