using HouseholdInventoryManagement.Api.Data;
using HouseholdInventoryManagement.Api.Dtos.Category;
using HouseholdInventoryManagement.Api.Dtos.Item;
using HouseholdInventoryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseholdInventoryManagement.Api.Endpoints;

public static class CategoryEndpoints
{

    private const string CATEGORY_ENDPOINT = "/category";
    private const string GET_CATEGORY_BY_ID_ENDPOINT = "GetCategoryById";

    public static void MapCategoryEndpoints(this WebApplication app)
    {
        
        app.MapGet(CATEGORY_ENDPOINT, async (HouseholdInventoryContext householdInventory) =>
        {
            var categories = await householdInventory.Categories.Select(c => new CategoryDto(Id: c.Id, Name: c.Name)).AsNoTracking().ToListAsync();
            return categories is null ? Results.NotFound() : Results.Ok(categories);
        });

        app.MapGet($"{CATEGORY_ENDPOINT}/{{id}}", async (int id, HouseholdInventoryContext householdInventory) =>
        {
            var categoryFromDB = await householdInventory.Categories.FindAsync(id);
            if (categoryFromDB is null) return Results.NotFound();

            return Results.Ok(new CategoryDto(Id: categoryFromDB.Id, Name: categoryFromDB.Name));
        }).WithName(GET_CATEGORY_BY_ID_ENDPOINT);
        
        app.MapPost(CATEGORY_ENDPOINT, async (HouseholdInventoryContext householdInventory, SaveCategoryDto newCategory) =>
        {
            var category = new Category() {Name = newCategory.Name};
            await householdInventory.Categories.AddAsync(category);
            await householdInventory.SaveChangesAsync();


            return Results.CreatedAtRoute(GET_CATEGORY_BY_ID_ENDPOINT, new {id = category.Id}, category);
        });
        
        app.MapPut($"{CATEGORY_ENDPOINT}/{{id}}", async (int id, HouseholdInventoryContext householdInventory, SaveCategoryDto updatedCategory) =>
        {
            int count = await householdInventory.Categories.Where(c => c.Id == id).ExecuteUpdateAsync(c => c.SetProperty(c => c.Name, updatedCategory.Name));
<<<<<<< HEAD
            return (count == 0) ? Results.NotFound() : Results.Ok(new CategoryDto(Id: id, Name: updatedCategory.Name));
=======
            return (count == 0) ? Results.NotFound() : Results.Ok(householdInventory.Categories.Find(id));
>>>>>>> 600a530536f048bdea52eadd75f9308398a54d5f0e11c79c2cf02de793b61baf
        });

        app.MapDelete($"{CATEGORY_ENDPOINT}/{{id}}", async (int id, HouseholdInventoryContext householdInventory) =>
        {
            await householdInventory.Categories.Where(c => c.Id == id).ExecuteDeleteAsync();
            
            return Results.NoContent();
        });
    }

}
