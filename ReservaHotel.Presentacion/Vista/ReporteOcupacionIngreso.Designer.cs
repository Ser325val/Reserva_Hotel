namespace ReservaHotel.Presentacion.Vista
{
    partial class ReporteOcupacionIngreso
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
            btnRegresar = new Button();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            lblTasaOcupacion = new Label();
            lblIngresoTotal = new Label();
            btnGenerarReporte = new Button();
            dgvDetallesIngresos = new DataGridView();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesIngresos).BeginInit();
            SuspendLayout();
            // 
            // btnRegresar
            // 
            btnRegresar.AutoSize = true;
            btnRegresar.Location = new Point(26, 581);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(95, 35);
            btnRegresar.TabIndex = 0;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Location = new Point(132, 93);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(365, 31);
            dtpFechaInicio.TabIndex = 1;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(616, 93);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(351, 31);
            dtpFechaFin.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 93);
            label1.Name = "label1";
            label1.Size = new Size(108, 25);
            label1.TabIndex = 3;
            label1.Text = "Fecha Inicio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(522, 97);
            label2.Name = "label2";
            label2.Size = new Size(88, 25);
            label2.TabIndex = 4;
            label2.Text = "Fecha Fin";
            // 
            // lblTasaOcupacion
            // 
            lblTasaOcupacion.AutoSize = true;
            lblTasaOcupacion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTasaOcupacion.Location = new Point(342, 149);
            lblTasaOcupacion.Name = "lblTasaOcupacion";
            lblTasaOcupacion.Size = new Size(152, 28);
            lblTasaOcupacion.TabIndex = 5;
            lblTasaOcupacion.Text = "Tasa Ocupacion";
            // 
            // lblIngresoTotal
            // 
            lblIngresoTotal.AutoSize = true;
            lblIngresoTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblIngresoTotal.Location = new Point(522, 149);
            lblIngresoTotal.Name = "lblIngresoTotal";
            lblIngresoTotal.Size = new Size(130, 28);
            lblIngresoTotal.TabIndex = 6;
            lblIngresoTotal.Text = "Ingreso Total";
            // 
            // btnGenerarReporte
            // 
            btnGenerarReporte.AutoSize = true;
            btnGenerarReporte.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnGenerarReporte.Location = new Point(396, 203);
            btnGenerarReporte.Name = "btnGenerarReporte";
            btnGenerarReporte.Size = new Size(206, 42);
            btnGenerarReporte.TabIndex = 7;
            btnGenerarReporte.Text = "Generar Reporte";
            btnGenerarReporte.UseVisualStyleBackColor = true;
            btnGenerarReporte.Click += btnGenerarReporte_Click;
            // 
            // dgvDetallesIngresos
            // 
            dgvDetallesIngresos.AllowUserToAddRows = false;
            dgvDetallesIngresos.AllowUserToDeleteRows = false;
            dgvDetallesIngresos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallesIngresos.Location = new Point(68, 251);
            dgvDetallesIngresos.Name = "dgvDetallesIngresos";
            dgvDetallesIngresos.ReadOnly = true;
            dgvDetallesIngresos.RowHeadersWidth = 51;
            dgvDetallesIngresos.Size = new Size(861, 314);
            dgvDetallesIngresos.TabIndex = 8;
            dgvDetallesIngresos.CellContentClick += dgvDetallesIngresos_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label3.Location = new Point(313, 24);
            label3.Name = "label3";
            label3.Size = new Size(382, 35);
            label3.TabIndex = 9;
            label3.Text = "Reporte de Ocupacion E Ingreso";
            // 
            // ReporteOcupacionIngreso
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(993, 664);
            ControlBox = false;
            Controls.Add(label3);
            Controls.Add(dgvDetallesIngresos);
            Controls.Add(btnGenerarReporte);
            Controls.Add(lblIngresoTotal);
            Controls.Add(lblTasaOcupacion);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(btnRegresar);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReporteOcupacionIngreso";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reporte de Ocupacion e Ingreso";
            Load += ReporteOcupacionIngreso_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetallesIngresos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegresar;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private Label label1;
        private Label label2;
        private Label lblTasaOcupacion;
        private Label lblIngresoTotal;
        private Button btnGenerarReporte;
        private DataGridView dgvDetallesIngresos;
        private Label label3;
    }
}