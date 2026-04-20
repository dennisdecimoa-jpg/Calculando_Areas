namespace CalculoAreas
{
    public partial class frmfiguras : Form
    {
        public frmfiguras()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void frmfiguras_Load(object sender, EventArgs e)
        {
            cmbfigura.Items.Add("Cuadrado");
            cmbfigura.Items.Add("Triangulo");
            cmbfigura.Items.Add("Rectangulo");
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double altura = Convert.ToDouble(txtaltura.Text);
            double Base = Convert.ToDouble(txtbase.Text);
            double resultado = (Base * altura);
            double result = (Base * altura) / 2;

            if (cmbfigura.Text == "Cuadrado")
            {
                txtresultado.Text = Convert.ToString(resultado);
            }

            else if (cmbfigura.Text == "Rectangulo")
            {
                txtresultado.Text = Convert.ToString(resultado);
            }

            else
            {
                txtresultado.Text = Convert.ToString(result);
            }

        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
                "¿Seguro que quieres salir?", "Confirmacion", MessageBoxButtons.YesNo);
            if (salir == DialogResult.Yes)
                this.Close();
        }
    }
}
