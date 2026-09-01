using DatabaseManagement;
using DatabaseManagement.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = Host.CreateApplicationBuilder(args);

// Bind the MongoDB settings from appsettings.json so the migration project can run independently.
builder.Services.Configure<ProBlazorDbSettings>(
    builder.Configuration.GetSection(ProBlazorDbSettings.SectionName));

// Use one MongoDB client and database instance for the lifetime of this short-lived application.
builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<ProBlazorDbSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton(serviceProvider =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<ProBlazorDbSettings>>().Value;
    var client = serviceProvider.GetRequiredService<IMongoClient>();
    return client.GetDatabase(settings.DatabaseName);
});

builder.Services.AddSingleton<ProBlazorDbContext>();
builder.Services.AddSingleton<DbMigrationsService>();


using var host = builder.Build();

// DatabaseMigrationService and individual migrations will be registered and invoked in a later step.
