namespace ReservaHotel.Presentacion.Vista
{
    partial class frmReservaHabitacion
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
            btnConfirmarReserva = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            lblPrecio = new Label();
            lblTipoHabitacion = new Label();
            lblNumHabitacion = new Label();
            lblIDHabitacion = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            lblEstado = new Label();
            lblClienteId = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtFechaReserva = new TextBox();
            txtSalida = new TextBox();
            txtEntrada = new TextBox();
            lblestad = new Label();
            lblClien = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnConfirmarReserva
            // 
            btnConfirmarReserva.AutoSize = true;
            btnConfirmarReserva.Location = new Point(261, 561);
            btnConfirmarReserva.Margin = new Padding(4);
            btnConfirmarReserva.Name = "btnConfirmarReserva";
            btnConfirmarReserva.Size = new Size(175, 38);
            btnConfirmarReserva.TabIndex = 0;
            btnConfirmarReserva.Text = "Confirmar Reserva";
            btnConfirmarReserva.UseVisualStyleBackColor = true;
            btnConfirmarReserva.Click += btnConfirmarReserva_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label1.Location = new Point(73, 21);
            label1.Name = "label1";
            label1.Size = new Size(519, 35);
            label1.TabIndex = 10;
            label1.Text = "Revisa tu informacion antes de de continuar";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblPrecio);
            groupBox1.Controls.Add(lblTipoHabitacion);
            groupBox1.Controls.Add(lblNumHabitacion);
            groupBox1.Controls.Add(lblIDHabitacion);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(lblEstado);
            groupBox1.Controls.Add(lblClienteId);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtFechaReserva);
            groupBox1.Controls.Add(txtSalida);
            groupBox1.Controls.Add(txtEntrada);
            groupBox1.Controls.Add(lblestad);
            groupBox1.Controls.Add(lblClien);
            groupBox1.Location = new Point(73, 77);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(519, 477);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Detalles";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(189, 231);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(78, 25);
            lblPrecio.TabIndex = 37;
            lblPrecio.Text = "prechab";
            // 
            // lblTipoHabitacion
            // 
            lblTipoHabitacion.AutoSize = true;
            lblTipoHabitacion.Location = new Point(268, 181);
            lblTipoHabitacion.Name = "lblTipoHabitacion";
            lblTipoHabitacion.Size = new Size(65, 25);
            lblTipoHabitacion.TabIndex = 36;
            lblTipoHabitacion.Text = "tiphab";
            // 
            // lblNumHabitacion
            // 
            lblNumHabitacion.AutoSize = true;
            lblNumHabitacion.Location = new Point(324, 131);
            lblNumHabitacion.Name = "lblNumHabitacion";
            lblNumHabitacion.Size = new Size(80, 25);
            lblNumHabitacion.TabIndex = 35;
            lblNumHabitacion.Text = "numhab";
            // 
            // lblIDHabitacion
            // 
            lblIDHabitacion.AutoSize = true;
            lblIDHabitacion.Location = new Point(261, 81);
            lblIDHabitacion.Name = "lblIDHabitacion";
            lblIDHabitacion.Size = new Size(72, 25);
            lblIDHabitacion.TabIndex = 34;
            lblIDHabitacion.Text = "codhab";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(113, 181);
            label10.Name = "label10";
            label10.Size = new Size(147, 25);
            label10.TabIndex = 33;
            label10.Text = "Tipo Habitacion:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(113, 231);
            label9.Name = "label9";
            label9.Size = new Size(68, 25);
            label9.TabIndex = 32;
            label9.Text = "Precio:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(113, 131);
            label8.Name = "label8";
            label8.Size = new Size(205, 25);
            label8.TabIndex = 31;
            label8.Text = "Numero de Habitacion:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(113, 81);
            label7.Name = "label7";
            label7.Size = new Size(128, 25);
            label7.TabIndex = 30;
            label7.Text = "ID Habitacion:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(315, 419);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 25);
            lblEstado.TabIndex = 29;
            lblEstado.Text = "estad";
            // 
            // lblClienteId
            // 
            lblClienteId.AutoSize = true;
            lblClienteId.Location = new Point(286, 34);
            lblClienteId.Name = "lblClienteId";
            lblClienteId.Size = new Size(70, 25);
            lblClienteId.TabIndex = 28;
            lblClienteId.Text = "codclie";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(113, 339);
            label4.Name = "label4";
            label4.Size = new Size(112, 25);
            label4.TabIndex = 27;
            label4.Text = "Fecha Salida";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(113, 379);
            label3.Name = "label3";
            label3.Size = new Size(154, 25);
            label3.TabIndex = 26;
            label3.Text = "Fecha de Reserva";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 299);
            label2.Name = "label2";
            label2.Size = new Size(126, 25);
            label2.TabIndex = 25;
            label2.Text = "Fecha Entrada";
            // 
            // txtFechaReserva
            // 
            txtFechaReserva.Location = new Point(297, 379);
            txtFechaReserva.Name = "txtFechaReserva";
            txtFechaReserva.ReadOnly = true;
            txtFechaReserva.Size = new Size(155, 31);
            txtFechaReserva.TabIndex = 24;
            // 
            // txtSalida
            // 
            txtSalida.Location = new Point(297, 339);
            txtSalida.Name = "txtSalida";
            txtSalida.ReadOnly = true;
            txtSalida.Size = new Size(155, 31);
            txtSalida.TabIndex = 23;
            // 
            // txtEntrada
            // 
            txtEntrada.Location = new Point(297, 296);
            txtEntrada.Name = "txtEntrada";
            txtEntrada.ReadOnly = true;
            txtEntrada.Size = new Size(155, 31);
            txtEntrada.TabIndex = 22;
            // 
            // lblestad
            // 
            lblestad.AutoSize = true;
            lblestad.Location = new Point(113, 419);
            lblestad.Name = "lblestad";
            lblestad.Size = new Size(67, 25);
            lblestad.TabIndex = 21;
            lblestad.Text = "Estado";
            // 
            // lblClien
            // 
            lblClien.AutoSize = true;
            lblClien.Location = new Point(113, 34);
            lblClien.Name = "lblClien";
            lblClien.Size = new Size(171, 25);
            lblClien.TabIndex = 20;
            lblClien.Text = "Codigo del Cliente:";
            // 
            // frmReservaHabitacion
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(686, 670);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(btnConfirmarReserva);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmReservaHabitacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reserva de Habitacion";
            Load += frmReservaHabitacion_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConfirmarReserva;
        private Label label1;
        private GroupBox groupBox1;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label lblEstado;
        private Label lblClienteId;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtFechaReserva;
        private TextBox txtSalida;
        private TextBox txtEntrada;
        private Label lblestad;
        private Label lblClien;
        private Label lblPrecio;
        private Label lblTipoHabitacion;
        private Label lblNumHabitacion;
        private Label lblIDHabitacion;
    }
}