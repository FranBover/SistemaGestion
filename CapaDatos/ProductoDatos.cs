using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;
using CapaEF;
using System.Collections.Concurrent;

namespace CapaDatos
{
    public class ProductoDatos
    {

        private readonly AppDbContext _Context;

        public ProductoDatos()
        {
            _Context = new AppDbContext();
        }

        public List<Producto> ObtenerTodos()
        {
            return _Context.Productos.ToList();
        }

        public Producto ObtenerPorId(int id)
        {
            return _Context.Productos.Find(id);
        }

        public void Agregar (Producto producto)
        {
            _Context.Productos.Add(producto);
            _Context.SaveChanges();
        }

        public void Editar(Producto producto)
        {
            var productoExistente = _Context.Productos.Find(producto.ProductoId);

            if (productoExistente != null)
            {
                productoExistente.Nombre = producto.Nombre;
                productoExistente.Precio = producto.Precio;
                productoExistente.Stock = producto.Stock;
                productoExistente.Descripcion = producto.Descripcion;

                _Context.SaveChanges();
            }   
        }

        public void Eliminar(int id)
        {
            var prod = _Context.Productos.Find(id);
            if (prod != null)
            {
                _Context.Productos.Remove(prod);
                _Context.SaveChanges();
            }
        }


    }
}
