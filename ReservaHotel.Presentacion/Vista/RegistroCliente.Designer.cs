namespace ReservaHotel.Presentacion.Vista
{
    partial class RegistroCliente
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
            btnRegistroCliente = new Button();
            btnVolver = new Button();
            label6 = new Label();
            groupBox1 = new GroupBox();
            txtEmail = new TextBox();
            txtNumtelf = new TextBox();
            txtDni = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnRegistroCliente
            // 
            btnRegistroCliente.Location = new Point(246, 371);
            btnRegistroCliente.Margin = new Padding(4);
            btnRegistroCliente.Name = "btnRegistroCliente";
            btnRegistroCliente.Size = new Size(136, 41);
            btnRegistroCliente.TabIndex = 5;
            btnRegistroCliente.Text = "Registrar";
            btnRegistroCliente.UseVisualStyleBackColor = true;
            btnRegistroCliente.Click += button1_Click;
            // 
            // btnVolver
            // 
            btnVolver.AutoSize = true;
            btnVolver.Location = new Point(30, 10);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 35);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label6.Location = new Point(226, 10);
            label6.Name = "label6";
            label6.Size = new Size(224, 35);
            label6.TabIndex = 12;
            label6.Text = "Registre sus Datos";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtNumtelf);
            groupBox1.Controls.Add(txtDni);
            groupBox1.Controls.Add(txtApellido);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(47, 65);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(613, 278);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Informacion del Usuario";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(223, 226);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(371, 31);
            txtEmail.TabIndex = 20;
            // 
            // txtNumtelf
            // 
            txtNumtelf.Location = new Point(223, 178);
            txtNumtelf.MaxLength = 9;
            txtNumtelf.Name = "txtNumtelf";
            txtNumtelf.Size = new Size(157, 31);
            txtNumtelf.TabIndex = 19;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(223, 130);
            txtDni.MaxLength = 8;
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(153, 31);
            txtDni.TabIndex = 18;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(223, 86);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(245, 31);
            txtApellido.TabIndex = 17;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(223, 41);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(245, 31);
            txtNombre.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 226);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(56, 25);
            label5.TabIndex = 15;
            label5.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 178);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(184, 25);
            label4.TabIndex = 14;
            label4.Text = "Numero de Telefono";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 130);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(41, 25);
            label3.TabIndex = 13;
            label3.Text = "Dni";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 86);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(82, 25);
            label2.TabIndex = 12;
            label2.Text = "Apellido";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 41);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(81, 25);
            label1.TabIndex = 11;
            label1.Text = "Nombre";
            // 
            // RegistroCliente
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(686, 453);
            ControlBox = false;
            Controls.Add(groupBox1);
            Controls.Add(label6);
            Controls.Add(btnVolver);
            Controls.Add(btnRegistroCliente);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegistroCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro del Cliente";
            Load += RegistroCliente_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnRegistroCliente;
        private Button btnVolver;
        private Label label6;
        private GroupBox groupBox1;
        private TextBox txtEmail;
        private TextBox txtNumtelf;
        private TextBox txtDni;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}