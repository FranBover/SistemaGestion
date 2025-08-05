using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class GastoNegocio
    {
        private GastoDatos _datos = new GastoDatos();

        public void RegistrarGasto (Gasto gasto)
        {
            _datos.Registrar(gasto);
        }

        public List<Gasto> ObtenerTodos() => _datos.ObtenerTodos();

        public List<Gasto> ObtenerPorFecha(DateTime fecha) => _datos.ObtenerPorFecha(fecha);

    }
}
