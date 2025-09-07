namespace InventarioApp.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }

    // Relación con ventas
    public List<SaleItem> SaleItems { get; set; } = new();
}
