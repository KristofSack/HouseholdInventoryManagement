using System.ComponentModel.DataAnnotations;

namespace HouseholdInventoryManagement.Api.Models;


public class Item
{
    [Key]
    public int Id { get; set; }
    public required string Name { get; set; }

}
