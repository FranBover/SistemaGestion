using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;
using CapaEF;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace CapaDatos
{
    public class VentaDatos
    {

        public void RegistrarVenta(Venta venta, List<VentaDetalle> detalles)
        {
            using (var contexto = new AppDbContext())
            {

                venta.Detalles = detalles;

                contexto.Ventas.Add(venta); // Solo agregás la Venta
                contexto.SaveChanges();     // EF guarda la Venta + Detalles en cascada


            }
        }

       


        public List<Venta> ObtenerVentasPorFecha(DateTime fecha)
        {
            using (var context = new AppDbContext())
            {
                return context.Ventas.Where(v => v.Fecha.Date == fecha.Date).ToList();
            }
        }

        public List<VentaDetalle> ObtenerDetallesPorVentaId(int ventaId)
        {
            using (var context = new AppDbContext())
            {
                return context.VentaDetalle.Where(vd => vd.VentaId == ventaId).Include(vd => vd.Producto).ToList();
            }
        }


        public List<VentaMensual> ObtenerVentasPorMes()
        {
            using (var context = new AppDbContext())
            {
                var añoActual = DateTime.Now.Year;

                return context.Ventas.Where(v => v.Fecha.Year == añoActual).GroupBy(v => v.Fecha.Month).Select(g => new VentaMensual
                {
                    Mes = g.Key,
                    Total = g.Sum(v => v.Total)
                }).ToList();

            }
        }



    }
}
