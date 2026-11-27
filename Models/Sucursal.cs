using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace boutique.Models
{
    [Table("sucursales")]
    public class Sucursal
    {
        [Key]
        public int IdSucursal { get; set; }

        [Required, MaxLength(100)]
        public string NombreSucursal { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Ciudad { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Horario { get; set; } = string.Empty;
    }
}