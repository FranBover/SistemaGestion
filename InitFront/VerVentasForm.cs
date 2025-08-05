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
using CapaEntidades;

namespace InitFront
{
    public partial class VerVentasForm : Form
    {



        public VerVentasForm()
        {
            InitializeComponent();
        }

        private VentaNegocio _ventasNegocio = new VentaNegocio();
        private List<Venta> todasLasVentas = new List<Venta>();


        private void CargarVentas(DateTime fecha)
        {
            var ventas = _ventasNegocio.ObtenerVentasPorFecha(fecha);
            dgvVentas.DataSource = null;
            dgvVentas.AutoGenerateColumns = true;
            dgvVentas.DataSource = ventas;

        }

        private void VerVentasForm_Load_1(object sender, EventArgs e)
        {
            dtpFiltroFecha.Value = DateTime.Now;
            CargarVentas(dtpFiltroFecha.Value);
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarVentas(dtpFiltroFecha.Value);
        }



        private void dgvDetalles_SelectionChanged(object sender, EventArgs e)
        {

        }

     

        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvVentas_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvVentas.Rows[e.RowIndex];
                int ventaId = Convert.ToInt32(fila.Cells[0].Value); // Asegurate que la columna se llame así


               

                Venta ventaSeleccionada = fila.DataBoundItem as Venta;

                var detalles = _ventasNegocio.ObtenerDetallesPorVentaId(ventaSeleccionada.VentaId);


                dgvDetalles.DataSource = null;
                dgvDetalles.AutoGenerateColumns = true;
                dgvDetalles.DataSource = detalles.Select(d=> new
                {
                    producto = d.Producto.Nombre,
                    d.Cantidad,
                    precio = d.PrecioUnitario,
                    d.Subtotal
                }).ToList();
            }
        }
    }
}
