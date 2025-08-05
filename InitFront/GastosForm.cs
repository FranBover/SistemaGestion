using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace InitFront
{
    public partial class GastosForm : Form
    {

        private GastoNegocio gastoNegocio = new GastoNegocio();
        private TipoGastoNegocio tipoGastoNegocio = new TipoGastoNegocio();

        public GastosForm()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRegistrarGasto_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(txtDescripcion.Text) || string.IsNullOrEmpty(txtMonto.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos.");
                    return;
                }

                decimal monto;

                if (!decimal.TryParse(txtMonto.Text, out monto))
                {
                    MessageBox.Show("Monto inválido.");
                    return;
                }

                DateTime fechaSeleccionada = dtpFechaGasto.Value;
                DateTime hoy = DateTime.Today;

                if(fechaSeleccionada.Date > hoy)
                {
                    MessageBox.Show("La fecha del gasto no puede ser futura.", "Error de Fecha", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Gasto nuevoGasto = new Gasto
                {
                    Fecha = fechaSeleccionada,
                    Descripcion = txtDescripcion.Text.Trim(),
                    Monto = monto,
                    TipoGastoId = (int)cmbTipoGasto.SelectedValue
                };

                gastoNegocio.RegistrarGasto(nuevoGasto);


                MessageBox.Show("Gasto registrado correctamente.");

                

                LimpiarFormulario();

                CargarGastos(gastoNegocio.ObtenerTodos());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el gasto: " + ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            txtDescripcion.Text = "";
            txtMonto.Text = "";
            cmbTipoGasto.SelectedIndex = 0;
            dtpFechaGasto.Value = DateTime.Now;
        }

        private void GastosForm_Load(object sender, EventArgs e)
        {

            var tipos = tipoGastoNegocio.ObtenerTodos();

            cmbTipoGasto.DataSource = tipos;
            cmbTipoGasto.DisplayMember = "Nombre";
            cmbTipoGasto.ValueMember = "Id";

            CargarGastos(gastoNegocio.ObtenerTodos());


        }

        private void CargarGastos(List<Gasto> gastos)
        {
            dgvGastos.AutoGenerateColumns = true;

            dgvGastos.DataSource = gastos.Select(g => new
            {
                g.GastoId,
                Fecha = g.Fecha.ToShortDateString(),
                g.Descripcion,
                Tipo = g.TipoGasto.Nombre,
                g.Monto
            }).ToList();
        }

        private void dtpFiltro_ValueChanged(object sender, EventArgs e)
        {
            DateTime fechaSeleccionada = dtpFiltro.Value;
            var gastosFiltrados = gastoNegocio.ObtenerPorFecha(fechaSeleccionada);
            CargarGastos(gastosFiltrados);
        }
    }
}
