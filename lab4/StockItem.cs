using System.ComponentModel.DataAnnotations;
namespace StockInventory;
public record StockItem
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    [Required] public string Category { get; set; } = "";
    [Range(typeof(decimal), "0", "999999999")] public decimal Price { get; set; } = 0;
    [Range(0, int.MaxValue)] public int Quantity { get; set; } = 0;
}
