namespace InitFront
{
    partial class VentasForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            dtpFechaVenta = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            cmbTurno = new ComboBox();
            txtBuscarProducto = new TextBox();
            dgvProductos = new DataGridView();
            ProductoId = new DataGridViewTextBoxColumn();
            nombreDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            precioDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            descripcionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productoBindingSource = new BindingSource(components);
            btnAgregarProducto = new Button();
            dgvVentaActual = new DataGridView();
            lblTotalVenta = new Label();
            ConfirmarVenta = new Button();
            txtCantidad = new TextBox();
            btnEliminarProducto = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productoBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVentaActual).BeginInit();
            SuspendLayout();
            // 
            // dtpFechaVenta
            // 
            dtpFechaVenta.Location = new Point(133, 31);
            dtpFechaVenta.Name = "dtpFechaVenta";
            dtpFechaVenta.Size = new Size(240, 23);
            dtpFechaVenta.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(133, 8);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 1;
            label1.Text = "Fecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(390, 8);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 2;
            label2.Text = "Turno";
            // 
            // cmbTurno
            // 
            cmbTurno.FormattingEnabled = true;
            cmbTurno.Location = new Point(390, 31);
            cmbTurno.Name = "cmbTurno";
            cmbTurno.Size = new Size(92, 23);
            cmbTurno.TabIndex = 3;
            // 
            // txtBuscarProducto
            // 
            txtBuscarProducto.Location = new Point(133, 110);
            txtBuscarProducto.Name = "txtBuscarProducto";
            txtBuscarProducto.PlaceholderText = "Buscar Producto";
            txtBuscarProducto.Size = new Size(349, 23);
            txtBuscarProducto.TabIndex = 4;
            txtBuscarProducto.TextChanged += txtBuscarProducto_TextChanged;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.Black;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { ProductoId, nombreDataGridViewTextBoxColumn, precioDataGridViewTextBoxColumn, descripcionDataGridViewTextBoxColumn });
            dgvProductos.DataSource = productoBindingSource;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvProductos.DefaultCellStyle = dataGridViewCellStyle6;
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.Location = new Point(133, 151);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProductos.Size = new Size(473, 245);
            dgvProductos.TabIndex = 6;
            // 
            // ProductoId
            // 
            ProductoId.DataPropertyName = "ProductoId";
            ProductoId.HeaderText = "ProductoId";
            ProductoId.Name = "ProductoId";
            ProductoId.ReadOnly = true;
            // 
            // nombreDataGridViewTextBoxColumn
            // 
            nombreDataGridViewTextBoxColumn.DataPropertyName = "Nombre";
            nombreDataGridViewTextBoxColumn.HeaderText = "Nombre";
            nombreDataGridViewTextBoxColumn.Name = "nombreDataGridViewTextBoxColumn";
            nombreDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // precioDataGridViewTextBoxColumn
            // 
            precioDataGridViewTextBoxColumn.DataPropertyName = "Precio";
            precioDataGridViewTextBoxColumn.HeaderText = "Precio";
            precioDataGridViewTextBoxColumn.Name = "precioDataGridViewTextBoxColumn";
            precioDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // descripcionDataGridViewTextBoxColumn
            // 
            descripcionDataGridViewTextBoxColumn.DataPropertyName = "Descripcion";
            descripcionDataGridViewTextBoxColumn.HeaderText = "Descripcion";
            descripcionDataGridViewTextBoxColumn.Name = "descripcionDataGridViewTextBoxColumn";
            descripcionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // productoBindingSource
            // 
            productoBindingSource.DataSource = typeof(CapaEntidades.Producto);
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.Location = new Point(502, 422);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(75, 23);
            btnAgregarProducto.TabIndex = 7;
            btnAgregarProducto.Text = "Agregar";
            btnAgregarProducto.UseVisualStyleBackColor = true;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // dgvVentaActual
            // 
            dgvVentaActual.AllowUserToDeleteRows = false;
            dgvVentaActual.BackgroundColor = Color.White;
            dgvVentaActual.BorderStyle = BorderStyle.None;
            dgvVentaActual.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvVentaActual.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(24, 25, 29);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvVentaActual.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvVentaActual.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvVentaActual.DefaultCellStyle = dataGridViewCellStyle8;
            dgvVentaActual.EnableHeadersVisualStyles = false;
            dgvVentaActual.Location = new Point(133, 451);
            dgvVentaActual.Name = "dgvVentaActual";
            dgvVentaActual.ReadOnly = true;
            dgvVentaActual.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvVentaActual.Size = new Size(473, 150);
            dgvVentaActual.TabIndex = 8;
            // 
            // lblTotalVenta
            // 
            lblTotalVenta.AutoSize = true;
            lblTotalVenta.Location = new Point(616, 586);
            lblTotalVenta.Name = "lblTotalVenta";
            lblTotalVenta.Size = new Size(39, 15);
            lblTotalVenta.TabIndex = 9;
            lblTotalVenta.Text = "Total: ";
            // 
            // ConfirmarVenta
            // 
            ConfirmarVenta.Location = new Point(404, 620);
            ConfirmarVenta.Name = "ConfirmarVenta";
            ConfirmarVenta.Size = new Size(173, 23);
            ConfirmarVenta.TabIndex = 10;
            ConfirmarVenta.Text = "Confirmar Venta";
            ConfirmarVenta.UseVisualStyleBackColor = true;
            ConfirmarVenta.Click += ConfirmarVenta_Click;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(390, 422);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(95, 23);
            txtCantidad.TabIndex = 11;
            // 
            // btnEliminarProducto
            // 
            btnEliminarProducto.Location = new Point(133, 620);
            btnEliminarProducto.Name = "btnEliminarProducto";
            btnEliminarProducto.Size = new Size(132, 23);
            btnEliminarProducto.TabIndex = 12;
            btnEliminarProducto.Text = "Eliminar Producto";
            btnEliminarProducto.UseVisualStyleBackColor = true;
            btnEliminarProducto.Click += btnEliminarProducto_Click;
            // 
            // VentasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 700);
            Controls.Add(btnEliminarProducto);
            Controls.Add(txtCantidad);
            Controls.Add(ConfirmarVenta);
            Controls.Add(lblTotalVenta);
            Controls.Add(dgvVentaActual);
            Controls.Add(btnAgregarProducto);
            Controls.Add(dgvProductos);
            Controls.Add(txtBuscarProducto);
            Controls.Add(cmbTurno);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpFechaVenta);
            FormBorderStyle = FormBorderStyle.None;
            Name = "VentasForm";
            Text = "VentasForm";
            Load += VentasForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)productoBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVentaActual).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFechaVenta;
        private Label label1;
        private Label label2;
        private ComboBox cmbTurno;
        private TextBox txtBuscarProducto;
        private DataGridView dgvProductos;
        private Button btnAgregarProducto;
        private DataGridView dgvVentaActual;
        private Label lblTotalVenta;
        private Button ConfirmarVenta;
        private BindingSource productoBindingSource;
        private DataGridViewTextBoxColumn ProductoId;
        private DataGridViewTextBoxColumn nombreDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn precioDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descripcionDataGridViewTextBoxColumn;
        private TextBox txtCantidad;
        private Button btnEliminarProducto;
    }
}