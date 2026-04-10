using Microsoft.EntityFrameworkCore;
using TiendaWeb.Models;

namespace TiendaWeb.Data;

public class TiendaContext : DbContext
{
    public TiendaContext(DbContextOptions<TiendaContext> options)
        : base(options) { }

    // Cada DbSet<T> = una tabla en la BD
    public DbSet<Categoria>      Categorias      { get; set; }
    public DbSet<Producto>       Productos       { get; set; }
    public DbSet<Pedido>         Pedidos         { get; set; }
    public DbSet<PedidoProducto> PedidoProductos { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Clave compuesta para la tabla de unión N:N
        mb.Entity<PedidoProducto>()
          .HasKey(pp => new { pp.PedidoId, pp.ProductoId });

        // Precisión del campo decimal para SQL Server
        mb.Entity<Producto>()
          .Property(p => p.Precio)
          .HasPrecision(18, 2);

        mb.Entity<Pedido>()
          .Property(p => p.Total)
          .HasPrecision(18, 2);

        // Datos semilla (seed data)
        mb.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Electrónica" },
            new Categoria { Id = 2, Nombre = "Periféricos" }
        );
    }
}