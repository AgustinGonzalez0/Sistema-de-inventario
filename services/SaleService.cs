using InventarioApp.Data;
using InventarioApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Services;

public class SaleService
{
    private readonly AppDbContext _context = new();

    public Sale CreateSale(Dictionary<int, int> productQuantities)
    {
        var sale = new Sale();
        decimal total = 0;

        foreach (var pq in productQuantities)
        {
            var product = _context.Products.Find(pq.Key);
            if (product == null || product.Stock < pq.Value)
                throw new Exception($"Producto {pq.Key} no disponible en stock.");

            product.Stock -= pq.Value;

            var item = new SaleItem
            {
                ProductId = product.Id,
                Quantity = pq.Value,
                Subtotal = product.Price * pq.Value
            };

            total += item.Subtotal;
            sale.Items.Add(item);
        }

        sale.Total = total;
        _context.Sales.Add(sale);
        _context.SaveChanges();
        return sale;
    }

    public List<Sale> GetAllSales() =>
        _context.Sales.Include(s => s.Items).ThenInclude(i => i.Product).ToList();
}
