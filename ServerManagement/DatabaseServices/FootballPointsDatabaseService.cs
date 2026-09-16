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
        // make sure we only save records that don't already exist in the database
        var bulkSave = data
            .Where(competition => competition.DatabaseId is null)
            .Select(competition => new InsertOneModel<Competition>(competition))
            .ToList<WriteModel<Competition>>();

        if (bulkSave.Count == 0)
            return;

        await _competitions.BulkWriteAsync(bulkSave);
        Console.WriteLine($"{bulkSave.Count} competitions saved to the database.");
    }
}
