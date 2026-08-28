using MongoDB.Driver;

namespace DatabaseManagement.Migrations;

public interface IDatabaseMigration
{
    // The stable ID is stored as the _id of the migration history record.
    string Id { get; }

    // The sequence controls the order in which pending migrations are executed.
    int Sequence { get; }

    // The description explains the database change in logs and migration history.
    string Description { get; }

    // Each implementation applies one forward-only database change.
    Task UpAsync(IMongoDatabase database, CancellationToken cancellationToken);
}
