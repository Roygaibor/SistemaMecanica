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
    public partial class FrmClientes : Form
    {
        ClientesServicio servicio = new ClientesServicio();
        int idCliente = 0;
        public FrmClientes()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {

        }
        private void CargarClientes()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = servicio.Todos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtTelefono.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            Cliente cliente = new Cliente();

            cliente.Nombre = txtNombre.Text;
            cliente.Telefono = txtTelefono.Text;

            if (servicio.Insertar(cliente))
            {
                MessageBox.Show("Cliente registrado correctamente");
                CargarClientes();
                Limpiar();
            }

        }
        private void Limpiar()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            idCliente = 0;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idCliente == 0)
            {
                MessageBox.Show("Seleccione un cliente para editar");
                return;
            }

            Cliente cliente = new Cliente();

            cliente.IdCliente = idCliente;
            cliente.Nombre = txtNombre.Text;
            cliente.Telefono = txtTelefono.Text;

            if (servicio.Editar(cliente))
            {
                MessageBox.Show("Cliente actualizado correctamente");
                CargarClientes();
                Limpiar();
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idCliente = Convert.ToInt32(
                    dgvClientes.Rows[e.RowIndex].Cells["IdCliente"].Value
                );

                txtNombre.Text = dgvClientes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtTelefono.Text = dgvClientes.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idCliente == 0)
            {
                MessageBox.Show("Seleccione un cliente para eliminar");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar este cliente?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    if (servicio.Eliminar(idCliente))
                    {
                        MessageBox.Show("Cliente eliminado correctamente");
                        CargarClientes();
                        Limpiar();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show(
                        "No se puede eliminar este cliente porque tiene vehículos registrados."
                    );
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
            txtNombre.Focus();
        }
    }
}
