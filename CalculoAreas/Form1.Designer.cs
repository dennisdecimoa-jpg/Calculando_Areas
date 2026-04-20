namespace CalculoAreas
{
    partial class frmfiguras
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btncalcular = new Button();
            btnsalir = new Button();
            cmbfigura = new ComboBox();
            txtaltura = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtbase = new TextBox();
            txtresultado = new TextBox();
            SuspendLayout();
            // 
            // btncalcular
            // 
            btncalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btncalcular.Location = new Point(237, 223);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(100, 33);
            btncalcular.TabIndex = 0;
            btncalcular.Text = "Calcular";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // btnsalir
            // 
            btnsalir.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnsalir.Location = new Point(365, 223);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(100, 33);
            btnsalir.TabIndex = 1;
            btnsalir.Text = "Salir";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += btnsalir_Click;
            // 
            // cmbfigura
            // 
            cmbfigura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbfigura.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            cmbfigura.FormattingEnabled = true;
            cmbfigura.Location = new Point(268, 107);
            cmbfigura.Name = "cmbfigura";
            cmbfigura.Size = new Size(190, 33);
            cmbfigura.TabIndex = 2;
            // 
            // txtaltura
            // 
            txtaltura.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtaltura.Location = new Point(268, 12);
            txtaltura.Name = "txtaltura";
            txtaltura.Size = new Size(190, 33);
            txtaltura.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label1.Location = new Point(185, 15);
            label1.Name = "label1";
            label1.Size = new Size(67, 25);
            label1.TabIndex = 4;
            label1.Text = "Altura";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label2.Location = new Point(185, 110);
            label2.Name = "label2";
            label2.Size = new Size(69, 25);
            label2.TabIndex = 5;
            label2.Text = "Figura";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label3.Location = new Point(185, 65);
            label3.Name = "label3";
            label3.Size = new Size(52, 25);
            label3.TabIndex = 6;
            label3.Text = "Base";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label4.Location = new Point(157, 160);
            label4.Name = "label4";
            label4.Size = new Size(105, 25);
            label4.TabIndex = 7;
            label4.Text = "Resultado:";
            // 
            // txtbase
            // 
            txtbase.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtbase.Location = new Point(268, 62);
            txtbase.Name = "txtbase";
            txtbase.Size = new Size(190, 33);
            txtbase.TabIndex = 8;
            // 
            // txtresultado
            // 
            txtresultado.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtresultado.Location = new Point(268, 152);
            txtresultado.Name = "txtresultado";
            txtresultado.Size = new Size(190, 33);
            txtresultado.TabIndex = 9;
            // 
            // frmfiguras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(566, 345);
            Controls.Add(txtresultado);
            Controls.Add(txtbase);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtaltura);
            Controls.Add(cmbfigura);
            Controls.Add(btnsalir);
            Controls.Add(btncalcular);
            Name = "frmfiguras";
            Text = "Calculo de figuras";
            Load += frmfiguras_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btncalcular;
        private Button btnsalir;
        private ComboBox cmbfigura;
        private TextBox txtaltura;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtbase;
        private TextBox txtresultado;
    }
}
