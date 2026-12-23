using System.ComponentModel.DataAnnotations;

namespace InventoryApp.Models;

public class Item
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public decimal Price { get; set; } = 0;

    [Required]
    public int StockCount { get; set; } = 0;
}
