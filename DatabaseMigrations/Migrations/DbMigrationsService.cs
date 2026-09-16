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
        Console.WriteLine("Starting database migrations...");

        // don't execute migrations if there are duplicate versions in the DbVersions collection
        if (!await VersionIsUnique(cancellationToken))
            throw new InvalidOperationException("Database migration could not be executed because there are duplicate version records in the DbVersions collection.");

        // The highest stored version determines which migrations still need to run.
        var latestDbVersion = await _dbContext.DbVersions
            .Find(FilterDefinition<DbVersion>.Empty)
            .SortByDescending(dbVersion => dbVersion.Version)
            .FirstOrDefaultAsync(cancellationToken);

        var highestVersion = latestDbVersion?.Version ?? 0;
        var hasPendingMigrations = false;

        if (1 > highestVersion)
        {
            hasPendingMigrations = true;
            Console.WriteLine("Applying migration for version 1...");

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

            Console.WriteLine("Migration for version 1 completed successfully.");
        }

        if (!hasPendingMigrations)
            Console.WriteLine("No new migrations were applied. The database is already up to date.");

        Console.WriteLine("Database migrations completed successfully.");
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
            return false;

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
