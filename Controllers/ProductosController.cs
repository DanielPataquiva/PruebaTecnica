using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaTecnicaAPI.Data;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Controllers;

[ApiController]
[Route("api/{controller}")]
public class ProductosController : ControllerBase
{
    private readonly AppDbContext _context;
    public ProductosController (AppDbContext context)
    {
        _context = context;
    }

    //GET api/productos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Producto>>>Get()
    {
        return await _context.Producto.Include(p => p.Imagenes).ToListAsync();
    }
    //GET api/Productos/id
    [HttpGet("{id}")]
    public async Task<ActionResult<Producto>>Get(int id)
    {
        var producto = await _context.Producto.Include(p => p.Imagenes).FirsrOrdefaultAsync(p => p.id == id);

        if (producto == null) return NotFound();
        return producto;
    }
    //POST api/Producto
    [HttpPost]
    public async Task<ActionResult<Producto>>Post(producto producto)
    {
        if (producto.Precio <= 0) return BadRequest("Precion ingresado no valido, debe ser mayor a cero");

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new {id = producto.id}, producto);
    }
    //PUT api/productos
    [HttpPut("{id}")]
    public async Task<ActionResult>Put(int id, producto producto)
    {
        if (id != producto.id) return BadRequest();

        _context.Entry(producto).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }
    //DELETE api/productos
    [HttpDelete("{id}")]
    public async Task<ActionResult>Delete(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto == null) return NotFound();

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    //GET/productos/ordenar/precio
    [HttpGet("{ordenados/precio}")]
    public async Task<ActionResult<IEnumerable<producto>>>GetOrdenados()
    {
        return await _context.Productos.OrderBy(p=> p.precio).ToListAsync();
    }
}