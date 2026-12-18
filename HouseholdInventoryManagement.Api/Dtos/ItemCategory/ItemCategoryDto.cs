using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Dtos.ItemCategory;

public record ItemCategoryDto(
    [Range(1, int.MaxValue, ErrorMessage = "Only positive number allowed")]
    int Id,

    [Required][StringLength(maximumLength:50, MinimumLength = 3)]
    string Name

);
