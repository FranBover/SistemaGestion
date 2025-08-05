namespace InitFront
{
    partial class ReportesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            btnActualizar = new Button();
            cartesianVentas = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            cartesianIngresosVsGastos = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pieGastosPorTipo = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dtpDesde
            // 
            dtpDesde.Location = new Point(48, 3);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(200, 23);
            dtpDesde.TabIndex = 0;
            // 
            // dtpHasta
            // 
            dtpHasta.Location = new Point(297, 3);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(200, 23);
            dtpHasta.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(0, 10, 0, 0);
            label1.Size = new Size(39, 25);
            label1.TabIndex = 2;
            label1.Text = "Desde";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(254, 0);
            label2.Name = "label2";
            label2.Padding = new Padding(0, 10, 0, 0);
            label2.Size = new Size(37, 25);
            label2.TabIndex = 3;
            label2.Text = "Hasta";
            // 
            // btnActualizar
            // 
            btnActualizar.AllowDrop = true;
            btnActualizar.Location = new Point(503, 3);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // cartesianVentas
            // 
            cartesianVentas.Location = new Point(3, 32);
            cartesianVentas.Name = "cartesianVentas";
            cartesianVentas.Size = new Size(837, 274);
            cartesianVentas.TabIndex = 5;
            // 
            // cartesianIngresosVsGastos
            // 
            cartesianIngresosVsGastos.Location = new Point(3, 312);
            cartesianIngresosVsGastos.Name = "cartesianIngresosVsGastos";
            cartesianIngresosVsGastos.Size = new Size(837, 274);
            cartesianIngresosVsGastos.TabIndex = 6;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(dtpDesde);
            flowLayoutPanel1.Controls.Add(label2);
            flowLayoutPanel1.Controls.Add(dtpHasta);
            flowLayoutPanel1.Controls.Add(btnActualizar);
            flowLayoutPanel1.Controls.Add(cartesianVentas);
            flowLayoutPanel1.Controls.Add(cartesianIngresosVsGastos);
            flowLayoutPanel1.Controls.Add(pieGastosPorTipo);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(955, 1100);
            flowLayoutPanel1.TabIndex = 7;
            // 
            // pieGastosPorTipo
            // 
            pieGastosPorTipo.Dock = DockStyle.Top;
            pieGastosPorTipo.InitialRotation = 0D;
            pieGastosPorTipo.IsClockwise = true;
            pieGastosPorTipo.Location = new Point(3, 592);
            pieGastosPorTipo.MaxAngle = 360D;
            pieGastosPorTipo.Name = "pieGastosPorTipo";
            pieGastosPorTipo.Size = new Size(537, 399);
            pieGastosPorTipo.TabIndex = 7;
            pieGastosPorTipo.Total = null;
            // 
            // ReportesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(955, 1100);
            Controls.Add(flowLayoutPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReportesForm";
            Text = "ReportesForm";
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Label label1;
        private Label label2;
        private Button btnActualizar;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianVentas;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianIngresosVsGastos;
        private FlowLayoutPanel flowLayoutPanel1;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart pieGastosPorTipo;
    }
}