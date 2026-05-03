using TPVAvalonia.Models;

namespace TPVAvalonia.Servicio;

public class VentaServicio
{
    private readonly CarritoServicio _carritoServicio;
    private readonly TicketServicio _ticketServicio;

    public VentaServicio(CarritoServicio carritoServicio, TicketServicio ticketServicio)
    {
        _carritoServicio = carritoServicio;
        _ticketServicio = ticketServicio;
    }

    public void AgregarAlCarrito(Producto producto)
    {
        _carritoServicio.AgregarProducto(producto);
    }

    public decimal ObtenerTotal()
    {
        return _carritoServicio.CalcularTotal();
    }

    public List<Producto> ObtenerCarrito()
    {
        return _carritoServicio.ObtenerProductos();
    }

    public void Cobrar()
    {
        var productos = _carritoServicio.ObtenerProductos();

        if (productos.Count == 0) throw new InvalidOperationException("No se puede cobrar un carrito vacío.");
        
        _ticketServicio.GenerarTicket(productos);
        _carritoServicio.VaciarCarrito();
    }
}