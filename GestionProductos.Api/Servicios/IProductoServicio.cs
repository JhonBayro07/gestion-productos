using GestionProductos.Api.Modelos;

namespace GestionProductos.Api.Servicios;

public interface IProductoServicio
{
    IEnumerable<Producto> ObtenerTodos();
    Producto? ObtenerPorId(int id);
    void Agregar(Producto producto);

    void AjustarStock(int id, int cantidad);
}