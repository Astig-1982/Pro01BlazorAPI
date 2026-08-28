
namespace ServerManagement.Models;

public class ServerManagementSettings
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string CompetitionsCollectionName { get; set; } = null!;
}
