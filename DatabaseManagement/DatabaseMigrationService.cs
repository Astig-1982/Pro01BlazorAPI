/*
namespace DatabaseManagement;

using DatabaseManagement.Migrations;
using DatabaseManagement.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

public sealed class DatabaseMigrationService
{
    private const string CompletedStatus = "completed";
    private const string FailedStatus = "failed";
    private const string RunningStatus = "running";

    private readonly IMongoDatabase _database;
    private readonly IMongoCollection<VersionModel> _versions;
    private readonly IReadOnlyCollection<IDatabaseMigration> _migrations;
    private readonly ILogger<DatabaseMigrationService> _logger;

    public DatabaseMigrationService(
        IMongoDatabase database,
        IOptions<ProBlazorDbSettings> settings,
        IEnumerable<IDatabaseMigration> migrations,
        ILogger<DatabaseMigrationService> logger)
    {
        _database = database;
        _versions = database.GetCollection<VersionModel>(settings.Value.MigrationsCollectionName);
        _migrations = migrations.ToArray();
        _logger = logger;
    }

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        // Validate the code-defined migrations before reading or changing migration history.
        var orderedMigrations = ValidateAndOrderMigrations();

        // Read the stored history once because migrations are executed sequentially in this process.
        var history = await _versions.Find(FilterDefinition<VersionModel>.Empty)
            .ToListAsync(cancellationToken);

        ValidateHistory(history, orderedMigrations);

        var completedMigrationIds = history
            .Where(version => version.Status == CompletedStatus)
            .Select(version => version.Id)
            .ToHashSet(StringComparer.Ordinal);

        var pendingMigrations = orderedMigrations
            .Where(migration => !completedMigrationIds.Contains(migration.Id))
            .ToArray();

        if (pendingMigrations.Length == 0)
        {
            _logger.LogInformation("The database is already at the latest migration version.");
            return;
        }

        // Stop at the first failure so a later migration never runs before its prerequisite.
        foreach (var migration in pendingMigrations)
        {
            await RunMigrationAsync(migration, cancellationToken);
        }
    }

    private IReadOnlyList<IDatabaseMigration> ValidateAndOrderMigrations()
    {
        // Sequence numbers establish execution order; IDs provide stable history keys.
        var orderedMigrations = _migrations.OrderBy(migration => migration.Sequence).ToArray();

        if (orderedMigrations.Any(migration => migration.Sequence <= 0))
        {
            throw new InvalidOperationException("Migration sequence numbers must be greater than zero.");
        }

        if (orderedMigrations.GroupBy(migration => migration.Id, StringComparer.Ordinal).Any(group => group.Count() > 1))
        {
            throw new InvalidOperationException("Migration IDs must be unique.");
        }

        if (orderedMigrations.GroupBy(migration => migration.Sequence).Any(group => group.Count() > 1))
        {
            throw new InvalidOperationException("Migration sequence numbers must be unique.");
        }

        return orderedMigrations;
    }

    private static void ValidateHistory(
        IReadOnlyCollection<VersionModel> history,
        IReadOnlyCollection<IDatabaseMigration> migrations)
    {
        // Refuse to continue if completed history no longer matches the migrations in source control.
        var migrationsById = migrations.ToDictionary(migration => migration.Id, StringComparer.Ordinal);

        foreach (var completedVersion in history.Where(version => version.Status == CompletedStatus))
        {
            if (!migrationsById.TryGetValue(completedVersion.Id, out var migration) ||
                migration.Sequence != completedVersion.Sequence)
            {
                throw new InvalidOperationException(
                    $"Completed migration '{completedVersion.Id}' does not match the current migration definitions.");
            }
        }
    }

    private async Task RunMigrationAsync(
        IDatabaseMigration migration,
        CancellationToken cancellationToken)
    {
        var startedAt = DateTime.UtcNow;

        // Replace or create the history entry so a previously failed migration can be retried safely.
        var runningVersion = new VersionModel
        {
            Id = migration.Id,
            Sequence = migration.Sequence,
            Description = migration.Description,
            Status = RunningStatus,
            StartedAt = startedAt,
            CompletedAt = null,
            Error = null
        };

        await _versions.ReplaceOneAsync(
            version => version.Id == migration.Id,
            runningVersion,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);

        _logger.LogInformation(
            "Running migration {Sequence}: {MigrationId} - {Description}",
            migration.Sequence,
            migration.Id,
            migration.Description);

        try
        {
            // The migration owns its database changes; the service only coordinates order and history.
            await migration.UpAsync(_database, cancellationToken);

            var completedUpdate = Builders<VersionModel>.Update
                .Set(version => version.Status, CompletedStatus)
                .Set(version => version.CompletedAt, DateTime.UtcNow)
                .Set(version => version.Error, null);

            await _versions.UpdateOneAsync(
                version => version.Id == migration.Id,
                completedUpdate,
                cancellationToken: cancellationToken);

            _logger.LogInformation("Migration {MigrationId} completed successfully.", migration.Id);
        }
        catch (Exception exception)
        {
            // Save the failure details before rethrowing so the next run can identify and retry it.
            var failedUpdate = Builders<VersionModel>.Update
                .Set(version => version.Status, FailedStatus)
                .Set(version => version.CompletedAt, DateTime.UtcNow)
                .Set(version => version.Error, exception.ToString());

            await _versions.UpdateOneAsync(
                version => version.Id == migration.Id,
                failedUpdate,
                cancellationToken: CancellationToken.None);

            _logger.LogError(exception, "Migration {MigrationId} failed.", migration.Id);
            throw;
        }
    }
}
*/
