

using HouseholdInventoryManagement.Api.Data;
using Microsoft.EntityFrameworkCore;


namespace HouseholdInventoryManagement.Api.Extensions;

/// <summary>
/// Provides extension methods for configuring the WebApplication.
/// </summary>
public static class WebApplicationExtensions
{

    /// <summary>
    /// Migrates the database to the latest version by applying any pending migrations. This ensures that the database schema is up-to-date with the application's model.
    /// </summary>
    /// <param name="app"></param>
    public static void MigrateDb(this WebApplication app)
    {
        //Create a scope for the WebApplication to access the scoped services
        //Dispose the scope (and existing scoped services) when exiting the method through the 'using' statement
        using var scope = app.Services.CreateScope();
        //[Required] For the migration to work, the HouseholdInventoryContext must be registered in the service provider. (else GetRequiredService will throw an exception)
        //Find the service for the DbContext in the service provider and create an instance of it
        var context = scope.ServiceProvider.GetRequiredService<HouseholdInventoryContext>();
        //Check if the database exists and apply any pending migrations
        context.Database.Migrate();
    }
}
