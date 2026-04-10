using TiendaWeb.Models;

namespace TiendaWeb.Models;

public class Pedido
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string Cliente { get; set; } = "";
    public decimal Total { get; set; }

    // Navegacion: un pedido tiene MUCHOS productos
    public ICollection<PedidoProducto> PedidoProductos { get; set; } = new List<PedidoProducto>();
}

// Tabla de union explicita para N:N
public class PedidoProducto
{
    public int PedidoId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    // Navegaciones
    public Pedido Pedido { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}
