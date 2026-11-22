namespace calculadora
{
    partial class frmCalculadora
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
            txtNum2 = new TextBox();
            txtNum1 = new TextBox();
            cmbOperacion = new ComboBox();
            btnCalcular = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // txtNum2
            // 
            txtNum2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtNum2.Location = new Point(358, 114);
            txtNum2.Margin = new Padding(2, 1, 2, 1);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(110, 23);
            txtNum2.TabIndex = 0;
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(105, 114);
            txtNum1.Margin = new Padding(2, 1, 2, 1);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(110, 23);
            txtNum1.TabIndex = 1;
            // 
            // cmbOperacion
            // 
            cmbOperacion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbOperacion.FormattingEnabled = true;
            cmbOperacion.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cmbOperacion.Location = new Point(213, 159);
            cmbOperacion.Margin = new Padding(2, 1, 2, 1);
            cmbOperacion.Name = "cmbOperacion";
            cmbOperacion.Size = new Size(132, 23);
            cmbOperacion.TabIndex = 2;
            // 
            // btnCalcular
            // 
            btnCalcular.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnCalcular.Location = new Point(232, 214);
            btnCalcular.Margin = new Padding(2, 1, 2, 1);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(81, 22);
            btnCalcular.TabIndex = 3;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblResultado
            // 
            lblResultado.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(239, 266);
            lblResultado.Margin = new Padding(2, 0, 2, 0);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(59, 15);
            lblResultado.TabIndex = 4;
            lblResultado.Text = "Resultado";
            // 
            // frmCalculadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(612, 337);
            Controls.Add(lblResultado);
            Controls.Add(btnCalcular);
            Controls.Add(cmbOperacion);
            Controls.Add(txtNum1);
            Controls.Add(txtNum2);
            Margin = new Padding(2, 1, 2, 1);
            Name = "frmCalculadora";
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNum2;
        private TextBox txtNum1;
        private ComboBox cmbOperacion;
        private Button btnCalcular;
        private Label lblResultado;
    }
}