using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmClientes : Form
    {
        // Propiedades que almacenan los datos del cliente
        public string Nombre { get; set; }
        public string Documento { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public frmClientes()
        {
            InitializeComponent();
            // Quitamos CargarDatos() del constructor
        }

        // Método que rellena los TextBox con los valores existentes
        public void CargarDatos()
        {
            txtNombre.Text = Nombre ?? "";
            txtDocumento.Text = Documento ?? "";
            txtDireccion.Text = Direccion ?? "";
            txtTelefono.Text = Telefono ?? "";
            txtEmail.Text = Email ?? "";
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Validación: ningún campo puede estar vacío
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDocumento.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Sale sin cerrar el formulario
            }

            // Guardar valores de los TextBox en las propiedades
            Nombre = txtNombre.Text.Trim();
            Documento = txtDocumento.Text.Trim();
            Direccion = txtDireccion.Text.Trim();
            Telefono = txtTelefono.Text.Trim();
            Email = txtEmail.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
