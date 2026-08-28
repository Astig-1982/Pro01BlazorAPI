using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseManagement.Models;

public sealed class VersionModel
{
    [BsonId]
    public string Id { get; set; } = null!;

    [BsonElement("sequence")]
    public int Sequence { get; set; }

    [BsonElement("description")]
    public string Description { get; set; } = null!;

    [BsonElement("status")]
    public string Status { get; set; } = null!;

    [BsonElement("startedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime StartedAt { get; set; }

    [BsonElement("completedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? CompletedAt { get; set; }

    [BsonElement("error")]
    public string? Error { get; set; }
}
