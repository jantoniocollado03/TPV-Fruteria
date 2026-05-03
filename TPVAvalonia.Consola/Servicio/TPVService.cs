using TPVAvalonia.Models;

namespace TPVAvalonia.Servicio;

public class TPVService
{
    private readonly CatalogoServicio _catalogo;
    private readonly CarritoServicio _carrito;
    private readonly TicketServicio _ticket;

    public TPVService()
    {
        _catalogo = new CatalogoServicio();
        _carrito = new CarritoServicio();
        _ticket = new TicketServicio();
    }
    

    public List<Producto> ObtenerProductos()
    {
        return _catalogo.ObtenerProductos();
    }

    public void AgregarProducto(Producto producto)
    {
        _catalogo.AgregarProducto(producto);
    }

    public void BorrarProducto(string codigo)
    {
        _catalogo.BorrarProducto(codigo);
    }

    public Producto? BuscarProducto(string codigo)
    {
        return _catalogo.BuscarPorCodigo(codigo);
    }
    

    public void AgregarAlCarrito(string codigo)
    {
        var producto = _catalogo.BuscarPorCodigo(codigo);

        if (producto != null) _carrito.AgregarProducto(producto);
        
    }

    public List<Producto> ObtenerCarrito()
    {
        return _carrito.ObtenerProductos();
    }

    public decimal ObtenerTotal()
    {
        return _carrito.CalcularTotal();
    }
    

    public void Cobrar()
    {
        var productos = _carrito.ObtenerProductos();

        if (productos.Count == 0) throw new Exception("Carrito vacío");

        _ticket.GenerarTicket(productos);
        _carrito.VaciarCarrito();
    }
}