using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaApp.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    [Display(Name = "Nombre del producto")]
    public string Nombre { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "10000", ErrorMessage = "El precio debe estar entre 0.01 y 10000.")]
    [Column(TypeName = "numeric(10,2)")]
    [Display(Name = "Precio (Bs)")]
    public decimal Precio { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock no puede ser negativo.")]
    [Display(Name = "Cantidad en stock")]
    public int Stock { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de vencimiento")]
    public DateTime FechaVencimiento { get; set; } = DateTime.Today;
}
