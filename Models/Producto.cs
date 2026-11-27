using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace boutique.Models
{
    [Table("productos")]
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }

        [Required, MaxLength(100)]
        public string NombrePrenda { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        [MaxLength(150)]
        public string? DetalleTela { get; set; }

        [MaxLength(50)]
        public string? TallasDisponibles { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [MaxLength(255)]
        public string? ImagenUrl { get; set; }

        public int IdCategoria { get; set; }
        public int IdTemporada { get; set; }

        [ForeignKey(nameof(IdCategoria))]
        public Categoria? Categoria { get; set; }

        [ForeignKey(nameof(IdTemporada))]
        public Temporada? Temporada { get; set; }
    }
}