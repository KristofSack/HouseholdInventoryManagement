using HouseholdInventoryManagement.Api.Endpoints;
using HouseholdInventoryManagement.Api.Extensions;


var builder = WebApplication.CreateBuilder(args);

builder.AddServices();

var app = builder.Build();

app.MigrateDb();
app.UseCors(); 
app.MapStorageLocationsEndpoints();
app.MapItemEndpoints();
app.MapCategoryEndpoints();

app.Run();
