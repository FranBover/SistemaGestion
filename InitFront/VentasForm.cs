using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;
using CapaDatos;
using CapaEntidades;
using System.Collections.Concurrent;

namespace InitFront
{
    public partial class VentasForm : Form
    {
        public VentasForm()
        {
            InitializeComponent();
        }

        private ProductoNegocio _negocio = new ProductoNegocio();

        List<Producto> listaProductos = new List<Producto>();

        private List<VentaDetalle> ventaActual = new List<VentaDetalle>();

        private void VentasForm_Load_1(object sender, EventArgs e)
        {
            try
            {
                listaProductos = _negocio.ObtenerTodos();
                dgvProductos.DataSource = listaProductos;

                cmbTurno.Items.Add("Mediodía");
                cmbTurno.Items.Add("Noche");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar los datos:\n" + ex.Message);

            }


        }

        private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
        {

            string textoBusqueda = txtBuscarProducto.Text.ToLower();

            var productosFiltrados = listaProductos.Where(p => p.Nombre.ToLower().Contains(textoBusqueda)).ToList();

            dgvProductos.DataSource = productosFiltrados;
        }



        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto para agregar.");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.");
                return;
            }

            try
            {

                var fila = dgvProductos.SelectedRows[0];

                var productoSeleccionado = (Producto)fila.DataBoundItem;

                int productoId = productoSeleccionado.ProductoId;
                string nombreProducto = productoSeleccionado.Nombre;
                decimal precioUnitario = productoSeleccionado.Precio;

                var detalleExistente = ventaActual.FirstOrDefault(v => v.ProductoId == productoId);

                if (detalleExistente != null)
                {
                    detalleExistente.Cantidad += cantidad;
                    detalleExistente.Subtotal = detalleExistente.Cantidad * detalleExistente.PrecioUnitario;
                }
                else
                {
                    var nuevoDetalle = new VentaDetalle
                    {
                        ProductoId = productoId,
                        Producto = new Producto { Nombre = nombreProducto },
                        Cantidad = cantidad,
                        PrecioUnitario = precioUnitario,
                        Subtotal = cantidad * precioUnitario
                    };

                    ventaActual.Add(nuevoDetalle);
                }

                RefrescarVentaActual();

                txtCantidad.Text = "";


            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al cargar los datos:\n" + ex.Message);
            }


            

        }

        private void RefrescarVentaActual()
        {
            dgvVentaActual.DataSource = null;
            dgvVentaActual.DataSource = ventaActual.Select(v => new
            {
                v.ProductoId,
                NombreProducto = v.Producto.Nombre,
                v.Cantidad,
                v.PrecioUnitario,
                v.Subtotal
            }).ToList();

            decimal totalVenta = ventaActual.Sum(d => d.Subtotal);
            lblTotalVenta.Text = $"Total: ${totalVenta:F2}";

        }

        private void ConfirmarVenta_Click(object sender, EventArgs e)
        {
            if (ventaActual.Count == 0)
            {
                MessageBox.Show("No hay productos agregados a la venta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbTurno.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un turno (mediodía o noche).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime fechaSeleccionada = dtpFechaVenta.Value;
            DateTime hoy = DateTime.Today;

            if (fechaSeleccionada.Date > hoy)
            {
                MessageBox.Show("La fecha de la venta no puede ser futura.", "Error de Fecha", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string turno = cmbTurno.SelectedItem.ToString();

            try
            {
                Venta venta = new Venta
                {
                    Fecha = fechaSeleccionada,
                    Turno = turno,
                    Total = ventaActual.Sum(d => d.Subtotal),
                    Detalles = ventaActual
                };

                foreach (var detalle in ventaActual)
                {
                    detalle.Producto = null;
                    detalle.VentaDetalleId = 0;
                }

                VentaNegocio ventaNegocio = new VentaNegocio();
                ventaNegocio.RegistrarVenta(venta, ventaActual);

                MessageBox.Show("Venta registrada Exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ventaActual.Clear();
                dgvVentaActual.DataSource = null;
                lblTotalVenta.Text = "$0";
                cmbTurno.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\nDetalles: {ex.InnerException?.Message}");
            }


        }

        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (dgvVentaActual.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto para eliminar");
                return;
            }

            var filaSeleccionada = dgvVentaActual.SelectedRows[0];
            int productoId = (int)filaSeleccionada.Cells["ProductoId"].Value;

            var item = ventaActual.FirstOrDefault(d => d.ProductoId == productoId);

            if (item != null)
            {
                ventaActual.Remove(item);
                RefrescarVentaActual();
            }

        }
    }
}
