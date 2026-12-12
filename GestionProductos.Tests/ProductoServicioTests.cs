using GestionProductos.Api.Modelos;
using GestionProductos.Api.Servicios;
using Xunit;

namespace GestionProductos.Tests;

public class ProductoServicioTests
{

    [Fact]
    public void ObtenerTodos_RetornaListaConElementos()
    {
        var servicio = new ProductoServicio();
        var resultado = servicio.ObtenerTodos();
        Assert.NotNull(resultado);
        Assert.True(resultado.Any()); 
    }

    [Fact]
    public void ObtenerPorId_ProductoExistente_RetornaProducto()
    {
        var servicio = new ProductoServicio();
        var producto = servicio.ObtenerPorId(1); 
        Assert.NotNull(producto);
        Assert.Equal(1, producto.Id);
    }

    [Fact]
    public void ObtenerPorId_ProductoNoExistente_RetornaNull()
    {
        var servicio = new ProductoServicio();
        var producto = servicio.ObtenerPorId(99); 
        Assert.Null(producto);
    }

    [Fact]
    public void Agregar_NuevoProducto_AumentaLaLista()
    {
        var servicio = new ProductoServicio();
        var cantidadInicial = servicio.ObtenerTodos().Count();

        servicio.Agregar(new Producto { Nombre = "Teclado", Stock = 10 });

        var cantidadFinal = servicio.ObtenerTodos().Count();
        Assert.Equal(cantidadInicial + 1, cantidadFinal);
    }

    [Fact]
    public void Agregar_NuevoProducto_AsignaUnId()
    {
        var servicio = new ProductoServicio();
        var nuevoProducto = new Producto { Nombre = "Monitor", Stock = 5 };

        servicio.Agregar(nuevoProducto);

        Assert.True(nuevoProducto.Id > 0); 
    }

    [Fact]
    public void Agregar_ProductoConStock_GuardaElStockCorrecto()
    {
        var servicio = new ProductoServicio();
        var nuevoProducto = new Producto { Nombre = "Impresora", Stock = 15 };

        servicio.Agregar(nuevoProducto);
        var productoGuardado = servicio.ObtenerPorId(nuevoProducto.Id);

        Assert.Equal(15, productoGuardado.Stock);
    }

    [Fact]
    public void AjustarStock_CantidadPositiva_AumentaStock()
    {
        var servicio = new ProductoServicio();
        servicio.AjustarStock(1, 10);
        Assert.Equal(30, servicio.ObtenerPorId(1)!.Stock);
    }
    //
    //
    [Fact]
    public void AjustarStock_CantidadNegativa_DisminuyeStock()
    {
        var servicio = new ProductoServicio();
        servicio.AjustarStock(1, -5); 
        Assert.Equal(15, servicio.ObtenerPorId(1)!.Stock); 
    }
    //
    //

    [Fact]
    public void AjustarStock_StockInsuficiente_LanzaExcepcion()
    {
        var servicio = new ProductoServicio();
        var excepcion = Assert.Throws<InvalidOperationException>(() => servicio.AjustarStock(1, -100));
        Assert.Equal("Stock insuficiente", excepcion.Message);
    }

    [Fact]
    public void AjustarStock_ProductoNoExiste_LanzaExcepcion()
    {
        var servicio = new ProductoServicio();
        Assert.Throws<KeyNotFoundException>(() => servicio.AjustarStock(99, 5));
    }

    [Fact]
    public void Agregar_StockMayorA1000_LanzaExcepcion()
    {
        var servicio = new ProductoServicio();
        var productoInvalido = new Producto { Nombre = "Televisor", Stock = 1001 };

        var excepcion = Assert.Throws<InvalidOperationException>(() => servicio.Agregar(productoInvalido));
        Assert.Equal("El stock no puede superar las 1000 unidades", excepcion.Message);
    }
}