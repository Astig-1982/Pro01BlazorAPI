using DatabaseManagement;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ServerManagement.API;
using ServerManagement.Components;
using ServerManagement.DatabaseServices;
using ServerManagement.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


// -------------------- Create database connection for this project -------------
builder.Services.Configure<ProBlazorDbSettings>(
    builder.Configuration.GetSection("ServerManagementSettings"));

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
builder.Services.AddSingleton<ServerManagementDbContext>();
builder.Services.AddHttpClient<FootballAPIService>();
builder.Services.AddSingleton<FootballPointsDatabaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
