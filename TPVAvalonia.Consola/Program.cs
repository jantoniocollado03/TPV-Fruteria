using TPVAvalonia;
using TPVAvalonia.Models;
using TPVAvalonia.Servicio;

class Program
{
    static void Main(string[] args)
    {
        var ticketServicio = new TicketServicio();

        var carrito = new List<Producto>
        {
            new Producto("001", "Manzana", 1.20m),
            new Producto("002", "Platano", 0.90m),
            new Producto("001", "Manzana", 1.20m),
            new Producto("003", "Pera", 1.50m),
            new Producto("002", "Platano", 0.90m),
            new Producto("003", "Pera", 1.50m),
            new Producto("003", "Pera", 1.50m),
        };

        ticketServicio.GenerarTicket(carrito);

        Console.WriteLine("Ticket generado. Revisa la carpeta Data/Tickets");
    }
}