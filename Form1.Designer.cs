namespace SistemaMecanica
{
    partial class Form1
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
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnClientes = new Button();
            btnVehiculos = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(106, 27);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(178, 26);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema Mecanica";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(38, 73);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(323, 26);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Panel principal de admnistracion";
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(38, 118);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(323, 104);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Gestionar Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnVehiculos
            // 
            btnVehiculos.Location = new Point(38, 228);
            btnVehiculos.Name = "btnVehiculos";
            btnVehiculos.Size = new Size(323, 104);
            btnVehiculos.TabIndex = 3;
            btnVehiculos.Text = "Gestionar Vehiculos";
            btnVehiculos.UseVisualStyleBackColor = true;
            btnVehiculos.Click += btnVehiculos_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 379);
            Controls.Add(btnVehiculos);
            Controls.Add(btnClientes);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Font = new Font("Trebuchet MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnClientes;
        private Button btnVehiculos;
    }
}
