namespace ServerManagement.API;

/// <summary>
/// This class contains the endpoints for internal API requests i.e. requests to the database
/// </summary>
public static class APIEndpoints
{
    /// <summary>
    /// Registers all services related to API requests
    /// </summary>
    public static IServiceCollection UseApiEndpoints(this IServiceCollection services)
    {
        // Add API endpoint definitions here
        return services;
    }
    
    /// <summary>
    /// Registers all services related to API requests
    /// </summary>
    public static WebApplication ManageAPIEndpoints(this WebApplication app)
    {
        // Add API endpoint management logic here
        return app;
    }
}
