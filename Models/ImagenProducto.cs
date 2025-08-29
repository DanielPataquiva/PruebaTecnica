namespace PruebaTecnicaAPI.Models;

piblic class ImagenProducto 
{
    public int id {get; set; }
    public string Url {get; set; } = "";
    public int ProductoId {get; set; }
    public Producto? Producto {get; set; }
}