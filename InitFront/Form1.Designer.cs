namespace InitFront
{
    partial class Form1 : Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnVerVentas = new Button();
            btnReportes = new Button();
            btnGastos = new Button();
            btnProductos = new Button();
            btnVentas = new Button();
            panelContenedor = new Panel();
            panel1 = new Panel();
            nightControlBox1 = new ReaLTaiizor.Controls.NightControlBox();
            pictureBox1 = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            panel4 = new Panel();
            panel3 = new Panel();
            panel5 = new Panel();
            panel6 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // btnVerVentas
            // 
            btnVerVentas.BackColor = Color.FromArgb(24, 25, 29);
            btnVerVentas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerVentas.ForeColor = Color.White;
            btnVerVentas.Image = (Image)resources.GetObject("btnVerVentas.Image");
            btnVerVentas.ImageAlign = ContentAlignment.MiddleLeft;
            btnVerVentas.Location = new Point(-13, -15);
            btnVerVentas.Name = "btnVerVentas";
            btnVerVentas.Padding = new Padding(25, 0, 0, 0);
            btnVerVentas.Size = new Size(235, 86);
            btnVerVentas.TabIndex = 4;
            btnVerVentas.Text = "Ver Ventas";
            btnVerVentas.UseVisualStyleBackColor = false;
            btnVerVentas.Click += btnVerVentas_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(24, 24, 29);
            btnReportes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReportes.ForeColor = Color.White;
            btnReportes.Image = (Image)resources.GetObject("btnReportes.Image");
            btnReportes.ImageAlign = ContentAlignment.MiddleLeft;
            btnReportes.Location = new Point(-13, -15);
            btnReportes.Name = "btnReportes";
            btnReportes.Padding = new Padding(25, 0, 0, 0);
            btnReportes.Size = new Size(237, 89);
            btnReportes.TabIndex = 3;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnGastos
            // 
            btnGastos.BackColor = Color.FromArgb(23, 24, 29);
            btnGastos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGastos.ForeColor = Color.White;
            btnGastos.Image = (Image)resources.GetObject("btnGastos.Image");
            btnGastos.ImageAlign = ContentAlignment.MiddleLeft;
            btnGastos.Location = new Point(-9, -20);
            btnGastos.Name = "btnGastos";
            btnGastos.Padding = new Padding(20, 0, 0, 0);
            btnGastos.Size = new Size(228, 94);
            btnGastos.TabIndex = 2;
            btnGastos.Text = "Gastos";
            btnGastos.UseVisualStyleBackColor = false;
            btnGastos.Click += btnGastos_Click;
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.FromArgb(23, 24, 29);
            btnProductos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProductos.ForeColor = Color.White;
            btnProductos.Image = (Image)resources.GetObject("btnProductos.Image");
            btnProductos.ImageAlign = ContentAlignment.MiddleLeft;
            btnProductos.Location = new Point(-13, -15);
            btnProductos.Name = "btnProductos";
            btnProductos.Padding = new Padding(25, 0, 0, 0);
            btnProductos.Size = new Size(244, 84);
            btnProductos.TabIndex = 1;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnVentas
            // 
            btnVentas.BackColor = Color.FromArgb(23, 24, 29);
            btnVentas.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVentas.ForeColor = Color.White;
            btnVentas.Image = (Image)resources.GetObject("btnVentas.Image");
            btnVentas.ImageAlign = ContentAlignment.MiddleLeft;
            btnVentas.Location = new Point(-28, -11);
            btnVentas.Name = "btnVentas";
            btnVentas.Padding = new Padding(40, 0, 0, 0);
            btnVentas.Size = new Size(246, 82);
            btnVentas.TabIndex = 0;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = false;
            btnVentas.Click += btnVentas_Click;
            // 
            // panelContenedor
            // 
            panelContenedor.Location = new Point(206, 42);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(794, 658);
            panelContenedor.TabIndex = 1;
            panelContenedor.Paint += panel2_Paint;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(nightControlBox1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 36);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            panel1.MouseDown += panel1_MouseDown;
            // 
            // nightControlBox1
            // 
            nightControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nightControlBox1.BackColor = Color.Transparent;
            nightControlBox1.CloseHoverColor = Color.FromArgb(199, 80, 80);
            nightControlBox1.CloseHoverForeColor = Color.White;
            nightControlBox1.DefaultLocation = true;
            nightControlBox1.DisableMaximizeColor = Color.FromArgb(105, 105, 105);
            nightControlBox1.DisableMinimizeColor = Color.FromArgb(105, 105, 105);
            nightControlBox1.EnableCloseColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.EnableMaximizeButton = true;
            nightControlBox1.EnableMaximizeColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.EnableMinimizeButton = true;
            nightControlBox1.EnableMinimizeColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.Location = new Point(861, 0);
            nightControlBox1.MaximizeHoverColor = Color.FromArgb(15, 255, 255, 255);
            nightControlBox1.MaximizeHoverForeColor = Color.White;
            nightControlBox1.MinimizeHoverColor = Color.FromArgb(15, 255, 255, 255);
            nightControlBox1.MinimizeHoverForeColor = Color.White;
            nightControlBox1.Name = "nightControlBox1";
            nightControlBox1.Size = new Size(139, 31);
            nightControlBox1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_menu_50;
            pictureBox1.Location = new Point(12, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(28, 26);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(23, 24, 29);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(panel4);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Controls.Add(panel5);
            flowLayoutPanel1.Controls.Add(panel6);
            flowLayoutPanel1.Dock = DockStyle.Left;
            flowLayoutPanel1.Location = new Point(0, 36);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(200, 664);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnVentas);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(197, 54);
            panel2.TabIndex = 5;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnProductos);
            panel4.Location = new Point(3, 63);
            panel4.Name = "panel4";
            panel4.Size = new Size(197, 54);
            panel4.TabIndex = 5;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnGastos);
            panel3.Location = new Point(3, 123);
            panel3.Name = "panel3";
            panel3.Size = new Size(197, 54);
            panel3.TabIndex = 5;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnReportes);
            panel5.Location = new Point(3, 183);
            panel5.Name = "panel5";
            panel5.Size = new Size(197, 54);
            panel5.TabIndex = 5;
            // 
            // panel6
            // 
            panel6.Controls.Add(btnVerVentas);
            panel6.Location = new Point(3, 243);
            panel6.Name = "panel6";
            panel6.Size = new Size(197, 54);
            panel6.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 700);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            Controls.Add(panelContenedor);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "CarriPollo";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panelContenedor;
        private Button btnReportes;
        private Button btnGastos;
        private Button btnProductos;
        private Button btnVentas;
        private Button btnVerVentas;
        private Panel panel1;
        private PictureBox pictureBox1;
        private ReaLTaiizor.Controls.NightControlBox nightControlBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
    }
}
