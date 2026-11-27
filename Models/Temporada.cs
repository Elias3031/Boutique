using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace boutique.Models
{
    [Table("temporadas")]
    public class Temporada
    {
        [Key]
        public int IdTemporada { get; set; }

        [Required, MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;
    }
}