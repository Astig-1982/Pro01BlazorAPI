using DatabaseManagement.Entities;
using MongoDB.Driver;

namespace DatabaseManagement;

public sealed class ServerManagementDbContext
{
    public IMongoCollection<Competition> FootballCompetitions { get; }

    public ServerManagementDbContext(IMongoDatabase database)
    {
        FootballCompetitions = database.GetCollection<Competition>(nameof(FootballCompetitions));
    }
}
