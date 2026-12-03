namespace SistemaMecanica
{
    partial class FrmVehiculos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblMarca = new Label();
            lblModelo = new Label();
            lblPlaca = new Label();
            lblCliente = new Label();
            txtMarca = new TextBox();
            txtModelo = new TextBox();
            txtPlaca = new TextBox();
            cmbClientes = new ComboBox();
            dgvVehiculos = new DataGridView();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnNuevo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(152, 22);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(284, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestionador de Vehículos";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(45, 61);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(83, 28);
            lblMarca.TabIndex = 1;
            lblMarca.Text = "Marca:";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(45, 124);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(96, 28);
            lblModelo.TabIndex = 2;
            lblModelo.Text = "Modelo:";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Location = new Point(313, 60);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(77, 28);
            lblPlaca.TabIndex = 3;
            lblPlaca.Text = "Placa:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(313, 124);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(97, 28);
            lblCliente.TabIndex = 4;
            lblCliente.Text = "Cliente:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(45, 88);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(243, 33);
            txtMarca.TabIndex = 5;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(45, 150);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(243, 33);
            txtModelo.TabIndex = 6;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(313, 88);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(243, 33);
            txtPlaca.TabIndex = 7;
            // 
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(313, 150);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(243, 35);
            cmbClientes.TabIndex = 8;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.Location = new Point(45, 208);
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.RowHeadersWidth = 51;
            dgvVehiculos.Size = new Size(511, 233);
            dgvVehiculos.TabIndex = 9;
            dgvVehiculos.CellClick += dgvVehiculos_CellClick;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(45, 454);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(236, 53);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(320, 454);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(236, 53);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(45, 509);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(236, 53);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(320, 509);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(236, 53);
            btnNuevo.TabIndex = 13;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // FrmVehiculos
            // 
            AutoScaleDimensions = new SizeF(13F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(609, 586);
            Controls.Add(btnNuevo);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvVehiculos);
            Controls.Add(cmbClientes);
            Controls.Add(txtPlaca);
            Controls.Add(txtModelo);
            Controls.Add(txtMarca);
            Controls.Add(lblCliente);
            Controls.Add(lblPlaca);
            Controls.Add(lblModelo);
            Controls.Add(lblMarca);
            Controls.Add(lblTitulo);
            Font = new Font("Trebuchet MS", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FrmVehiculos";
            Text = "FrmVehiculos";
            Load += FrmVehiculos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblMarca;
        private Label lblModelo;
        private Label lblPlaca;
        private Label lblCliente;
        private TextBox txtMarca;
        private TextBox txtModelo;
        private TextBox txtPlaca;
        private ComboBox cmbClientes;
        private DataGridView dgvVehiculos;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnNuevo;
    }
}