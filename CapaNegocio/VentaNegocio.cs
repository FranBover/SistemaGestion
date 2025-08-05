using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;
using CapaDatos;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace CapaNegocio
{
    public class VentaNegocio
    {

        private VentaDatos datos = new VentaDatos();

        public void RegistrarVenta(Venta venta, List<VentaDetalle> detalles)
        {
            VentaDatos datos = new VentaDatos();
            datos.RegistrarVenta(venta, detalles);
        }

        public List<Venta> ObtenerVentasPorFecha(DateTime fecha)
        {
            VentaDatos datos = new VentaDatos();
            return datos.ObtenerVentasPorFecha(fecha);
        }

        public List<VentaDetalle> ObtenerDetallesPorVentaId(int ventaId)
        {
            VentaDatos datos = new VentaDatos();
            return datos.ObtenerDetallesPorVentaId(ventaId);
        }
       
        public List<VentaMensual> ObtenerVentasPorMes()
        {

            return datos.ObtenerVentasPorMes();
        }

    }
}
