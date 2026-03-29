using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmClientes
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNombre;
        private TextBox txtDocumento;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        private Button btnAceptar;
        private Button btnCancelar;
        private Label lblNombre;
        private Label lblDocumento;
        private Label lblDireccion;
        private Label lblTelefono;
        private Label lblEmail;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNombre = new TextBox();
            this.txtDocumento = new TextBox();
            this.txtDireccion = new TextBox();
            this.txtTelefono = new TextBox();
            this.txtEmail = new TextBox();
            this.btnAceptar = new Button();
            this.btnCancelar = new Button();
            this.lblNombre = new Label();
            this.lblDocumento = new Label();
            this.lblDireccion = new Label();
            this.lblTelefono = new Label();
            this.lblEmail = new Label();

            this.SuspendLayout();

            // Labels
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Top = 20; this.lblNombre.Left = 20; this.lblNombre.AutoSize = true;

            this.lblDocumento.Text = "Documento:";
            this.lblDocumento.Top = 60; this.lblDocumento.Left = 20; this.lblDocumento.AutoSize = true;

            this.lblDireccion.Text = "Dirección:";
            this.lblDireccion.Top = 100; this.lblDireccion.Left = 20; this.lblDireccion.AutoSize = true;

            this.lblTelefono.Text = "Teléfono:";
            this.lblTelefono.Top = 140; this.lblTelefono.Left = 20; this.lblTelefono.AutoSize = true;

            this.lblEmail.Text = "Email:";
            this.lblEmail.Top = 180; this.lblEmail.Left = 20; this.lblEmail.AutoSize = true;

            // TextBoxes
            this.txtNombre.Top = 20; this.txtNombre.Left = 150; this.txtNombre.Width = 200;
            this.txtDocumento.Top = 60; this.txtDocumento.Left = 150; this.txtDocumento.Width = 200;
            this.txtDireccion.Top = 100; this.txtDireccion.Left = 150; this.txtDireccion.Width = 200;
            this.txtTelefono.Top = 140; this.txtTelefono.Left = 150; this.txtTelefono.Width = 200;
            this.txtEmail.Top = 180; this.txtEmail.Left = 150; this.txtEmail.Width = 200;

            // Buttons
            this.btnAceptar.Top = 230; this.btnAceptar.Left = 150; this.btnAceptar.Text = "Aceptar"; this.btnAceptar.Click += btnAceptar_Click;
            this.btnCancelar.Top = 230; this.btnCancelar.Left = 250; this.btnCancelar.Text = "Cancelar"; this.btnCancelar.Click += btnCancelar_Click;

            // Form
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(txtNombre);
            this.Controls.Add(txtDocumento);
            this.Controls.Add(txtDireccion);
            this.Controls.Add(txtTelefono);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblNombre);
            this.Controls.Add(lblDocumento);
            this.Controls.Add(lblDireccion);
            this.Controls.Add(lblTelefono);
            this.Controls.Add(lblEmail);
            this.Controls.Add(btnAceptar);
            this.Controls.Add(btnCancelar);
            this.Text = "Cliente";

            this.ResumeLayout(false);
        }
    }
}
