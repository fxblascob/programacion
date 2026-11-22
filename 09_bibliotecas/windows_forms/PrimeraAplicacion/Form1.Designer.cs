namespace PrimeraAplicacion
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
            btn_enviar = new Button();
            lbl_nombre = new Label();
            txt_nombre = new TextBox();
            lbl_apelidos = new Label();
            txt_apellidos = new TextBox();
            gbx_datosPersonales = new GroupBox();
            lbl_resultado = new Label();
            gbx_datosPersonales.SuspendLayout();
            SuspendLayout();
            // 
            // btn_enviar
            // 
            btn_enviar.Location = new Point(6, 159);
            btn_enviar.Name = "btn_enviar";
            btn_enviar.Size = new Size(104, 23);
            btn_enviar.TabIndex = 0;
            btn_enviar.Text = "Enviar datos";
            btn_enviar.UseVisualStyleBackColor = true;
            btn_enviar.Click += btn_enviar_Click;
            // 
            // lbl_nombre
            // 
            lbl_nombre.AutoSize = true;
            lbl_nombre.Location = new Point(6, 26);
            lbl_nombre.Name = "lbl_nombre";
            lbl_nombre.Size = new Size(54, 15);
            lbl_nombre.TabIndex = 1;
            lbl_nombre.Text = "Nombre:";
            // 
            // txt_nombre
            // 
            txt_nombre.Location = new Point(72, 26);
            txt_nombre.Name = "txt_nombre";
            txt_nombre.Size = new Size(152, 23);
            txt_nombre.TabIndex = 2;
            // 
            // lbl_apelidos
            // 
            lbl_apelidos.AutoSize = true;
            lbl_apelidos.Location = new Point(6, 72);
            lbl_apelidos.Name = "lbl_apelidos";
            lbl_apelidos.Size = new Size(59, 15);
            lbl_apelidos.TabIndex = 3;
            lbl_apelidos.Text = "Apellidos:";
            // 
            // txt_apellidos
            // 
            txt_apellidos.Location = new Point(72, 72);
            txt_apellidos.Name = "txt_apellidos";
            txt_apellidos.Size = new Size(152, 23);
            txt_apellidos.TabIndex = 4;
            // 
            // gbx_datosPersonales
            // 
            gbx_datosPersonales.Controls.Add(lbl_resultado);
            gbx_datosPersonales.Controls.Add(btn_enviar);
            gbx_datosPersonales.Controls.Add(txt_apellidos);
            gbx_datosPersonales.Controls.Add(lbl_nombre);
            gbx_datosPersonales.Controls.Add(txt_nombre);
            gbx_datosPersonales.Controls.Add(lbl_apelidos);
            gbx_datosPersonales.Location = new Point(0, 0);
            gbx_datosPersonales.Name = "gbx_datosPersonales";
            gbx_datosPersonales.Size = new Size(862, 188);
            gbx_datosPersonales.TabIndex = 5;
            gbx_datosPersonales.TabStop = false;
            gbx_datosPersonales.Text = "Datos personales";
            // 
            // lbl_resultado
            // 
            lbl_resultado.AutoSize = true;
            lbl_resultado.BackColor = SystemColors.ControlDarkDark;
            lbl_resultado.ForeColor = Color.Crimson;
            lbl_resultado.Location = new Point(452, 80);
            lbl_resultado.Name = "lbl_resultado";
            lbl_resultado.Size = new Size(0, 15);
            lbl_resultado.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(862, 468);
            Controls.Add(gbx_datosPersonales);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Primera ventana";
            gbx_datosPersonales.ResumeLayout(false);
            gbx_datosPersonales.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_enviar;
        private Label lbl_nombre;
        private TextBox txt_nombre;
        private Label lbl_apelidos;
        private TextBox txt_apellidos;
        private GroupBox gbx_datosPersonales;
        private Label lbl_resultado;
    }
}
