namespace PruebaTecnicaAPI.Models;

public class Producto{
    public int id {get; set; }
    public string Nombre {get; set; } = "";
    public string Descripcion {get; set; } = "";
    public decimal Precio {get; set; }
    public DateTime Fecha {get; set; } = DateTime. Now;
    public bool Estado {get; set; } = true;

    public List<ImagenProducto> Imagenes {get; set; } = new{};
}