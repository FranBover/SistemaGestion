using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEF;
using CapaEntidades;
using CapaDatos;

namespace CapaDatos
{
    public class TipoGastoDatos
    {
        public List<TipoGasto> ObtenerTodos()
        {
            using (var contexto = new AppDbContext())
            {
                return contexto.tipoGastos.OrderBy(t => t.Nombre).ToList();
            }
        }
    }
}
