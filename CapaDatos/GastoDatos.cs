using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using CapaEF;
using CapaEntidades;
using Microsoft.EntityFrameworkCore;
namespace CapaDatos
{
    public class GastoDatos
    {
        public void Registrar(Gasto gasto)
        {
            using(var contexto = new AppDbContext())
            {
                contexto.Gastos.Add(gasto);
                contexto.SaveChanges();
            }
        }

        public List<Gasto> ObtenerTodos()
        {
            using ( var contexto = new AppDbContext())
            {
                return contexto.Gastos.Include(g => g.TipoGasto).ToList();
            }
        }

        public List<Gasto> ObtenerPorFecha(DateTime fecha)
        {
            using (var contexto = new AppDbContext())
            {
                return contexto.Gastos.Include(g => g.TipoGasto).Where(g => g.Fecha.Date == fecha.Date).ToList();
            }
        }

    }
}
