namespace ReservaHotel.Presentacion.Vista
{
    partial class frmPago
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
            txtCodigoReserva = new TextBox();
            txtMonto = new TextBox();
            btnRealizarPago = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            rdbTarjeta = new RadioButton();
            groupBox1 = new GroupBox();
            rdbTransferencia = new RadioButton();
            rdbBilletera = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtCodigoReserva
            // 
            txtCodigoReserva.Location = new Point(366, 75);
            txtCodigoReserva.Name = "txtCodigoReserva";
            txtCodigoReserva.Size = new Size(125, 31);
            txtCodigoReserva.TabIndex = 0;
            txtCodigoReserva.TextChanged += txtCodigoReserva_TextChanged_1;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(232, 127);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(125, 31);
            txtMonto.TabIndex = 1;
            txtMonto.TextChanged += txtMonto_TextChanged;
            // 
            // btnRealizarPago
            // 
            btnRealizarPago.AutoSize = true;
            btnRealizarPago.Location = new Point(187, 375);
            btnRealizarPago.Name = "btnRealizarPago";
            btnRealizarPago.Size = new Size(138, 35);
            btnRealizarPago.TabIndex = 2;
            btnRealizarPago.Text = "Realizar Pago";
            btnRealizarPago.UseVisualStyleBackColor = true;
            btnRealizarPago.Click += btnRealizarPago_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 127);
            label1.Name = "label1";
            label1.Size = new Size(144, 25);
            label1.TabIndex = 3;
            label1.Text = "Monto a pagar:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label2.Location = new Point(232, 9);
            label2.Name = "label2";
            label2.Size = new Size(72, 35);
            label2.TabIndex = 4;
            label2.Text = "Pago";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(63, 75);
            label3.Name = "label3";
            label3.Size = new Size(281, 25);
            label3.TabIndex = 5;
            label3.Text = "Ingrese el codigo de su reserva:";
            // 
            // rdbTarjeta
            // 
            rdbTarjeta.AutoSize = true;
            rdbTarjeta.Location = new Point(22, 47);
            rdbTarjeta.Name = "rdbTarjeta";
            rdbTarjeta.Size = new Size(267, 29);
            rdbTarjeta.TabIndex = 6;
            rdbTarjeta.TabStop = true;
            rdbTarjeta.Text = "Tarjeta de Credito o Debito ";
            rdbTarjeta.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbTransferencia);
            groupBox1.Controls.Add(rdbTarjeta);
            groupBox1.Controls.Add(rdbBilletera);
            groupBox1.Location = new Point(114, 181);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(327, 177);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Elija el metodo de pago";
            // 
            // rdbTransferencia
            // 
            rdbTransferencia.AutoSize = true;
            rdbTransferencia.Location = new Point(22, 121);
            rdbTransferencia.Name = "rdbTransferencia";
            rdbTransferencia.Size = new Size(227, 29);
            rdbTransferencia.TabIndex = 9;
            rdbTransferencia.TabStop = true;
            rdbTransferencia.Text = "Transferencia Bancaria";
            rdbTransferencia.UseVisualStyleBackColor = true;
            // 
            // rdbBilletera
            // 
            rdbBilletera.AutoSize = true;
            rdbBilletera.Location = new Point(22, 84);
            rdbBilletera.Name = "rdbBilletera";
            rdbBilletera.Size = new Size(189, 29);
            rdbBilletera.TabIndex = 8;
            rdbBilletera.TabStop = true;
            rdbBilletera.Text = "Billeteras digitales";
            rdbBilletera.UseVisualStyleBackColor = true;
            // 
            // frmPago
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(537, 481);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRealizarPago);
            Controls.Add(txtMonto);
            Controls.Add(txtCodigoReserva);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmPago";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pago";
            Load += frmPago_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCodigoReserva;
        private TextBox txtMonto;
        private Button btnRealizarPago;
        private Label label1;
        private Label label2;
        private Label label3;
        private RadioButton rdbTarjeta;
        private GroupBox groupBox1;
        private RadioButton rdbTransferencia;
        private RadioButton rdbBilletera;
    }
}