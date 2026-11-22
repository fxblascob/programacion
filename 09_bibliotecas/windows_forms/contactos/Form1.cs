namespace contactos
{
    public partial class FrmContactos : Form
    {
        List<Contacto> contactos = new List<Contacto>();
        string fichero = "../../../contactos.txt";
        public FrmContactos()
        {
            InitializeComponent();
            this.contactos = Fichero.Cargar(fichero);
            this.lstContactos.DataSource = contactos;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtEdad.Text.Length > 0 && txtNombre.Text.Length > 0 && txtTelefono.Text.Length > 0)
            {
                this.contactos.Add(new(this.txtNombre.Text, Int32.Parse(this.txtEdad.Text), this.txtTelefono.Text));
                this.lstContactos.DataSource = null;
                this.lstContactos.DataSource = this.contactos;
                Fichero.Guardar(fichero, this.contactos);
            }
            else MessageBox.Show("Introduce todos los datos");
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (this.lstContactos.SelectedIndex >= 0)
            {
                this.contactos.RemoveAt(this.lstContactos.SelectedIndex);
                this.lstContactos.DataSource = null;
                this.lstContactos.DataSource = this.contactos;
                Fichero.Guardar(fichero, this.contactos);
            }
        }
    }
}