using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;

using CapaEntidades;
using CapaEF;
using CapaNegocio;

namespace InitFront
{
    public partial class ProductosForm : Form
    {
        private ProductoNegocio _negocio = new ProductoNegocio();
        private int? productoEditandoId = null;

        public ProductosForm()
        {
            InitializeComponent();
        }

        private void ProductosForm_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                dgvProductos.DataSource = _negocio.ObtenerTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar los productos:\n" + ex.Message);
            }

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Agregue Nombre no puede estar vacía.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("La descripción no puede estar vacía.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un Precio válido mayor a cero.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out Int32 stock) || stock <= 0)
            {
                MessageBox.Show("Ingrese un stock válido mayor a cero.");
                return;
            }





            Producto prod = new Producto
            {
                Nombre = txtNombre.Text,
                Precio = Decimal.Parse(txtPrecio.Text),
                Stock = int.Parse(txtStock.Text),
                Descripcion = txtDescripcion.Text
            };

            if (productoEditandoId.HasValue)
            {
                prod.ProductoId = productoEditandoId.Value;
                _negocio.Editar(prod);
            }
            else
            {
                _negocio.agregar(prod);
            }

            LimpiarCampos();
            CargarProductos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtDescripcion.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProductos.CurrentRow != null)
                {
                    int id = (int)dgvProductos.CurrentRow.Cells["Id"].Value;
                    _negocio.Eliminar(id);
                    CargarProductos();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al Eliminar Producto:\n" + ex.Message);
            }

            LimpiarCampos();

        }



        private void dgvProductos_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = (int)dgvProductos.Rows[e.RowIndex].Cells["Id"].Value;
                var prod = _negocio.ObtenerPorId(id);

                txtNombre.Text = prod.Nombre;
                txtPrecio.Text = prod.Precio.ToString();
                txtStock.Text = prod.Stock.ToString();
                txtDescripcion.Text = prod.Descripcion;
                productoEditandoId = prod.ProductoId;

            }
        }
    }
}
