using Microsoft.AspNetCore.Mvc;
using GestionProductos.Api.Modelos;
using GestionProductos.Api.Servicios;

namespace GestionProductos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoServicio _servicio;

    public ProductosController(IProductoServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_servicio.ObtenerTodos());

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var prod = _servicio.ObtenerPorId(id);
        if (prod == null) return NotFound();
        return Ok(prod);
    }

    [HttpPost]
    public IActionResult Post(Producto producto)
    {
        try
        {
            _servicio.Agregar(producto);
            return CreatedAtAction(nameof(Get), new { id = producto.Id }, producto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message); 
        }
    }

    [HttpPatch("{id}/stock")]
    public IActionResult AjustarStock(int id, [FromBody] int cantidad)
    {
        try
        {
            _servicio.AjustarStock(id, cantidad);
            return Ok(_servicio.ObtenerPorId(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}