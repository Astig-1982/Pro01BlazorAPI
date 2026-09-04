namespace ServerManagement.DatabaseServices;

using DatabaseManagement;
using DatabaseManagement.Entities;
using MongoDB.Driver;

public class FootballPointsDatabaseService
{
    private readonly IMongoCollection<Competition> _competitions;

    public FootballPointsDatabaseService(ServerManagementDbContext dbContext)
    {
        _competitions = dbContext.FootballCompetitions;
    }

    public async Task SaveCompetitionsAsync(List<Competition> data)
    { 
        // saves Competitions to the database
        var bulkSave = data.Select(i => new InsertOneModel<Competition>(i)).ToList();
        await _competitions.BulkWriteAsync(bulkSave);
    }
}
