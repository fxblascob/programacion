namespace AjpdSoftAccesoMySQLCsharp
{
    partial class formAccesoMySQL
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.btSelectSQL = new System.Windows.Forms.Button();
            this.lsTablas = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btUsarEsquema = new System.Windows.Forms.Button();
            this.btConectar = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.lsBD = new System.Windows.Forms.ComboBox();
            this.txtPuerto = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtServidor = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.dbGrid = new System.Windows.Forms.DataGridView();
            this.GroupBox2 = new System.Windows.Forms.GroupBox();
            this.opDatos = new System.Windows.Forms.RadioButton();
            this.opNoDatos = new System.Windows.Forms.RadioButton();
            this.btEjecutar = new System.Windows.Forms.Button();
            this.txtSQL = new System.Windows.Forms.TextBox();
            this.linkAjpdSoft = new System.Windows.Forms.LinkLabel();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dbGrid)).BeginInit();
            this.GroupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox7
            // 
            this.groupBox7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox7.Controls.Add(this.btSelectSQL);
            this.groupBox7.Controls.Add(this.lsTablas);
            this.groupBox7.Controls.Add(this.label4);
            this.groupBox7.Controls.Add(this.btUsarEsquema);
            this.groupBox7.Controls.Add(this.btConectar);
            this.groupBox7.Controls.Add(this.label13);
            this.groupBox7.Controls.Add(this.lsBD);
            this.groupBox7.Controls.Add(this.txtPuerto);
            this.groupBox7.Controls.Add(this.label14);
            this.groupBox7.Controls.Add(this.txtServidor);
            this.groupBox7.Controls.Add(this.label15);
            this.groupBox7.Controls.Add(this.txtContrasena);
            this.groupBox7.Controls.Add(this.label16);
            this.groupBox7.Controls.Add(this.txtUsuario);
            this.groupBox7.Controls.Add(this.label17);
            this.groupBox7.Location = new System.Drawing.Point(12, 12);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(640, 140);
            this.groupBox7.TabIndex = 0;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Datos de conexión con servidor MySQL ";
            // 
            // btSelectSQL
            // 
            this.btSelectSQL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btSelectSQL.Location = new System.Drawing.Point(489, 109);
            this.btSelectSQL.Name = "btSelectSQL";
            this.btSelectSQL.Size = new System.Drawing.Size(143, 26);
            this.btSelectSQL.TabIndex = 8;
            this.btSelectSQL.Text = "3 Select (SQL) de la tabla";
            this.btSelectSQL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSelectSQL.UseVisualStyleBackColor = true;
            this.btSelectSQL.Click += new System.EventHandler(this.btSelectSQL_Click);
            // 
            // lsTablas
            // 
            this.lsTablas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsTablas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lsTablas.Location = new System.Drawing.Point(124, 113);
            this.lsTablas.Name = "lsTablas";
            this.lsTablas.Size = new System.Drawing.Size(355, 21);
            this.lsTablas.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(77, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Tablas";
            // 
            // btUsarEsquema
            // 
            this.btUsarEsquema.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btUsarEsquema.Location = new System.Drawing.Point(489, 80);
            this.btUsarEsquema.Name = "btUsarEsquema";
            this.btUsarEsquema.Size = new System.Drawing.Size(143, 26);
            this.btUsarEsquema.TabIndex = 6;
            this.btUsarEsquema.Text = "2 Usar el esquema";
            this.btUsarEsquema.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btUsarEsquema.UseVisualStyleBackColor = true;
            this.btUsarEsquema.Click += new System.EventHandler(this.btUsarEsquema_Click);
            // 
            // btConectar
            // 
            this.btConectar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btConectar.Location = new System.Drawing.Point(489, 33);
            this.btConectar.Name = "btConectar";
            this.btConectar.Size = new System.Drawing.Size(143, 43);
            this.btConectar.TabIndex = 4;
            this.btConectar.Text = "1 Conectar con servidor";
            this.btConectar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btConectar.UseVisualStyleBackColor = true;
            this.btConectar.Click += new System.EventHandler(this.btConectar_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(8, 86);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(110, 13);
            this.label13.TabIndex = 9;
            this.label13.Text = "Usar el esquema (BD)";
            // 
            // lsBD
            // 
            this.lsBD.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsBD.FormattingEnabled = true;
            this.lsBD.Location = new System.Drawing.Point(124, 83);
            this.lsBD.Name = "lsBD";
            this.lsBD.Size = new System.Drawing.Size(355, 21);
            this.lsBD.TabIndex = 5;
            // 
            // txtPuerto
            // 
            this.txtPuerto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPuerto.Location = new System.Drawing.Point(390, 34);
            this.txtPuerto.Name = "txtPuerto";
            this.txtPuerto.Size = new System.Drawing.Size(89, 20);
            this.txtPuerto.TabIndex = 1;
            this.txtPuerto.Text = "3306";
            // 
            // label14
            // 
            this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(351, 36);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(38, 13);
            this.label14.TabIndex = 6;
            this.label14.Text = "Puerto";
            // 
            // txtServidor
            // 
            this.txtServidor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtServidor.Location = new System.Drawing.Point(124, 31);
            this.txtServidor.Name = "txtServidor";
            this.txtServidor.Size = new System.Drawing.Size(185, 20);
            this.txtServidor.TabIndex = 0;
            this.txtServidor.Text = "localhost";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(73, 33);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(46, 13);
            this.label15.TabIndex = 4;
            this.label15.Text = "Servidor";
            // 
            // txtContrasena
            // 
            this.txtContrasena.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContrasena.Location = new System.Drawing.Point(390, 56);
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.PasswordChar = '*';
            this.txtContrasena.Size = new System.Drawing.Size(89, 20);
            this.txtContrasena.TabIndex = 3;
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(326, 57);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(61, 13);
            this.label16.TabIndex = 2;
            this.label16.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUsuario.Location = new System.Drawing.Point(124, 57);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(185, 20);
            this.txtUsuario.TabIndex = 2;
            this.txtUsuario.Text = "root";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(77, 58);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(43, 13);
            this.label17.TabIndex = 0;
            this.label17.Text = "Usuario";
            // 
            // dbGrid
            // 
            this.dbGrid.AllowUserToAddRows = false;
            this.dbGrid.AllowUserToDeleteRows = false;
            this.dbGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dbGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dbGrid.Location = new System.Drawing.Point(12, 291);
            this.dbGrid.MultiSelect = false;
            this.dbGrid.Name = "dbGrid";
            this.dbGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dbGrid.Size = new System.Drawing.Size(640, 217);
            this.dbGrid.TabIndex = 3;
            // 
            // GroupBox2
            // 
            this.GroupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GroupBox2.Controls.Add(this.opDatos);
            this.GroupBox2.Controls.Add(this.opNoDatos);
            this.GroupBox2.Controls.Add(this.btEjecutar);
            this.GroupBox2.Controls.Add(this.txtSQL);
            this.GroupBox2.Location = new System.Drawing.Point(12, 162);
            this.GroupBox2.Name = "GroupBox2";
            this.GroupBox2.Size = new System.Drawing.Size(640, 122);
            this.GroupBox2.TabIndex = 4;
            this.GroupBox2.TabStop = false;
            this.GroupBox2.Text = "Consulta SQL a ejecutar ";
            // 
            // opDatos
            // 
            this.opDatos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.opDatos.AutoSize = true;
            this.opDatos.Checked = true;
            this.opDatos.Location = new System.Drawing.Point(519, 47);
            this.opDatos.Name = "opDatos";
            this.opDatos.Size = new System.Drawing.Size(100, 17);
            this.opDatos.TabIndex = 2;
            this.opDatos.TabStop = true;
            this.opDatos.Text = "Devuelve datos";
            this.opDatos.UseVisualStyleBackColor = true;
            // 
            // opNoDatos
            // 
            this.opNoDatos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.opNoDatos.AutoSize = true;
            this.opNoDatos.Location = new System.Drawing.Point(519, 20);
            this.opNoDatos.Name = "opNoDatos";
            this.opNoDatos.Size = new System.Drawing.Size(115, 17);
            this.opNoDatos.TabIndex = 1;
            this.opNoDatos.TabStop = true;
            this.opNoDatos.Text = "No devuelve datos";
            this.opNoDatos.UseVisualStyleBackColor = true;
            // 
            // btEjecutar
            // 
            this.btEjecutar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btEjecutar.Location = new System.Drawing.Point(519, 87);
            this.btEjecutar.Name = "btEjecutar";
            this.btEjecutar.Size = new System.Drawing.Size(115, 29);
            this.btEjecutar.TabIndex = 3;
            this.btEjecutar.Text = "Ejecutar";
            this.btEjecutar.UseVisualStyleBackColor = true;
            this.btEjecutar.Click += new System.EventHandler(this.btEjecutar_Click);
            // 
            // txtSQL
            // 
            this.txtSQL.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSQL.Location = new System.Drawing.Point(6, 19);
            this.txtSQL.Multiline = true;
            this.txtSQL.Name = "txtSQL";
            this.txtSQL.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSQL.Size = new System.Drawing.Size(502, 97);
            this.txtSQL.TabIndex = 0;
            // 
            // linkAjpdSoft
            // 
            this.linkAjpdSoft.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.linkAjpdSoft.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkAjpdSoft.Location = new System.Drawing.Point(12, 514);
            this.linkAjpdSoft.Name = "linkAjpdSoft";
            this.linkAjpdSoft.Size = new System.Drawing.Size(640, 14);
            this.linkAjpdSoft.TabIndex = 12;
            this.linkAjpdSoft.TabStop = true;
            this.linkAjpdSoft.Text = "Más aplicaciones gratuitas y nuevas versiones en www.ajpdsoft.com";
            this.linkAjpdSoft.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.linkAjpdSoft.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkAjpdSoft_LinkClicked);
            // 
            // formAccesoMySQL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 537);
            this.Controls.Add(this.linkAjpdSoft);
            this.Controls.Add(this.GroupBox2);
            this.Controls.Add(this.dbGrid);
            this.Controls.Add(this.groupBox7);
            this.Name = "formAccesoMySQL";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AjpdSoft Acceso MySQL con ADO.NET en C#";
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dbGrid)).EndInit();
            this.GroupBox2.ResumeLayout(false);
            this.GroupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox groupBox7;
        internal System.Windows.Forms.Button btUsarEsquema;
        internal System.Windows.Forms.Button btConectar;
        internal System.Windows.Forms.Label label13;
        internal System.Windows.Forms.ComboBox lsBD;
        internal System.Windows.Forms.TextBox txtPuerto;
        internal System.Windows.Forms.Label label14;
        internal System.Windows.Forms.TextBox txtServidor;
        internal System.Windows.Forms.Label label15;
        internal System.Windows.Forms.TextBox txtContrasena;
        internal System.Windows.Forms.Label label16;
        internal System.Windows.Forms.TextBox txtUsuario;
        internal System.Windows.Forms.Label label17;
        internal System.Windows.Forms.DataGridView dbGrid;
        internal System.Windows.Forms.GroupBox GroupBox2;
        internal System.Windows.Forms.RadioButton opDatos;
        internal System.Windows.Forms.RadioButton opNoDatos;
        internal System.Windows.Forms.Button btEjecutar;
        internal System.Windows.Forms.TextBox txtSQL;
        internal System.Windows.Forms.Button btSelectSQL;
        private System.Windows.Forms.ComboBox lsTablas;
        private System.Windows.Forms.Label label4;
        internal System.Windows.Forms.LinkLabel linkAjpdSoft;
    }
}

