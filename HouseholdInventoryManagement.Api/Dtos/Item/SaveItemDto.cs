using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Dtos.Item;

public record  SaveItemDto (
    [Required][StringLength(maximumLength:100, MinimumLength = 2)]
    string Name
);
