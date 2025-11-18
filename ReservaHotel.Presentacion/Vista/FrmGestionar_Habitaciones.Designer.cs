namespace ReservaHotel.Presentacion.Vista
{
    partial class FrmGestionar_Habitaciones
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
            cmbTipoHab = new ComboBox();
            dgvHabitaciones = new DataGridView();
            txtNumHab = new TextBox();
            cmbEstado = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            label4 = new Label();
            btnRegreso = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHabitaciones).BeginInit();
            SuspendLayout();
            // 
            // cmbTipoHab
            // 
            cmbTipoHab.FormattingEnabled = true;
            cmbTipoHab.Location = new Point(160, 114);
            cmbTipoHab.Name = "cmbTipoHab";
            cmbTipoHab.Size = new Size(151, 33);
            cmbTipoHab.TabIndex = 0;
            cmbTipoHab.SelectedIndexChanged += cmbTipoHab_SelectedIndexChanged;
            // 
            // dgvHabitaciones
            // 
            dgvHabitaciones.AllowUserToAddRows = false;
            dgvHabitaciones.AllowUserToDeleteRows = false;
            dgvHabitaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHabitaciones.Location = new Point(450, 71);
            dgvHabitaciones.Name = "dgvHabitaciones";
            dgvHabitaciones.ReadOnly = true;
            dgvHabitaciones.RowHeadersWidth = 51;
            dgvHabitaciones.Size = new Size(586, 263);
            dgvHabitaciones.TabIndex = 1;
            dgvHabitaciones.CellContentClick += dgvHabitaciones_CellContentClick;
            dgvHabitaciones.SelectionChanged += dgvHabitaciones_SelectionChanged;
            // 
            // txtNumHab
            // 
            txtNumHab.Location = new Point(295, 71);
            txtNumHab.Name = "txtNumHab";
            txtNumHab.Size = new Size(125, 31);
            txtNumHab.TabIndex = 2;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(160, 159);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 33);
            cmbEstado.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(73, 71);
            label1.Name = "label1";
            label1.Size = new Size(216, 28);
            label1.TabIndex = 4;
            label1.Text = "Numero de habitacion";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(73, 113);
            label2.Name = "label2";
            label2.Size = new Size(52, 28);
            label2.TabIndex = 5;
            label2.Text = "Tipo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(73, 155);
            label3.Name = "label3";
            label3.Size = new Size(72, 28);
            label3.TabIndex = 6;
            label3.Text = "Estado";
            // 
            // btnNuevo
            // 
            btnNuevo.AutoSize = true;
            btnNuevo.Location = new Point(195, 264);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 35);
            btnNuevo.TabIndex = 7;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.AutoSize = true;
            btnGuardar.Location = new Point(195, 213);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 35);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.AutoSize = true;
            btnEliminar.Location = new Point(195, 315);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 35);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label4.Location = new Point(371, 9);
            label4.Name = "label4";
            label4.Size = new Size(279, 35);
            label4.TabIndex = 10;
            label4.Text = "Gestionar Habitaciones";
            // 
            // btnRegreso
            // 
            btnRegreso.AutoSize = true;
            btnRegreso.Location = new Point(12, 354);
            btnRegreso.Name = "btnRegreso";
            btnRegreso.Size = new Size(95, 35);
            btnRegreso.TabIndex = 11;
            btnRegreso.Text = "Regresar";
            btnRegreso.UseVisualStyleBackColor = true;
            btnRegreso.Click += btnRegreso_Click;
            // 
            // FrmGestionar_Habitaciones
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1054, 438);
            ControlBox = false;
            Controls.Add(btnRegreso);
            Controls.Add(label4);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbEstado);
            Controls.Add(txtNumHab);
            Controls.Add(dgvHabitaciones);
            Controls.Add(cmbTipoHab);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGestionar_Habitaciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de Habitaciones";
            Load += FrmGestionar_Habitaciones_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHabitaciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTipoHab;
        private DataGridView dgvHabitaciones;
        private TextBox txtNumHab;
        private ComboBox cmbEstado;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label label4;
        private Button btnRegreso;
    }
}