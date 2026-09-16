using DatabaseManagement;
using DatabaseMigrations.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = Host.CreateApplicationBuilder(args);

// -------------------- Create database connection for this project -------------

// Bind the MongoDB settings from appsettings.json so the migration project can run independently.
builder.Services.Configure<ProBlazorDbSettings>(
    builder.Configuration.GetSection(ProBlazorDbSettings.SectionName));

// Use one MongoDB client and database instance for the lifetime of this short-lived application.
builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<ProBlazorDbSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(serviceProvider =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<ProBlazorDbSettings>>().Value;
    var client = serviceProvider.GetRequiredService<IMongoClient>();
    return client.GetDatabase(settings.DatabaseName);
});

// -------------------- Finished creating database connection for this project -------------

// we are registering the context as a singleton to prevent a new client/connection pool from being created for every context or request
builder.Services.AddSingleton<DatabaseMigrationsDbContext>(); 
builder.Services.AddSingleton<DbMigrationsService>();

using var host = builder.Build();

// execute migrations
var dbMigrationsService = host.Services.GetRequiredService<DbMigrationsService>();

try
{
    await dbMigrationsService.UpdateDatabaseAsync();
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    return 1;
}