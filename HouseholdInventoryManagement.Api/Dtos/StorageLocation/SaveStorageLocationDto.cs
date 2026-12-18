using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Dtos.StorageLocation;

public record  SaveStorageLocationDto (
    [Required][StringLength(maximumLength:20, MinimumLength = 3)]
    string Name, 
    
    [Range(1, int.MaxValue, ErrorMessage = "Only positive number allowed")]
    int? ParentLocationId
);
