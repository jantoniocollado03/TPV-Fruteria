using TPVAvalonia.Models;

namespace TPVAvalonia.Servicio;

public class TicketServicio
{
    private readonly string _carpeta = Path.Combine("Data", "Tickets");

    public void GenerarTicket(List<Producto> carrito)
    {
        try
        {
            if (!Directory.Exists(_carpeta)) Directory.CreateDirectory(_carpeta);
            
            string numeroTicket = DateTime.Now.ToString("yyyyMMddHHmmss");
            string nombreArchivo = $"ticket_{numeroTicket}.txt";
            string ruta = Path.Combine(_carpeta, nombreArchivo);

            var productosAgrupados = carrito.GroupBy(p => p.Codigo).Select(g => new
                {
                    Codigo = g.Key,
                    Nombre = g.First().Nombre,
                    Precio = g.First().Precio,
                    Cantidad = g.Count(),
                    Subtotal = g.Count() * g.First().Precio
                })
                .ToList();

            decimal total = productosAgrupados.Sum(p => p.Subtotal);

            using StreamWriter writer = new StreamWriter(ruta);

            writer.WriteLine("==============================================");
            writer.WriteLine("               TPV FRUTERIA");
            writer.WriteLine("==============================================");
            writer.WriteLine($"Ticket Numero: {numeroTicket}");
            writer.WriteLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            writer.WriteLine("----------------------------------------------");
            writer.WriteLine($"{"Producto",-20} {"Ud.",5} {"Precio",8} {"Total",8}");
            writer.WriteLine("----------------------------------------------");

            foreach (var p in productosAgrupados)
            {
                writer.WriteLine($"{p.Nombre,-20} {p.Cantidad,5} {p.Precio,8:0.00} {p.Subtotal,8:0.00}");
            }

            writer.WriteLine("----------------------------------------------");
            writer.WriteLine($"{"TOTAL",-34} {total,8:0.00} €");
            writer.WriteLine("==============================================");
            writer.WriteLine("        gracias por su compra");
            writer.WriteLine("==============================================");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al generar ticket: {ex.Message}");
        }
    }
}
