using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace boutique.Models
{
    [Table("citasasesoria")]
    public class CitaAsesoria
    {
        [Key]
        public int IdCita { get; set; }

        public int IdCliente { get; set; }

        public int IdSucursal { get; set; }

        public DateTime FechaHora { get; set; }

        [MaxLength(30)]
        public string Estado { get; set; } = "Pendiente";

        [ForeignKey(nameof(IdCliente))]
        public Cliente? Cliente { get; set; }

        [ForeignKey(nameof(IdSucursal))]
        public Sucursal? Sucursal { get; set; }
    }
}