using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Dtos.Category;

public record  SaveItemCategoryDto (
    [Required][StringLength(maximumLength:50, MinimumLength = 3)]
    string Name
);
