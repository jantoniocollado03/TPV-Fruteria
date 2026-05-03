using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using TPVAvalonia.Models;
using TPVAvalonia.Servicio;

namespace TPVInterfaz.UI;

public partial class MainWindow : Window
{
    private TPVService servicioGeneral = new TPVService();

    public MainWindow()
    {
        InitializeComponent();
        
        btnCobrar.Click += BtnCobrar_Click;
        btnAgregarProducto.Click += BtnAgregarProducto_Click;
        
        dgInventario.ItemsSource = servicioGeneral.ObtenerProductos();
        lstProductosCaja.ItemsSource = servicioGeneral.ObtenerProductos();
        
        lstProductosCaja.SelectionChanged += LstProductosCaja_SelectionChanged;
        lstCarrito.SelectionChanged += LstCarrito_SelectionChanged;
    }

    private void BtnAgregarProducto_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            string codigo = txtCodigo.Text ?? "";
            string nombre = txtNombre.Text ?? "";
            decimal precio = decimal.Parse(txtPrecio.Text ?? "0");

            Producto nuevoProducto = new Producto(codigo, nombre, precio);
            
            servicioGeneral.AgregarProducto(nuevoProducto);
            
            dgInventario.ItemsSource = servicioGeneral.ObtenerProductos();
            lstProductosCaja.ItemsSource = servicioGeneral.ObtenerProductos();

            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtPrecio.Text = "";
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al añadir: " + ex.Message);
        }
    }

    private void LstProductosCaja_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (lstProductosCaja.SelectedItem is Producto productoSeleccionado)
        {
            servicioGeneral.AgregarAlCarrito(productoSeleccionado.Codigo);
            
            lstCarrito.ItemsSource = servicioGeneral.ObtenerCarrito().ToList();
            
            decimal total = servicioGeneral.ObtenerTotal();
            txtTotal.Text = $"Total: {total:0.00} €";

            lstProductosCaja.SelectedItem = null;
        }
    }

    private void LstCarrito_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (lstCarrito.SelectedItem is Producto productoABorrar)
        {
            var carritoActual = servicioGeneral.ObtenerCarrito().ToList();
            carritoActual.Remove(productoABorrar);
            
            try { servicioGeneral.Cobrar(); } catch { }
            
            // Y volvemos a meter los que quedan
            foreach(var p in carritoActual)
            {
                servicioGeneral.AgregarAlCarrito(p.Codigo);
            }

            lstCarrito.ItemsSource = servicioGeneral.ObtenerCarrito().ToList();
            
            decimal total = servicioGeneral.ObtenerTotal();
            txtTotal.Text = $"Total: {total:0.00} €";
        }
    }

    private void BtnCobrar_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            servicioGeneral.Cobrar();
            
            lstCarrito.ItemsSource = servicioGeneral.ObtenerCarrito().ToList(); 
            txtTotal.Text = "Total: 0.00 €";
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al cobrar: " + ex.Message);
        }
    }
}