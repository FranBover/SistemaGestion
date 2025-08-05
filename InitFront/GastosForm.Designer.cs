namespace InitFront
{
    partial class GastosForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dtpFechaGasto = new DateTimePicker();
            txtDescripcion = new TextBox();
            label1 = new Label();
            txtMonto = new TextBox();
            label2 = new Label();
            cmbTipoGasto = new ComboBox();
            tipoGastoBindingSource = new BindingSource(components);
            label3 = new Label();
            btnRegistrarGasto = new Button();
            dgvGastos = new DataGridView();
            gastoIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            fechaDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            descripcionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            montoDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tipoGastoIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tipoGastoDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            gastoBindingSource = new BindingSource(components);
            label4 = new Label();
            dtpFiltro = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)tipoGastoBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGastos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gastoBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dtpFechaGasto
            // 
            dtpFechaGasto.Location = new Point(227, 37);
            dtpFechaGasto.Name = "dtpFechaGasto";
            dtpFechaGasto.Size = new Size(152, 23);
            dtpFechaGasto.TabIndex = 0;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(227, 80);
            txtDescripcion.MaxLength = 255;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(152, 23);
            txtDescripcion.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(114, 83);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 2;
            label1.Text = "Descripcion: ";
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(227, 122);
            txtMonto.MaxLength = 10;
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(152, 23);
            txtMonto.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(143, 125);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 4;
            label2.Text = "Monto:";
            // 
            // cmbTipoGasto
            // 
            cmbTipoGasto.DataSource = tipoGastoBindingSource;
            cmbTipoGasto.FormattingEnabled = true;
            cmbTipoGasto.Location = new Point(227, 170);
            cmbTipoGasto.Name = "cmbTipoGasto";
            cmbTipoGasto.Size = new Size(152, 23);
            cmbTipoGasto.TabIndex = 5;
            // 
            // tipoGastoBindingSource
            // 
            tipoGastoBindingSource.DataSource = typeof(CapaEntidades.TipoGasto);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(107, 173);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 6;
            label3.Text = "Tipo de gasto:";
            // 
            // btnRegistrarGasto
            // 
            btnRegistrarGasto.Location = new Point(273, 216);
            btnRegistrarGasto.Name = "btnRegistrarGasto";
            btnRegistrarGasto.Size = new Size(106, 23);
            btnRegistrarGasto.TabIndex = 7;
            btnRegistrarGasto.Text = "Registrar Gasto";
            btnRegistrarGasto.UseVisualStyleBackColor = true;
            btnRegistrarGasto.Click += btnRegistrarGasto_Click;
            // 
            // dgvGastos
            // 
            dgvGastos.AutoGenerateColumns = false;
            dgvGastos.BackgroundColor = Color.White;
            dgvGastos.BorderStyle = BorderStyle.None;
            dgvGastos.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvGastos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 25, 29);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvGastos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvGastos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGastos.Columns.AddRange(new DataGridViewColumn[] { gastoIdDataGridViewTextBoxColumn, fechaDataGridViewTextBoxColumn, descripcionDataGridViewTextBoxColumn, montoDataGridViewTextBoxColumn, tipoGastoIdDataGridViewTextBoxColumn, tipoGastoDataGridViewTextBoxColumn });
            dgvGastos.DataSource = gastoBindingSource;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvGastos.DefaultCellStyle = dataGridViewCellStyle2;
            dgvGastos.EnableHeadersVisualStyles = false;
            dgvGastos.Location = new Point(107, 279);
            dgvGastos.Name = "dgvGastos";
            dgvGastos.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvGastos.Size = new Size(568, 216);
            dgvGastos.TabIndex = 8;
            dgvGastos.CellContentClick += dataGridView1_CellContentClick;
            // 
            // gastoIdDataGridViewTextBoxColumn
            // 
            gastoIdDataGridViewTextBoxColumn.DataPropertyName = "GastoId";
            gastoIdDataGridViewTextBoxColumn.HeaderText = "GastoId";
            gastoIdDataGridViewTextBoxColumn.Name = "gastoIdDataGridViewTextBoxColumn";
            // 
            // fechaDataGridViewTextBoxColumn
            // 
            fechaDataGridViewTextBoxColumn.DataPropertyName = "Fecha";
            fechaDataGridViewTextBoxColumn.HeaderText = "Fecha";
            fechaDataGridViewTextBoxColumn.Name = "fechaDataGridViewTextBoxColumn";
            // 
            // descripcionDataGridViewTextBoxColumn
            // 
            descripcionDataGridViewTextBoxColumn.DataPropertyName = "Descripcion";
            descripcionDataGridViewTextBoxColumn.HeaderText = "Descripcion";
            descripcionDataGridViewTextBoxColumn.Name = "descripcionDataGridViewTextBoxColumn";
            // 
            // montoDataGridViewTextBoxColumn
            // 
            montoDataGridViewTextBoxColumn.DataPropertyName = "Monto";
            montoDataGridViewTextBoxColumn.HeaderText = "Monto";
            montoDataGridViewTextBoxColumn.Name = "montoDataGridViewTextBoxColumn";
            // 
            // tipoGastoIdDataGridViewTextBoxColumn
            // 
            tipoGastoIdDataGridViewTextBoxColumn.DataPropertyName = "TipoGastoId";
            tipoGastoIdDataGridViewTextBoxColumn.HeaderText = "TipoGastoId";
            tipoGastoIdDataGridViewTextBoxColumn.Name = "tipoGastoIdDataGridViewTextBoxColumn";
            // 
            // tipoGastoDataGridViewTextBoxColumn
            // 
            tipoGastoDataGridViewTextBoxColumn.DataPropertyName = "TipoGasto";
            tipoGastoDataGridViewTextBoxColumn.HeaderText = "TipoGasto";
            tipoGastoDataGridViewTextBoxColumn.Name = "tipoGastoDataGridViewTextBoxColumn";
            // 
            // gastoBindingSource
            // 
            gastoBindingSource.DataSource = typeof(CapaEntidades.Gasto);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(143, 43);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 9;
            label4.Text = "Fecha:";
            // 
            // dtpFiltro
            // 
            dtpFiltro.Location = new Point(348, 501);
            dtpFiltro.Name = "dtpFiltro";
            dtpFiltro.Size = new Size(200, 23);
            dtpFiltro.TabIndex = 10;
            dtpFiltro.ValueChanged += dtpFiltro_ValueChanged;
            // 
            // GastosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(825, 576);
            Controls.Add(dtpFiltro);
            Controls.Add(label4);
            Controls.Add(dgvGastos);
            Controls.Add(btnRegistrarGasto);
            Controls.Add(label3);
            Controls.Add(cmbTipoGasto);
            Controls.Add(label2);
            Controls.Add(txtMonto);
            Controls.Add(label1);
            Controls.Add(txtDescripcion);
            Controls.Add(dtpFechaGasto);
            FormBorderStyle = FormBorderStyle.None;
            Name = "GastosForm";
            Text = "Gastos";
            Load += GastosForm_Load;
            ((System.ComponentModel.ISupportInitialize)tipoGastoBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGastos).EndInit();
            ((System.ComponentModel.ISupportInitialize)gastoBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFechaGasto;
        private TextBox txtDescripcion;
        private Label label1;
        private TextBox txtMonto;
        private Label label2;
        private ComboBox cmbTipoGasto;
        private Label label3;
        private Button btnRegistrarGasto;
        private DataGridView dgvGastos;
        private Label label4;
        private DataGridViewTextBoxColumn gastoIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fechaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descripcionDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn montoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tipoGastoIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tipoGastoDataGridViewTextBoxColumn;
        private BindingSource gastoBindingSource;
        private DateTimePicker dtpFiltro;
        private BindingSource tipoGastoBindingSource;
    }
}