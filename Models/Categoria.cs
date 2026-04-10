using System.ComponentModel.DataAnnotations;

namespace TiendaWeb.Models;

public class Categoria
{
    public int    Id          { get; set; }

    [Required][StringLength(80)]
    [Display(Name = "Nombre")]
    public string Nombre      { get; set; } = "";

    [MaxLength(300)]
    public string? Descripcion { get; set; }

    // Propiedad de navegación: una categoría tiene MUCHOS productos
    public ICollection<Producto> Productos { get; set; } = [];
}