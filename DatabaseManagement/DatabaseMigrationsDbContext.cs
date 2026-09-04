using DatabaseManagement.Entities;
using MongoDB.Driver;

namespace DatabaseManagement;

public sealed class DatabaseMigrationsDbContext
{
    public IMongoCollection<DbVersion> DbVersions { get; }

    public DatabaseMigrationsDbContext(IMongoDatabase database)
    {
        DbVersions = database.GetCollection<DbVersion>(nameof(DbVersions));
    }
}
