using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmAdminSeguridad : Form
    {
        public string Empleado { get; set; }
        public string Usuario { get; set; }
        public string Clave { get; set; }

        public frmAdminSeguridad()
        {
            InitializeComponent();
            CargarEmpleados();
        }

        private void CargarEmpleados()
        {
            cmbEmpleado.Items.Clear();
            // Ejemplo de empleados, en producción vendrían de BD
            cmbEmpleado.Items.Add("Ana Pérez");
            cmbEmpleado.Items.Add("Carlos Gómez");
            cmbEmpleado.Items.Add("María López");
        }

        public void CargarDatos()
        {
            cmbEmpleado.SelectedItem = Empleado;
            txtUsuario.Text = Usuario;
            txtClave.Text = Clave;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (cmbEmpleado.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbEmpleado.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Ingrese un Usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Ingrese una Clave.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClave.Focus();
                return;
            }

            // Guardar datos
            Empleado = cmbEmpleado.SelectedItem.ToString();
            Usuario = txtUsuario.Text.Trim();
            Clave = txtClave.Text.Trim();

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