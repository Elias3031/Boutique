using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace boutique.Models
{
    [Table("inventariosucursal")]
    public class InventarioSucursal
    {
        [Key]
        public int IdInventario { get; set; }

        public int IdSucursal { get; set; }

        public int IdProducto { get; set; }

        public int Stock { get; set; }

        [ForeignKey(nameof(IdSucursal))]
        public Sucursal? Sucursal { get; set; }

        [ForeignKey(nameof(IdProducto))]
        public Producto? Producto { get; set; }
    }
}