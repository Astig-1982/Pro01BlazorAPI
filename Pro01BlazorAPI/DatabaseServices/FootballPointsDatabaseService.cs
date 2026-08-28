namespace Pro01BlazorAPI.DatabaseServices;

using DatabaseManagement;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Pro01BlazorAPI.Models;

public class FootballPointsDatabaseService(IOptions<ProBlazorDbSettings> proBlazorAPISettings)
{
    private readonly IMongoCollection<Competition> _competitions = new MongoClient(proBlazorAPISettings.Value.ConnectionString)
        .GetDatabase(proBlazorAPISettings.Value.DatabaseName)
        .GetCollection<Competition>(proBlazorAPISettings.Value.CompetitionsCollectionName);

        public async Task SaveCompetitionsAsync(List<Competition> data)
        {
            // saves Competitions to the database
            var bulkSave = data.Select(i => new InsertOneModel<Competition>(i)).ToList();
            await _competitions.BulkWriteAsync(bulkSave);
        }
}

