
using HouseholdInventoryManagement.Api.Data;
using HouseholdInventoryManagement.Api.Dtos.Item;
using HouseholdInventoryManagement.Api.Models;

namespace HouseholdInventoryManagement.Api.Endpoints;

public static class ItemEndpoints
{

    private const string ITEM_ENDPOINT = "/items";
    private const string GET_ITEM_BY_ID_ENDPOINT= "GetItemById";

    public static void MapItemEndpoints(this WebApplication app)
    {
        app.MapGet(ITEM_ENDPOINT, (HouseholdInventoryContext householdInventory) =>
        {
            var returnItems = householdInventory.Items.Select(i => new ItemDto(Id: i.Id, Name: i.Name));
            return (returnItems is null) ? Results.NotFound() : Results.Ok(returnItems);
        });

        app.MapGet($"{ITEM_ENDPOINT}/{{id}}", (int id, HouseholdInventoryContext householdInventory) =>
        {
            var dbItem = householdInventory.Items.Find(id);
            if (dbItem is null) return Results.NotFound();

            var returnItem = new ItemDto(Id: dbItem.Id, Name: dbItem.Name);
            return Results.Ok(returnItem);
        }).WithName(GET_ITEM_BY_ID_ENDPOINT);

        app.MapPost(ITEM_ENDPOINT, (SaveItemDto newItem, HouseholdInventoryContext householdInventory) =>
        {
            var newDbItem = new Item() {Name = newItem.Name};
            householdInventory.Items.Add(newDbItem);
            
            
            //DONT FORGET TO SAVE THE CHANGES!
            householdInventory.SaveChanges();

            return Results.CreatedAtRoute(GET_ITEM_BY_ID_ENDPOINT, new { id = newDbItem.Id },newDbItem);

        });

        app.MapPut($"{ITEM_ENDPOINT}/{{id}}", (int id, HouseholdInventoryContext householdInventory, SaveItemDto item) =>
        {
            var itemToUpdate = householdInventory.Items.Find(id); 
            
            if (itemToUpdate is null) return Results.NotFound();

            itemToUpdate.Name = item.Name;

            householdInventory.SaveChanges();

            return Results.Ok(itemToUpdate);
        });
        
        app.MapDelete($"{ITEM_ENDPOINT}/{{id}}", (int id, HouseholdInventoryContext householdInventory) =>
        {
            var item = householdInventory.Items.Find(id);
            if (item is null) return Results.NotFound();

            householdInventory.Items.Remove(item);
            householdInventory.SaveChanges();
            return Results.NoContent();
        });

    } 

}


