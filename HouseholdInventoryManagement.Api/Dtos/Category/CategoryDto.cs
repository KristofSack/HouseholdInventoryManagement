using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Dtos.Category;

public record CategoryDto(
    [Range(1, int.MaxValue, ErrorMessage = "Only positive number allowed")]
    int Id,

    [Required][StringLength(maximumLength:50, MinimumLength = 3)]
    string Name

);
