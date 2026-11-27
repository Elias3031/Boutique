using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace boutique.Models
{
    [Table("clientes")]
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [MaxLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [MaxLength(100)]
        public string CorreoElectronico { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefono { get; set; }

        public int? IdCategoriaInteres { get; set; }

        public bool NotifCorreo { get; set; }

        public bool NotifWhatsApp { get; set; }

        [MaxLength(500)]
        public string? Comentarios { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [ForeignKey(nameof(IdCategoriaInteres))]
        public Categoria? CategoriaInteres { get; set; }
    }
}