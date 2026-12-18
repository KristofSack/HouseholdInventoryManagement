using HouseholdInventoryManagement.Api.Data;
using HouseholdInventoryManagement.Api.Dtos.StorageLocation;
using HouseholdInventoryManagement.Api.Models;

namespace HouseholdInventoryManagement.Api.Endpoints;

public static class StorageLocationsEndpoints
{
    #region Endpoint Names
    private const string STORAGELOCATIONS_ENDPOINT = "/storage-locations";
    private const string GET_STORAGELOCATIONS_BY_ID_ENDPOINT = "GetStorageLocationById";
    #endregion Endpoint Names


    #region Temporary test data
    private static List<StorageLocationDto> storageLocations = new List<StorageLocationDto>()
    {
        new StorageLocationDto(1, "Kast 1", null),
        new StorageLocationDto(2, "Kast 2", null),
        new StorageLocationDto(3, "Kast 3", null),
        new StorageLocationDto(4, "Kast 4", null)
    };
    #endregion Temporary test data


    /// <summary>
    /// Maps the storage locations endpoints to the given WebApplication instance.
    /// </summary>
    /// <param name="app">The WebApplication instance to map the endpoints to.</param>
    public static void MapStorageLocationsEndpoints(this WebApplication app)
    {
        // Get all storage locations
        app.MapGet(STORAGELOCATIONS_ENDPOINT, (HouseholdInventoryContext householdInventory) => 
        {
            var storageLocationsFromDb = householdInventory.StorageLocations.ToList();

            var storageLocations = storageLocationsFromDb.Select(sl => new StorageLocationDto(sl.Id, sl.Name, sl.ParentLocationId)).ToList();

            return Results.Ok(storageLocations);
        });

        // Get a storage location by ID
        app.MapGet($"{STORAGELOCATIONS_ENDPOINT}/{{id}}", (int id, HouseholdInventoryContext householdInventory) =>
        {
            //var storageLocation = storageLocations.FirstOrDefault(sl => sl.Id == id);
            var storageLocation = householdInventory.StorageLocations.FirstOrDefault(sl => sl.Id == id);
            if (storageLocation is null) return Results.NotFound();

            var returnStorageLocation = new StorageLocationDto(Id: storageLocation.Id, Name: storageLocation.Name, ParentLocationId: storageLocation.ParentLocationId);
            return Results.Ok(returnStorageLocation);
        }).WithName(GET_STORAGELOCATIONS_BY_ID_ENDPOINT);


        // Create a new storage location
        app.MapPost(STORAGELOCATIONS_ENDPOINT, (SaveStorageLocationDto storageLocation, HouseholdInventoryContext householdInventory) =>
            {
                StorageLocation newStorageLocation = new StorageLocation()
                {
                    Name = storageLocation.Name,
                    ParentLocationId = storageLocation.ParentLocationId
                };

                householdInventory.StorageLocations.Add(newStorageLocation);
                householdInventory.SaveChanges();

                return Results.CreatedAtRoute(GET_STORAGELOCATIONS_BY_ID_ENDPOINT, new { id = newStorageLocation.Id }, newStorageLocation);
            }
        );

        // Update a storage location by ID
        app.MapPut($"{STORAGELOCATIONS_ENDPOINT}/{{id}}", (int id, SaveStorageLocationDto storageLocation, HouseholdInventoryContext householdInventory) =>
        {
           
            var existingStorageLocation = householdInventory.StorageLocations.Find(id);

            if (existingStorageLocation is null) return Results.NotFound();

            existingStorageLocation.Name = storageLocation.Name;
            existingStorageLocation.ParentLocationId = storageLocation.ParentLocationId;
            householdInventory.SaveChanges();

            return Results.NoContent();
        });

        // Delete a storage location by ID
        app.MapDelete($"{STORAGELOCATIONS_ENDPOINT}/{{id}}", (int id, HouseholdInventoryContext householdInventory) => 
            {
                var storageLocation = householdInventory.StorageLocations.Find(id);

                if (storageLocation is null) return Results.NotFound();
                householdInventory.Remove(storageLocation);
                householdInventory.SaveChanges();
                
                return Results.NoContent();
            });
    }
}
