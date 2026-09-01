namespace DatabaseManagement.Migrations;

public sealed class DbMigrationsService
{
    private readonly ProBlazorDbContext _dbContext;

    public DbMigrationsService(ProBlazorDbContext dbContext)
    {
        _dbContext = dbContext;
    }
}
