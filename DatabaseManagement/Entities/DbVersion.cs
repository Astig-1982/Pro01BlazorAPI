using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseManagement.Entities;

public class DbVersion
{
    [BsonId]
    public string? Id { get; set; }
    public int? Version { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
    public DateTimeOffset AppliedAt { get; set; }
}
