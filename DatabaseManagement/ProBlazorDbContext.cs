using DatabaseManagement.Entities;
using MongoDB.Driver;

namespace DatabaseManagement;

public sealed class ProBlazorDbContext
{
    public IMongoCollection<Competition> FootballCompetitions { get; }

    public IMongoCollection<DbVersion> DbVersions { get; }

    public ProBlazorDbContext(IMongoDatabase database)
    {
        FootballCompetitions = database.GetCollection<Competition>(nameof(FootballCompetitions));
        DbVersions = database.GetCollection<DbVersion>(nameof(DbVersions));
    }
}
