

using HouseholdInventoryManagement.Api.Data;
using HouseholdInventoryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;


namespace HouseholdInventoryManagement.Api.Extensions;

/// <summary>
/// Provides extension methods for configuring the WebApplicationBuilder.
/// </summary>
public static class WebApplicationBuilderExtensions
{
    /// <summary>
    /// Adds the necessary services to the WebApplicationBuilder.
    /// </summary>
    /// <param name="builder"></param>
    public static void AddServices (this WebApplicationBuilder builder)
    {
        //Add validation for the json input
        builder.Services.AddValidation();
        //Add the database context using SQLite
        builder.Services.AddSqlite<HouseholdInventoryContext>(builder.Configuration.GetConnectionString("HouseholdInventory"), optionsAction: options => ConfigureSeeding(options));
        
    }

    /// <summary>
    /// Configures the database seeding for the DbContext options. This ensures that initial data is populated in the database if it does not already exist.
    /// </summary>
    /// <param name="options"></param>
    /// <returns></returns>
    private static DbContextOptionsBuilder ConfigureSeeding(DbContextOptionsBuilder options)
    {
        options.UseSeeding((context, _) =>
        {
           SeedStorageLocations((HouseholdInventoryContext)context);
           SeedItems((HouseholdInventoryContext)context);
           SeedItemCategories((HouseholdInventoryContext)context);

           context.SaveChanges();
         });
        return options;
    }

    /// <summary>
    /// Seeds the storage locations in the database if the table does not already exist.
    /// </summary>
    /// <param name="context"></param>
    private static void SeedStorageLocations(HouseholdInventoryContext context)
    {
        if (!context.StorageLocations.Any())
        {
            context.StorageLocations.AddRange(
                new StorageLocation { Name = "Kast 1" },
                new StorageLocation { Name = "Kast 2" },
                new StorageLocation { Name = "Kast 3" },
                new StorageLocation { Name = "Kast 4" }
            );
        }
    }

    private static void SeedItems(HouseholdInventoryContext context)
    {
        if (!context.Items.Any())
        {
            context.Items.AddRange(
                new Item { Name = "Chips paprika" },
                new Item { Name = "Chips zout" },
                new Item { Name = "Spaghetti" },
                new Item { Name = "Rijst" },
                new Item { Name = "Macaroni" },
                new Item { Name = "Bloem" },
                new Item { Name = "Suiker" },
                new Item { Name = "Zout" },
                new Item { Name = "Olijfolie" },
                new Item { Name = "Zonnebloemolie" },
                new Item { Name = "Tomatenpuree" },
                new Item { Name = "Gepelde tomaten" },
                new Item { Name = "Tonijn in blik" },
                new Item { Name = "Maïs in blik" },
                new Item { Name = "Melk" },
                new Item { Name = "Water plat" },
                new Item { Name = "Water bruis" },
                new Item { Name = "Cola" },
                new Item { Name = "Sinaasappelsap" },
                new Item { Name = "Koffie" },
                new Item { Name = "Thee" },
                new Item { Name = "Appels" },
                new Item { Name = "Bananen" },
                new Item { Name = "Sinaasappels" },
                new Item { Name = "Aardappelen" },
                new Item { Name = "Wortelen" },
                new Item { Name = "Uien" },
                new Item { Name = "Eieren" },
                new Item { Name = "Boter" },
                new Item { Name = "Kaas" },
                new Item { Name = "Yoghurt" },
                new Item { Name = "Diepvriespizza" },
                new Item { Name = "Diepvriesfrieten" },
                new Item { Name = "Afwasmiddel" },
                new Item { Name = "Wasmiddel" },
                new Item { Name = "Toiletpapier" },
                new Item { Name = "Keukenrol" }
            );
        }
    }


    private static void SeedItemCategories(HouseholdInventoryContext context)
    {
        if (!context.ItemCategories.Any())
        {
            context.ItemCategories.AddRange(
                new ItemCategory { Name = "Dranken" },
                new ItemCategory { Name = "Droge voeding" },
                new ItemCategory { Name = "Fruit" },
                new ItemCategory { Name = "Groenten" },
                new ItemCategory { Name = "Zuivel" },
                new ItemCategory { Name = "Vlees" },
                new ItemCategory { Name = "Vis" },
                new ItemCategory { Name = "Diepvriesproducten" },
                new ItemCategory { Name = "Conserven" },
                new ItemCategory { Name = "Snacks" },
                new ItemCategory { Name = "Ontbijt" },
                new ItemCategory { Name = "Kruiden en specerijen" },
                new ItemCategory { Name = "Oliën en sauzen" },
                new ItemCategory { Name = "Schoonmaakproducten" },
                new ItemCategory { Name = "Huishoudartikelen" },
                new ItemCategory { Name = "Persoonlijke verzorging" }
            );
        }
    }
}
