namespace ReservaHotel.Presentacion.Vista
{
    partial class frmGestionarCliente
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
            label1 = new Label();
            lblFrecuencia = new Label();
            dgvClientes = new DataGridView();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtNumero = new TextBox();
            txtDni = new TextBox();
            txtEmail = new TextBox();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnEliminar = new Button();
            gbAcciones = new GroupBox();
            gbModificar = new GroupBox();
            label3 = new Label();
            label7 = new Label();
            label2 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            gbAcciones.SuspendLayout();
            gbModificar.SuspendLayout();
            SuspendLayout();
            // 
            // btnRegresar
            // 
            btnRegresar.AutoSize = true;
            btnRegresar.Location = new Point(38, 400);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(95, 35);
            btnRegresar.TabIndex = 0;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label1.Location = new Point(371, 18);
            label1.Name = "label1";
            label1.Size = new Size(352, 35);
            label1.TabIndex = 1;
            label1.Text = "Gestionar Clientes Frecuentes";
            // 
            // lblFrecuencia
            // 
            lblFrecuencia.AutoSize = true;
            lblFrecuencia.Location = new Point(469, 302);
            lblFrecuencia.Name = "lblFrecuencia";
            lblFrecuencia.Size = new Size(100, 25);
            lblFrecuencia.TabIndex = 4;
            lblFrecuencia.Text = "Frecuencia";
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(686, 75);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(745, 342);
            dgvClientes.TabIndex = 5;
            dgvClientes.CellContentClick += dgvClientes_CellContentClick;
            dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(236, 42);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 31);
            txtNombre.TabIndex = 6;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(236, 95);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 31);
            txtApellido.TabIndex = 7;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(236, 144);
            txtNumero.MaxLength = 9;
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(125, 31);
            txtNumero.TabIndex = 8;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(236, 192);
            txtDni.MaxLength = 8;
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(125, 31);
            txtDni.TabIndex = 9;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(236, 243);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(183, 31);
            txtEmail.TabIndex = 10;
            // 
            // btnGuardar
            // 
            btnGuardar.AutoSize = true;
            btnGuardar.Location = new Point(34, 47);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 35);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.AutoSize = true;
            btnNuevo.Location = new Point(34, 86);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 35);
            btnNuevo.TabIndex = 12;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.AutoSize = true;
            btnEliminar.Location = new Point(34, 125);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 35);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // gbAcciones
            // 
            gbAcciones.Controls.Add(btnGuardar);
            gbAcciones.Controls.Add(btnEliminar);
            gbAcciones.Controls.Add(btnNuevo);
            gbAcciones.Location = new Point(497, 85);
            gbAcciones.Name = "gbAcciones";
            gbAcciones.Size = new Size(158, 188);
            gbAcciones.TabIndex = 14;
            gbAcciones.TabStop = false;
            gbAcciones.Text = "Acciones";
            // 
            // gbModificar
            // 
            gbModificar.Controls.Add(label3);
            gbModificar.Controls.Add(label7);
            gbModificar.Controls.Add(label2);
            gbModificar.Controls.Add(label5);
            gbModificar.Controls.Add(label6);
            gbModificar.Controls.Add(txtNombre);
            gbModificar.Controls.Add(txtApellido);
            gbModificar.Controls.Add(txtEmail);
            gbModificar.Controls.Add(txtNumero);
            gbModificar.Controls.Add(txtDni);
            gbModificar.Location = new Point(38, 75);
            gbModificar.Name = "gbModificar";
            gbModificar.Size = new Size(425, 292);
            gbModificar.TabIndex = 15;
            gbModificar.TabStop = false;
            gbModificar.Text = "Modificar";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(149, 95);
            label3.Name = "label3";
            label3.Size = new Size(82, 25);
            label3.TabIndex = 17;
            label3.Text = "Apellido";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(174, 246);
            label7.Name = "label7";
            label7.Size = new Size(56, 25);
            label7.TabIndex = 20;
            label7.Text = "Email";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 45);
            label2.Name = "label2";
            label2.Size = new Size(81, 25);
            label2.TabIndex = 16;
            label2.Text = "Nombre";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(42, 146);
            label5.Name = "label5";
            label5.Size = new Size(189, 25);
            label5.TabIndex = 18;
            label5.Text = "Numero de Telefono ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(186, 192);
            label6.Name = "label6";
            label6.Size = new Size(44, 25);
            label6.TabIndex = 19;
            label6.Text = "DNI";
            // 
            // frmGestionarCliente
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1443, 464);
            ControlBox = false;
            Controls.Add(gbModificar);
            Controls.Add(gbAcciones);
            Controls.Add(dgvClientes);
            Controls.Add(lblFrecuencia);
            Controls.Add(label1);
            Controls.Add(btnRegresar);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmGestionarCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestionar Cliente Frecuente";
            Load += frmGestionarCliente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            gbAcciones.ResumeLayout(false);
            gbAcciones.PerformLayout();
            gbModificar.ResumeLayout(false);
            gbModificar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegresar;
        private Label label1;
        private Label lblFrecuencia;
        private DataGridView dgvClientes;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtNumero;
        private TextBox txtDni;
        private TextBox txtEmail;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
        private GroupBox gbAcciones;
        private GroupBox gbModificar;
        private Label label7;
        private Label label5;
        private Label label6;
        private Label label2;
        private Label label3;
    }
}