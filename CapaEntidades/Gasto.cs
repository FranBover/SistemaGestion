using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidades
{
    public class Gasto
    {
        [Key]
        public int GastoId { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(255)]
        public string Descripcion { get; set; }

        [Required]
        public decimal Monto { get; set; }

        [Required]
        public int TipoGastoId { get; set; }

        [ForeignKey(nameof(TipoGastoId))]
        public TipoGasto TipoGasto { get; set; }
    }

}
