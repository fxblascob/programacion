namespace calculadora
{
    public partial class frmCalculadora : Form
    {
        public frmCalculadora()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            float op1, op2;
            if (!Single.TryParse(this.txtNum1.Text, out op1))
            {
                MessageBox.Show("Operador uno incorrecto");
                return;
            }
            if (!Single.TryParse(this.txtNum2.Text, out op2))
            {
                MessageBox.Show("Operador dos incorrecto");
                return;
            }
            string operacion = (string)this.cmbOperacion.SelectedItem;

            switch (operacion)
            {
                case "+":
                    this.lblResultado.Text = (op1 + op2).ToString();
                    break;
                case "-":
                    this.lblResultado.Text = (op1 - op2).ToString();
                    break;
                case "*":
                    this.lblResultado.Text = (op1 * op2).ToString();
                    break;
                case "/":
                    if (op2 != 0)
                        this.lblResultado.Text = (op1 / op2).ToString();
                    else
                        MessageBox.Show("El denominador de una división no puede ser cero");
                    break;
                default:
                    MessageBox.Show("Selecciona un operador");
                    break;
            }
        }

  
    }
}