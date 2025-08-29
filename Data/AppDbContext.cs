using Microsoft.EmptyFrameworkCore;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Data;

public class AppDataContext : DbContext
{
     public AppDataContext {DbContextOptions<AppDbContext> options} ; base(options) {}

     public DbSet<Producto> Productos { get; set; }
     public DbSet<ImagenProducto> ImagenesProductos { get; set; }
}    
