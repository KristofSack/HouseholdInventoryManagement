using HouseholdInventoryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseholdInventoryManagement.Api.Data;

public class HouseholdInventoryContext(DbContextOptions<HouseholdInventoryContext> options) : DbContext(options)
{
    /// <summary>
    /// Retrieves the set of storage locations from the database.
    /// </summary>
    public DbSet<StorageLocation> StorageLocations => Set<StorageLocation>();

    public DbSet<Item> Items => Set<Item>();

    public DbSet<ItemCategory> ItemCategories => Set<ItemCategory>();
}
