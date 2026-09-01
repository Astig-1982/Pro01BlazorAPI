namespace DatabaseManagement;

public sealed class ProBlazorDbSettings
{
    // This section name keeps the console project's MongoDB settings grouped together.
    public const string SectionName = "ProBlazorDbSettings";

    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string CompetitionsCollectionName { get; set; } = null!;
    public string DbVersionsCollectionName { get; set; } = null!;
}
