namespace ReservaHotel.Presentacion.Vista
{
    partial class FrmUsuario1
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
            lblUsua = new Label();
            label1 = new Label();
            label2 = new Label();
            btnComprarServicio = new Button();
            btnSalirUsuario = new Button();
            btnDisponibilidad = new Button();
            SuspendLayout();
            // 
            // lblUsua
            // 
            lblUsua.AutoSize = true;
            lblUsua.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblUsua.Location = new Point(298, 28);
            lblUsua.Margin = new Padding(4, 0, 4, 0);
            lblUsua.Name = "lblUsua";
            lblUsua.Size = new Size(97, 32);
            lblUsua.TabIndex = 0;
            lblUsua.Text = "Usuario";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label1.Location = new Point(162, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(143, 35);
            label1.TabIndex = 1;
            label1.Text = "Bienvenido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label2.Location = new Point(168, 60);
            label2.Name = "label2";
            label2.Size = new Size(214, 35);
            label2.TabIndex = 2;
            label2.Text = "Que desea hacer?";
            // 
            // btnComprarServicio
            // 
            btnComprarServicio.Location = new Point(311, 125);
            btnComprarServicio.Name = "btnComprarServicio";
            btnComprarServicio.Size = new Size(205, 65);
            btnComprarServicio.TabIndex = 4;
            btnComprarServicio.Text = "Comprar un Servicio";
            btnComprarServicio.UseVisualStyleBackColor = true;
            btnComprarServicio.Click += btnComprarServicio_Click;
            // 
            // btnSalirUsuario
            // 
            btnSalirUsuario.Location = new Point(22, 209);
            btnSalirUsuario.Name = "btnSalirUsuario";
            btnSalirUsuario.Size = new Size(109, 40);
            btnSalirUsuario.TabIndex = 5;
            btnSalirUsuario.Text = "Salir";
            btnSalirUsuario.UseVisualStyleBackColor = true;
            btnSalirUsuario.Click += button3_Click;
            // 
            // btnDisponibilidad
            // 
            btnDisponibilidad.Location = new Point(44, 125);
            btnDisponibilidad.Name = "btnDisponibilidad";
            btnDisponibilidad.Size = new Size(249, 65);
            btnDisponibilidad.TabIndex = 6;
            btnDisponibilidad.Text = "Ver Habitaciones Disponibles";
            btnDisponibilidad.UseVisualStyleBackColor = true;
            btnDisponibilidad.Click += btnDisponibilidad_Click;
            // 
            // FrmUsuario1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(546, 298);
            ControlBox = false;
            Controls.Add(btnDisponibilidad);
            Controls.Add(btnSalirUsuario);
            Controls.Add(btnComprarServicio);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblUsua);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmUsuario1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Usuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsua;
        private Label label1;
        private Label label2;
        private Button btnComprarServicio;
        private Button btnSalirUsuario;
        private Button btnDisponibilidad;
    }
}