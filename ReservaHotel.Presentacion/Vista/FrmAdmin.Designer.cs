namespace ReservaHotel.Presentacion.Vista
{
    partial class FrmAdmin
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
            lblAdmi = new Label();
            label1 = new Label();
            label2 = new Label();
            btnGestionarHabitacion = new Button();
            btnGestionarServicioAd = new Button();
            btnReporteOcupIngr = new Button();
            btnGestionarCliente = new Button();
            btnSalirAdmin = new Button();
            SuspendLayout();
            // 
            // lblAdmi
            // 
            lblAdmi.AutoSize = true;
            lblAdmi.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblAdmi.Location = new Point(349, 22);
            lblAdmi.Margin = new Padding(4, 0, 4, 0);
            lblAdmi.Name = "lblAdmi";
            lblAdmi.Size = new Size(85, 32);
            lblAdmi.TabIndex = 0;
            lblAdmi.Text = "Admin";
            lblAdmi.Click += lblAdmi_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label1.Location = new Point(212, 19);
            label1.Name = "label1";
            label1.Size = new Size(143, 35);
            label1.TabIndex = 1;
            label1.Text = "Bienvenido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label2.Location = new Point(228, 54);
            label2.Name = "label2";
            label2.Size = new Size(207, 32);
            label2.TabIndex = 2;
            label2.Text = "Que desea hacer?";
            // 
            // btnGestionarHabitacion
            // 
            btnGestionarHabitacion.AutoSize = true;
            btnGestionarHabitacion.Location = new Point(80, 104);
            btnGestionarHabitacion.Name = "btnGestionarHabitacion";
            btnGestionarHabitacion.Size = new Size(223, 61);
            btnGestionarHabitacion.TabIndex = 3;
            btnGestionarHabitacion.Text = "Gestionar Habitaciones";
            btnGestionarHabitacion.UseVisualStyleBackColor = true;
            btnGestionarHabitacion.Click += btnGestionarHabitacion_Click;
            // 
            // btnGestionarServicioAd
            // 
            btnGestionarServicioAd.AutoSize = true;
            btnGestionarServicioAd.Location = new Point(359, 105);
            btnGestionarServicioAd.Name = "btnGestionarServicioAd";
            btnGestionarServicioAd.Size = new Size(282, 60);
            btnGestionarServicioAd.TabIndex = 4;
            btnGestionarServicioAd.Text = "Gestionar Servicios Adicionales";
            btnGestionarServicioAd.UseVisualStyleBackColor = true;
            btnGestionarServicioAd.Click += btnGestionarServicioAd_Click;
            // 
            // btnReporteOcupIngr
            // 
            btnReporteOcupIngr.AutoSize = true;
            btnReporteOcupIngr.Location = new Point(41, 184);
            btnReporteOcupIngr.Name = "btnReporteOcupIngr";
            btnReporteOcupIngr.Size = new Size(300, 66);
            btnReporteOcupIngr.TabIndex = 5;
            btnReporteOcupIngr.Text = "Reporte de Ocupacion e Ingresos";
            btnReporteOcupIngr.UseVisualStyleBackColor = true;
            btnReporteOcupIngr.Click += btnReporteOcupIngr_Click;
            // 
            // btnGestionarCliente
            // 
            btnGestionarCliente.AutoSize = true;
            btnGestionarCliente.Location = new Point(360, 182);
            btnGestionarCliente.Name = "btnGestionarCliente";
            btnGestionarCliente.Size = new Size(281, 70);
            btnGestionarCliente.TabIndex = 6;
            btnGestionarCliente.Text = "Gestion de Clientes Frecuentes";
            btnGestionarCliente.UseVisualStyleBackColor = true;
            btnGestionarCliente.Click += btnGestionarCliente_Click;
            // 
            // btnSalirAdmin
            // 
            btnSalirAdmin.AutoSize = true;
            btnSalirAdmin.Location = new Point(60, 273);
            btnSalirAdmin.Name = "btnSalirAdmin";
            btnSalirAdmin.Size = new Size(100, 41);
            btnSalirAdmin.TabIndex = 7;
            btnSalirAdmin.Text = "Salir";
            btnSalirAdmin.UseVisualStyleBackColor = true;
            btnSalirAdmin.Click += button5_Click;
            // 
            // FrmAdmin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 366);
            ControlBox = false;
            Controls.Add(btnSalirAdmin);
            Controls.Add(btnGestionarCliente);
            Controls.Add(btnReporteOcupIngr);
            Controls.Add(btnGestionarServicioAd);
            Controls.Add(btnGestionarHabitacion);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblAdmi);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrador";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAdmi;
        private Label label1;
        private Label label2;
        private Button btnGestionarHabitacion;
        private Button btnGestionarServicioAd;
        private Button btnReporteOcupIngr;
        private Button btnGestionarCliente;
        private Button btnSalirAdmin;
    }
}