using GestionProductos.Api.Modelos;

namespace GestionProductos.Api.Servicios;

public class ProductoServicio : IProductoServicio
{
    private readonly List<Producto> _productos = new()
    {
        new Producto { Id = 1, Nombre = "Laptop", Stock = 20 },
        new Producto { Id = 2, Nombre = "Mouse", Stock = 50 }
    };

    public IEnumerable<Producto> ObtenerTodos() => _productos;

    public Producto? ObtenerPorId(int id) => _productos.FirstOrDefault(p => p.Id == id);

    public void Agregar(Producto producto)
    {
        if (producto.Stock > 1000)
            throw new InvalidOperationException("El stock no puede superar las 1000 unidades");

        producto.Id = _productos.Any() ? _productos.Max(p => p.Id) + 1 : 1;
        _productos.Add(producto);
    }

    public void AjustarStock(int id, int cantidad)
    {
        var producto = ObtenerPorId(id);

        if (producto == null)
            throw new KeyNotFoundException("Producto no encontrado");

        if (producto.Stock + cantidad < 0)
            throw new InvalidOperationException("Stock insuficiente");

        producto.Stock += cantidad;
    }
}