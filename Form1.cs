namespace SistemaMecanica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FrmClientes formulario = new FrmClientes();
            formulario.ShowDialog();
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            FrmVehiculos formulario = new FrmVehiculos();
            formulario.ShowDialog();
        }
    }
}
