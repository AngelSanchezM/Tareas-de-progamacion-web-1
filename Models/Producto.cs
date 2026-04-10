using System.ComponentModel.DataAnnotations;

namespace TiendaWeb.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "Entre 3 y 100 caracteres")]
    [Display(Name = "Nombre del Producto")]
    public string Nombre { get; set; } = "";

    [Required]
    [Range(0.01, 99999.99,
        ErrorMessage = "El precio debe ser mayor a 0")]
    [Display(Name = "Precio (RD$)")]
    public decimal Precio { get; set; }

    [Range(0, 10000)]
    public int Stock { get; set; }

    public bool Activo { get; set; } = true;

    [Required]
    [Display(Name = "Categoria")]
    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }

    public ICollection<PedidoProducto> PedidoProductos { get; set; } = new List<PedidoProducto>();
}
