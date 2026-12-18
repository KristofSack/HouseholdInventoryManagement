using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Models;

/// <summary>
/// Represents a storage location within the database.
/// </summary>
public class StorageLocation
{
    [Key]
    public int Id { get; set; }
    public required string Name { get; set; }
    public int? ParentLocationId { get; set; }

}
