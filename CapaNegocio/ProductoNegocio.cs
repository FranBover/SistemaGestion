using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;
using CapaDatos;
using Microsoft.Identity.Client;
using CapaEF;


namespace CapaNegocio
{
    public class ProductoNegocio
    {

        private readonly ProductoDatos _datos;

        public ProductoNegocio()
        {
            _datos = new ProductoDatos();
        }

        public List<Producto> ObtenerTodos()
        {
            return _datos.ObtenerTodos();
        }

        public Producto ObtenerPorId(int id)
        {
            return _datos.ObtenerPorId(id);
        }

        public void agregar (Producto producto)
        {
          _datos.Agregar(producto);
        }

        public void Editar(Producto producto)
        {
            _datos.Editar(producto);

        }

        public void Eliminar (int id)
        {
            _datos.Eliminar(id);
        }

    }
}
