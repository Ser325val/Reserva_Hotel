namespace ReservaHotel.Presentacion.Vista
{
    partial class RegistroUsuario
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
            label1 = new Label();
            btnRegistrarUsuario = new Button();
            groupBox1 = new GroupBox();
            txtContrasenaRU = new TextBox();
            txtUsuarioRU = new TextBox();
            txtNombreRU = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            label1.Location = new Point(101, 27);
            label1.Name = "label1";
            label1.Size = new Size(304, 35);
            label1.TabIndex = 0;
            label1.Text = "Ingrese su nuevo Usuario";
            // 
            // btnRegistrarUsuario
            // 
            btnRegistrarUsuario.AutoSize = true;
            btnRegistrarUsuario.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnRegistrarUsuario.Location = new Point(130, 336);
            btnRegistrarUsuario.Name = "btnRegistrarUsuario";
            btnRegistrarUsuario.Size = new Size(211, 42);
            btnRegistrarUsuario.TabIndex = 7;
            btnRegistrarUsuario.Text = "Registrar Usuario";
            btnRegistrarUsuario.UseVisualStyleBackColor = true;
            btnRegistrarUsuario.Click += btnRegistrarUsuario_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtContrasenaRU);
            groupBox1.Controls.Add(txtUsuarioRU);
            groupBox1.Controls.Add(txtNombreRU);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(40, 79);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(429, 239);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registro";
            // 
            // txtContrasenaRU
            // 
            txtContrasenaRU.Location = new Point(222, 184);
            txtContrasenaRU.Name = "txtContrasenaRU";
            txtContrasenaRU.Size = new Size(125, 31);
            txtContrasenaRU.TabIndex = 12;
            // 
            // txtUsuarioRU
            // 
            txtUsuarioRU.Location = new Point(222, 115);
            txtUsuarioRU.Name = "txtUsuarioRU";
            txtUsuarioRU.Size = new Size(125, 31);
            txtUsuarioRU.TabIndex = 11;
            // 
            // txtNombreRU
            // 
            txtNombreRU.Location = new Point(222, 46);
            txtNombreRU.Name = "txtNombreRU";
            txtNombreRU.Size = new Size(125, 31);
            txtNombreRU.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(90, 184);
            label4.Name = "label4";
            label4.Size = new Size(106, 25);
            label4.TabIndex = 9;
            label4.Text = "Contraseña";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(90, 114);
            label3.Name = "label3";
            label3.Size = new Size(76, 25);
            label3.TabIndex = 8;
            label3.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(90, 44);
            label2.Name = "label2";
            label2.Size = new Size(81, 25);
            label2.TabIndex = 7;
            label2.Text = "Nombre";
            // 
            // RegistroUsuario
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(506, 431);
            Controls.Add(groupBox1);
            Controls.Add(btnRegistrarUsuario);
            Controls.Add(label1);
            Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegistroUsuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro del Usuario";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnRegistrarUsuario;
        private GroupBox groupBox1;
        private TextBox txtContrasenaRU;
        private TextBox txtUsuarioRU;
        private TextBox txtNombreRU;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}