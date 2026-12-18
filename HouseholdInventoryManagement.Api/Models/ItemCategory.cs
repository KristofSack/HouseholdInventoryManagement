using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Models;


public class ItemCategory
{
    [Key]
    public int Id { get; set; }
    public required string Name { get; set; }

}
