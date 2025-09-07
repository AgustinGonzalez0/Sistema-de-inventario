using InventarioApp.Data;
using InventarioApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Services;

public class ProductService
{
    private readonly AppDbContext _context = new();

    public void AddProduct(string name, decimal price, int stock)
    {
        var p = new Product { Name = name, Price = price, Stock = stock };
        _context.Products.Add(p);
        _context.SaveChanges();
    }

    public List<Product> GetAll() => _context.Products.ToList();

    public Product? GetById(int id) => _context.Products.Find(id);

    public void UpdateStock(int id, int newStock)
    {
        var p = _context.Products.Find(id);
        if (p != null)
        {
            p.Stock = newStock;
            _context.SaveChanges();
        }
    }

    public void Remove(int id)
    {
        var p = _context.Products.Find(id);
        if (p != null)
        {
            _context.Products.Remove(p);
            _context.SaveChanges();
        }
    }
}
