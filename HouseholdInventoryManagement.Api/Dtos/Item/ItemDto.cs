using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Dtos.Item;

public record ItemDto(
    [Range(1, int.MaxValue, ErrorMessage = "Only positive number allowed")]
    int Id,

    [Required][StringLength(maximumLength:100, MinimumLength = 2)]
    string Name

);
