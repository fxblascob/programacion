namespace PrimeraAplicacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_enviar_Click(object sender, EventArgs e)
        {
            lbl_resultado.Text = txt_nombre.Text + " " + txt_apellidos.Text;
        }
    }
}
