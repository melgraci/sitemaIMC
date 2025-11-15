namespace helloWindowsForms
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtPeso = new TextBox();
            txtAltura = new TextBox();
            btnCalcular = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DeepPink;
            label1.Location = new Point(237, 37);
            label1.Name = "label1";
            label1.Size = new Size(166, 39);
            label1.TabIndex = 0;
            label1.Text = "SISTEMA IMC";
            // 
            // label2
            // 
            label2.FlatStyle = FlatStyle.System;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DeepPink;
            label2.Location = new Point(165, 110);
            label2.Name = "label2";
            label2.Size = new Size(166, 39);
            label2.TabIndex = 1;
            label2.Text = "PESO:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DeepPink;
            label3.Location = new Point(154, 168);
            label3.Name = "label3";
            label3.Size = new Size(166, 39);
            label3.TabIndex = 2;
            label3.Text = "ALTURA:";
            label3.Click += label3_Click;
            // 
            // txtPeso
            // 
            txtPeso.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPeso.Location = new Point(283, 107);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(169, 39);
            txtPeso.TabIndex = 3;
            txtPeso.TextChanged += textBox1_TextChanged;
            // 
            // txtAltura
            // 
            txtAltura.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAltura.Location = new Point(283, 165);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(169, 39);
            txtAltura.TabIndex = 4;
            txtAltura.TextChanged += textBox2_TextChanged;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = SystemColors.ControlLightLight;
            btnCalcular.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalcular.ForeColor = Color.HotPink;
            btnCalcular.Location = new Point(246, 226);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(169, 42);
            btnCalcular.TabIndex = 5;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.FlatStyle = FlatStyle.System;
            lblResultado.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.ForeColor = Color.DeepPink;
            lblResultado.Location = new Point(154, 281);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(134, 32);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "Resultado:";
            lblResultado.Click += label4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultado);
            Controls.Add(btnCalcular);
            Controls.Add(txtAltura);
            Controls.Add(txtPeso);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtPeso;
        private TextBox txtAltura;
        private Button btnCalcular;
        private Label lblResultado;
    }
}
