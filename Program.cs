using InventarioApp.Services;
using InventarioApp.Data;

Console.WriteLine("=== Sistema de Inventario ===");

var productService = new ProductService();
var saleService = new SaleService();

while (true)
{
    Console.WriteLine("\n1) Listar productos");
    Console.WriteLine("2) Agregar producto");
    Console.WriteLine("3) Modificar stock");
    Console.WriteLine("4) Eliminar producto");
    Console.WriteLine("5) Registrar venta");
    Console.WriteLine("6) Ver ventas");
    Console.WriteLine("0) Salir");
    Console.Write("Opción: ");
    var op = Console.ReadLine();

    try
    {
        switch (op)
        {
            case "1":
                var productos = productService.GetAll();
                foreach (var p in productos)
                    Console.WriteLine($"[{p.Id}] {p.Name} - ${p.Price} - Stock: {p.Stock}");
                break;

            case "2":
                Console.Write("Nombre: ");
                var nombre = Console.ReadLine()!;
                Console.Write("Precio: ");
                var precio = decimal.Parse(Console.ReadLine()!);
                Console.Write("Stock: ");
                var stock = int.Parse(Console.ReadLine()!);
                productService.AddProduct(nombre, precio, stock);
                Console.WriteLine("Producto agregado.");
                break;

            case "3":
                Console.Write("ID producto: ");
                var id = int.Parse(Console.ReadLine()!);
                Console.Write("Nuevo stock: ");
                var nuevoStock = int.Parse(Console.ReadLine()!);
                productService.UpdateStock(id, nuevoStock);
                Console.WriteLine("Stock actualizado.");
                break;

            case "4":
                Console.Write("ID producto: ");
                var idDel = int.Parse(Console.ReadLine()!);
                productService.Remove(idDel);
                Console.WriteLine("Producto eliminado.");
                break;

            case "5":
                var carrito = new Dictionary<int, int>();
                while (true)
                {
                    Console.Write("ID producto (0 para terminar): ");
                    var pid = int.Parse(Console.ReadLine()!);
                    if (pid == 0) break;
                    Console.Write("Cantidad: ");
                    var qty = int.Parse(Console.ReadLine()!);
                    carrito[pid] = qty;
                }
                var venta = saleService.CreateSale(carrito);
                Console.WriteLine($"Venta registrada. Total: ${venta.Total}");
                break;

            case "6":
                var ventas = saleService.GetAllSales();
                foreach (var v in ventas)
                {
                    Console.WriteLine($"Venta {v.Id} - {v.Date} - Total: ${v.Total}");
                    foreach (var i in v.Items)
                        Console.WriteLine($"   {i.Quantity}x {i.Product.Name} = ${i.Subtotal}");
                }
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Opción inválida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}
