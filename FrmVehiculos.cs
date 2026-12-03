using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SistemaMecanica.Datos;
using SistemaMecanica.Negocio;

namespace SistemaMecanica
{
    public partial class FrmVehiculos : Form
    {
        VehiculosServicio servicio = new VehiculosServicio();
        ClientesServicio servicioClientes = new ClientesServicio();
        int idVehiculo = 0;

        public FrmVehiculos()
        {
            InitializeComponent();
            CargarClientes();
            CargarVehiculos();
        }

        private void FrmVehiculos_Load(object sender, EventArgs e)
        {

        }
        private void CargarClientes()
        {
            cmbClientes.DataSource = servicioClientes.Todos();
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "IdCliente";
        }
        private void CargarVehiculos()
        {
            dgvVehiculos.DataSource = null;
            dgvVehiculos.DataSource = servicio.Todos();

            dgvVehiculos.Columns["IdClienteNavigation"].Visible = false;
        }

        private void Limpiar()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtPlaca.Clear();

            idVehiculo = 0;

            if (cmbClientes.Items.Count > 0)
                cmbClientes.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtMarca.Text == "" || txtModelo.Text == "" ||
        txtPlaca.Text == "" || cmbClientes.SelectedValue == null)
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            Vehiculo vehiculo = new Vehiculo();

            vehiculo.Marca = txtMarca.Text;
            vehiculo.Modelo = txtModelo.Text;
            vehiculo.Placa = txtPlaca.Text;
            vehiculo.IdCliente = Convert.ToInt32(cmbClientes.SelectedValue);

            if (servicio.Insertar(vehiculo))
            {
                MessageBox.Show("Vehículo registrado correctamente");
                CargarVehiculos();
                Limpiar();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idVehiculo == 0)
            {
                MessageBox.Show("Seleccione un vehículo para editar");
                return;
            }

            if (txtMarca.Text == "" || txtModelo.Text == "" ||
                txtPlaca.Text == "" || cmbClientes.SelectedValue == null)
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            Vehiculo vehiculo = new Vehiculo();

            vehiculo.IdVehiculo = idVehiculo;
            vehiculo.Marca = txtMarca.Text;
            vehiculo.Modelo = txtModelo.Text;
            vehiculo.Placa = txtPlaca.Text;
            vehiculo.IdCliente = Convert.ToInt32(cmbClientes.SelectedValue);

            if (servicio.Editar(vehiculo))
            {
                MessageBox.Show("Vehículo actualizado correctamente");
                CargarVehiculos();
                Limpiar();
            }
        }

        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idVehiculo = Convert.ToInt32(
                    dgvVehiculos.Rows[e.RowIndex].Cells["IdVehiculo"].Value
                );

                txtMarca.Text = dgvVehiculos.Rows[e.RowIndex].Cells["Marca"].Value.ToString();
                txtModelo.Text = dgvVehiculos.Rows[e.RowIndex].Cells["Modelo"].Value.ToString();
                txtPlaca.Text = dgvVehiculos.Rows[e.RowIndex].Cells["Placa"].Value.ToString();

                cmbClientes.SelectedValue = Convert.ToInt32(
                    dgvVehiculos.Rows[e.RowIndex].Cells["IdCliente"].Value
                );
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idVehiculo == 0)
            {
                MessageBox.Show("Seleccione un vehículo para eliminar");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar este vehículo?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                if (servicio.Eliminar(idVehiculo))
                {
                    MessageBox.Show("Vehículo eliminado correctamente");
                    CargarVehiculos();
                    Limpiar();
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
            txtMarca.Focus();
        }
    }
}
