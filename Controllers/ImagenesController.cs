using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaAPI.Data;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Controllers;

[ApiController]
[Route("api/{controller}")]
public class ImagenesController : ControllerBase
{
    private readonly AppDbContext _contxt;

    public ImagenesController(AppDbContext context)
    {
        _context = context;
    }
    //POST api/imagenes
    [HttpPost]
    public async Task<IActionResult> Post(ImagenProducto imagen)
    {
        _context.ImagenesProductos.Add(imagen);
        await _context.SaveChangesAsync();
        return ok (imagen);
    }
    //DELETE api/imagenes
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var imagen = await _context.ImagenesProductos.FindAsync(id);
        if (imagen == null) return NotFound();

        _context.ImagenesProductos.Remove(imagen);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
