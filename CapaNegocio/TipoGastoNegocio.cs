using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class TipoGastoNegocio
    {
        private TipoGastoDatos datos = new TipoGastoDatos();

        public List<TipoGasto> ObtenerTodos()
        {
            return datos.ObtenerTodos();
        }
    }
}
