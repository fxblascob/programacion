namespace contactos
{
    partial class FrmContactos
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
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            txtTelefono = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnDel = new Button();
            btnAdd = new Button();
            lstContactos = new ListBox();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(204, 68);
            txtNombre.Margin = new Padding(2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(271, 31);
            txtNombre.TabIndex = 0;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(204, 126);
            txtEdad.Margin = new Padding(2);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(271, 31);
            txtEdad.TabIndex = 1;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(204, 177);
            txtTelefono.Margin = new Padding(2);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(271, 31);
            txtTelefono.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(139, 128);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(48, 25);
            label3.TabIndex = 8;
            label3.Text = "Age:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 183);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(136, 25);
            label2.TabIndex = 7;
            label2.Text = "Phone Number:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(122, 70);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 6;
            label1.Text = "Name:";
            // 
            // btnDel
            // 
            btnDel.Location = new Point(476, 353);
            btnDel.Margin = new Padding(2);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(208, 43);
            btnDel.TabIndex = 5;
            btnDel.Text = "Del";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(480, 283);
            btnAdd.Margin = new Padding(2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(206, 41);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lstContactos
            // 
            lstContactos.FormattingEnabled = true;
            lstContactos.ItemHeight = 25;
            lstContactos.Location = new Point(90, 288);
            lstContactos.Margin = new Padding(2);
            lstContactos.Name = "lstContactos";
            lstContactos.Size = new Size(327, 154);
            lstContactos.TabIndex = 3;
            // 
            // FrmContactos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 502);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDel);
            Controls.Add(btnAdd);
            Controls.Add(lstContactos);
            Controls.Add(txtTelefono);
            Controls.Add(txtEdad);
            Controls.Add(txtNombre);
            Margin = new Padding(2);
            Name = "FrmContactos";
            Text = "Contactos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtEdad;
        private TextBox txtTelefono;
        private Button btnAdd;
        private Button btnDel;
        private Label label1;
        private Label label2;
        private Label label3;
        private ListBox lstContactos;
    }
}