using System.ComponentModel.DataAnnotations;

namespace InventoryApp.Models;

public class Item
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public int StockCount { get; set; } = 0;
}
