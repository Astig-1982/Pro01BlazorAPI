namespace DatabaseMigrations.Migrations;

using DatabaseManagement;
using DatabaseManagement.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

/// <summary>
/// Applies pending database migrations in version order.
/// </summary>
public sealed class DbMigrationsService
{
    private const string ExecutingStatus = "Executing";
    private const string CompletedStatus = "Completed";

    private readonly DatabaseMigrationsDbContext _dbContext;

    /// <summary>
    /// Creates a database migration service using the application database context.
    /// </summary>
    public DbMigrationsService(DatabaseMigrationsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Applies migrations newer than the highest recorded database version.
    /// </summary>
    public async Task UpdateDatabaseAsync(CancellationToken cancellationToken = default)
    {
        // don't execute migrations if there are duplicate versions in the DbVersions collection
        if (!await VersionIsUnique(cancellationToken))
            return;

        // The highest stored version determines which migrations still need to run.
        var latestDbVersion = await _dbContext.DbVersions
            .Find(FilterDefinition<DbVersion>.Empty)
            .SortByDescending(dbVersion => dbVersion.Version)
            .FirstOrDefaultAsync(cancellationToken);

        var highestVersion = latestDbVersion?.Version ?? 0;

        if (1 > highestVersion)
        {
            // create index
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

    /// <summary>
    /// Checks whether every migration version occurs only once.
    /// </summary>
    private async Task<bool> VersionIsUnique(CancellationToken cancellationToken)
    {
        // Check that there aren't multiple instances of Version in collection as this field needs to be unique.
        var duplicateVersion = await _dbContext.DbVersions
            .Aggregate()
            .Group(new BsonDocument
            {
                { "_id", "$Version" },
                { "count", new BsonDocument("$sum", 1) }
            })
            .Match(new BsonDocument("count", new BsonDocument("$gt", 1)))
            .Limit(1)
            .FirstOrDefaultAsync(cancellationToken);

        if (duplicateVersion is not null)
        {
            Console.WriteLine($"Database migration could not be executed because version {duplicateVersion["_id"]} has multiple records.");
            return false;
        }

        return true;
    }

    /// <summary>
    /// Marks a recorded migration as completed and sets its application time.
    /// </summary>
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
