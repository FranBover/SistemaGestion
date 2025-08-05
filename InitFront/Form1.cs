using System.Runtime.InteropServices;

namespace InitFront
{
    public partial class Form1 : Form
    {

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;


        public Form1()
        {
            InitializeComponent();


        }

        private void AbrirFormulario(Form formulario)
        {
            // Limpiar el panel antes de abrir un nuevo formulario
            if (panelContenedor.Controls.Count > 0)
                panelContenedor.Controls.RemoveAt(0);

            formulario.TopLevel = false;
            formulario.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(formulario);
            panelContenedor.Tag = formulario;
            formulario.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new VentasForm());

        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new ProductosForm());

        }

        private void btnGastos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GastosForm());
        }

        private void btnVerVentas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new VerVentasForm());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new ReportesForm());
        }
    }
}
