using TPVAvalonia.Models;

namespace TPVAvalonia.Servicio;

public class CarritoServicio
{
    private readonly List<Producto> _carritos = new();

    public void AgregarProducto(Producto producto)
    {
        _carritos.Add(producto);
    }

    public void BorrarProducto(Producto producto)
    {
        _carritos.Remove(producto);
    }
    public void VaciarCarrito()
    {
        _carritos.Clear();
    }

    public List<Producto> ObtenerProductos()
    {
        return _carritos;
    }

    public List<Producto> ObtenerProductosCodigo(string codigo)
    {
        return _carritos.Where(x => x.Codigo == codigo).ToList();
    }
    public decimal CalcularTotal()
    {
        return _carritos.Sum(p => p.Precio);
    }
}