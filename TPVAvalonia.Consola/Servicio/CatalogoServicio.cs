using System.Text.Json;
using TPVAvalonia.Models;

namespace TPVAvalonia.Servicio;

public class CatalogoServicio
{
    private readonly string _ruta = Path.Combine("Data", "catalogo.json");

    private readonly Dictionary<string, Producto> _catalogo  = new();
    

    public CatalogoServicio()
    {
        Cargar();
    }
    
    private void Cargar()
    {
        try
        {
            var directorio = Path.GetDirectoryName(_ruta);

            if (!Directory.Exists(directorio)) Directory.CreateDirectory(directorio!);
            

            if (!File.Exists(_ruta)) File.WriteAllText(_ruta, "[]"); 
            

            var json = File.ReadAllText(_ruta);
            var lista = JsonSerializer.Deserialize<List<Producto>>(json) ?? new();

            _catalogo.Clear();
            foreach (var p in lista)
            {
                _catalogo[p.Codigo] = p;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al cargar catalogo: {ex.Message}");
        }
    }

    private void Guardar()
    {
        try
        {
            var directorio = Path.GetDirectoryName(_ruta);

            if (!Directory.Exists(directorio)) Directory.CreateDirectory(directorio!);
            

            var lista = _catalogo.Values.ToList();

            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_ruta, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al guardar catalogo: {ex.Message}");
        }
    }
    
    public void AgregarProducto(Producto producto)
    {
        _catalogo[producto.Codigo] = producto;
        Guardar();
    }

    public void BorrarProducto(string codigo)
    {
        _catalogo.Remove(codigo);
        Guardar();
    }
    
    public IReadOnlyDictionary<string, Producto> ObtenerCatalogo()
    {
        return _catalogo;
    }

    public List<Producto> ObtenerProductos()
    {
        return _catalogo.Values.ToList();
    }

    public Producto? BuscarPorCodigo(string codigo)
    {
        return _catalogo.TryGetValue(codigo, out var producto) ? producto : null;
    }
}