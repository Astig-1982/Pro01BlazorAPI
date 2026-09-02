namespace DatabaseManagement.Migrations;

using DatabaseManagement.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

public sealed class DbMigrationsService
{
    private const string ExecutingStatus = "Executing";
    private const string CompletedStatus = "Completed";

    private readonly ProBlazorDbContext _dbContext;

    public DbMigrationsService(ProBlazorDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task UpdateDatabaseAsync(CancellationToken cancellationToken = default)
    {
        // The highest stored version determines which migrations still need to run.
        var latestDbVersion = await _dbContext.DbVersions
            .Find(FilterDefinition<DbVersion>.Empty)
            .SortByDescending(dbVersion => dbVersion.Version)
            .FirstOrDefaultAsync(cancellationToken);

        var highestVersion = latestDbVersion?.Version ?? 0;

        if (1 > highestVersion)
        {
            // MongoDB treats creating an index with the same definition and name as an idempotent operation.
            var indexKeys = Builders<DbVersion>.IndexKeys
                .Ascending(dbVersion => dbVersion.Version);

            var indexModel = new CreateIndexModel<DbVersion>(
                indexKeys,
                new CreateIndexOptions { Name = "IX_DbVersions_Version" });

            await _dbContext.DbVersions.Indexes.CreateOneAsync(
                indexModel,
                cancellationToken: cancellationToken);

            // Record the migration as executing before confirming its completion below.
            var migrationRecord = new DbVersion
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Version = 1,
                Description = "Create an ascending index on the Version field in the DbVersions collection.",
                Status = ExecutingStatus
            };

            await _dbContext.DbVersions.InsertOneAsync(
                migrationRecord,
                cancellationToken: cancellationToken);

            await CompleteMigrationIfRecordedAsync(1, cancellationToken);
        }
    }

    private async Task CompleteMigrationIfRecordedAsync(
        int version,
        CancellationToken cancellationToken)
    {
        // This version-based check can be reused by later migrations.
        var migrationRecord = await _dbContext.DbVersions
            .Find(dbVersion => dbVersion.Version == version)
            .FirstOrDefaultAsync(cancellationToken);

        if (migrationRecord is null)
            return;

        var update = Builders<DbVersion>.Update
            .Set(dbVersion => dbVersion.Status, CompletedStatus)
            .Set(dbVersion => dbVersion.AppliedAt, DateTimeOffset.UtcNow);

        await _dbContext.DbVersions.UpdateOneAsync(
            dbVersion => dbVersion.Id == migrationRecord.Id,
            update,
            cancellationToken: cancellationToken);
    }
}
