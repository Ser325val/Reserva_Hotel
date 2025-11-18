namespace ReservaHotel.Presentacion.Vista
{
    partial class FrmGestionar_Servicios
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
            dgvServicios = new DataGridView();
            txtNombreServ = new TextBox();
            label1 = new Label();
            btnRegresar = new Button();
            txtPrecio = new TextBox();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnEliminar = new Button();
            label2 = new Label();
            gbAcciones = new GroupBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            gbAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToDeleteRows = false;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.Location = new Point(74, 201);
            dgvServicios.Margin = new Padding(4);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.RowHeadersWidth = 51;
            dgvServicios.Size = new Size(538, 262);
            dgvServicios.TabIndex = 0;
            dgvServicios.CellContentClick += dgvServicios_CellContentClick;
            dgvServicios.SelectionChanged += dgvServicios_SelectionChanged;
            // 
            // txtNombreServ
            // 
            txtNombreServ.Location = new Point(242, 79);
            txtNombreServ.Margin = new Padding(4);
            txtNombreServ.Name = "txtNombreServ";
            txtNombreServ.Size = new Size(155, 31);
            txtNombreServ.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 79);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(183, 25);
            label1.TabIndex = 2;
            label1.Text = "Nombre del Servicio";
            // 
            // btnRegresar
            // 
            btnRegresar.AutoSize = true;
            btnRegresar.Location = new Point(27, 484);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(95, 35);
            btnRegresar.TabIndex = 3;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(242, 128);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 31);
            txtPrecio.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.AutoSize = true;
            btnGuardar.Location = new Point(29, 40);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 35);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.AutoSize = true;
            btnNuevo.Location = new Point(29, 95);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 35);
            btnNuevo.TabIndex = 6;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.AutoSize = true;
            btnEliminar.Location = new Point(29, 150);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 35);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(170, 128);
            label2.Name = "label2";
            label2.Size = new Size(64, 25);
            label2.TabIndex = 8;
            label2.Text = "Precio";
            // 
            // gbAcciones
            // 
            gbAcciones.Controls.Add(btnGuardar);
            gbAcciones.Controls.Add(btnNuevo);
            gbAcciones.Controls.Add(btnEliminar);
            gbAcciones.Location = new Point(658, 79);
            gbAcciones.Name = "gbAcciones";
            gbAcciones.Size = new Size(141, 205);
            gbAcciones.TabIndex = 9;
            gbAcciones.TabStop = false;
            gbAcciones.Text = "Acciones";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label3.Location = new Point(213, 23);
            label3.Name = "label3";
            label3.Size = new Size(372, 35);
            label3.TabIndex = 10;
            label3.Text = "Gestionar Servicios Adicionales";
            // 
            // FrmGestionar_Servicios
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(846, 574);
            ControlBox = false;
            Controls.Add(label3);
            Controls.Add(gbAcciones);
            Controls.Add(label2);
            Controls.Add(txtPrecio);
            Controls.Add(btnRegresar);
            Controls.Add(label1);
            Controls.Add(txtNombreServ);
            Controls.Add(dgvServicios);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGestionar_Servicios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestionar Servicios";
            Load += FrmGestionar_Servicios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            gbAcciones.ResumeLayout(false);
            gbAcciones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvServicios;
        private TextBox txtNombreServ;
        private Label label1;
        private Button btnRegresar;
        private TextBox txtPrecio;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
        private Label label2;
        private GroupBox gbAcciones;
        private Label label3;
    }
}