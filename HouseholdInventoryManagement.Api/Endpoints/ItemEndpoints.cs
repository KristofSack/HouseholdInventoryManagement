
using HouseholdInventoryManagement.Api.Data;
using HouseholdInventoryManagement.Api.Dtos.Item;
using HouseholdInventoryManagement.Api.Models;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;

namespace HouseholdInventoryManagement.Api.Endpoints;

public static class ItemEndpoints
{

    private const string ITEM_ENDPOINT = "/items";
    private const string GET_ITEM_BY_ID_ENDPOINT= "GetItemById";

    public static void MapItemEndpoints(this WebApplication app)
    {
        app.MapGet(ITEM_ENDPOINT, async (HouseholdInventoryContext householdInventory) =>
        {
            var returnItems = await householdInventory.Items.Select(i => new ItemDto(Id: i.Id, Name: i.Name)).AsNoTracking().ToListAsync();
            return (returnItems is null) ? Results.NotFound() : Results.Ok(returnItems);
        });

        app.MapGet($"{ITEM_ENDPOINT}/{{id}}", async (int id, HouseholdInventoryContext householdInventory) =>
        {
            var dbItem = await householdInventory.Items.FindAsync(id);
            if (dbItem is null) return Results.NotFound();

            var returnItem = new ItemDto(Id: dbItem.Id, Name: dbItem.Name);
            return Results.Ok(returnItem);
        }).WithName(GET_ITEM_BY_ID_ENDPOINT);

        app.MapPost(ITEM_ENDPOINT, async (SaveItemDto newItem, HouseholdInventoryContext householdInventory) =>
        {
            var newDbItem = new Item() {Name = newItem.Name};
            await householdInventory.Items.AddAsync(newDbItem);
            
            
            //DONT FORGET TO SAVE THE CHANGES!
            await householdInventory.SaveChangesAsync();

            return Results.CreatedAtRoute(GET_ITEM_BY_ID_ENDPOINT, new { id = newDbItem.Id },newDbItem);

        });

        app.MapPut($"{ITEM_ENDPOINT}/{{id}}", async (int id, HouseholdInventoryContext householdInventory, SaveItemDto item) =>
        {
            //Select (all) the items with the specifc id
            //ExecuteUpdate updates all the items which the 'where' condition matches
            //For each of these items, Set the property specified in SetProperty to the new value provided
            //each b stands for the item being updated in the SetProperty method
            //b.Name is the reference to the Name property of the item being updated
            //item.Name is the new value that will be assigned to the Name property of the item being updated
            await householdInventory.Items.Where(i => i.Id == id)
                                          .ExecuteUpdateAsync(i => i.SetProperty(b => b.Name, b => item.Name));

            return Results.Ok(new ItemDto(Id: id, Name: item.Name));
        });
        
        app.MapDelete($"{ITEM_ENDPOINT}/{{id}}", async (int id, HouseholdInventoryContext householdInventory) =>
        {
            await householdInventory.Items.Where(i => i.Id == id).ExecuteDeleteAsync();
            
            return Results.NoContent();
        });

    } 

}


